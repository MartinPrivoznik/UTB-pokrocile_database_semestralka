import { ApiError } from '../api/http.ts'

export function errorMessages(error: unknown): string[] {
  return error instanceof ApiError ? error.messages : ['Unexpected error']
}
