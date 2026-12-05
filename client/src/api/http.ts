const UNREACHABLE = 'The API is not reachable. Check that the backend is running.'

// An error with messages that can be shown to the user.
export class ApiError extends Error {
  readonly messages: string[]

  constructor(messages: string[]) {
    super(messages.join(', '))
    this.messages = messages
  }
}

// The error format of the API (Problem Details).
interface ProblemDetails {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

// The only place that calls fetch.
export async function request<T>(url: string, method = 'GET', body?: object): Promise<T> {
  let response: Response
  try {
    response = await fetch(url, {
      method,
      headers: body && { 'Content-Type': 'application/json' },
      body: body && JSON.stringify(body),
    })
  } catch {
    throw new ApiError([UNREACHABLE])
  }

  if (!response.ok) {
    throw new ApiError(await readMessages(response))
  }

  return response.json()
}

async function readMessages(response: Response): Promise<string[]> {
  // A proxy in front of a stopped API answers without a JSON body.
  const problem: ProblemDetails | null = await response.json().catch(() => null)

  if (!problem) {
    return [UNREACHABLE]
  }

  if (problem.errors) {
    return Object.values(problem.errors).flat()
  }

  return [problem.detail ?? problem.title ?? `Request failed (${response.status})`]
}
