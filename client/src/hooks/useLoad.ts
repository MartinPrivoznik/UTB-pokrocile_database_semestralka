import { useEffect, useState } from 'react'
import { errorMessages } from './errorMessages.ts'

interface Result<T> {
  load: () => Promise<T>
  data?: T
  errors: string[]
}

// Calls load when the page opens and again whenever load changes (wrap it in useCallback).
export function useLoad<T>(load: () => Promise<T>) {
  const [result, setResult] = useState<Result<T>>()

  useEffect(() => {
    // An answer that arrives after a newer request was started is ignored.
    let outdated = false

    load().then(
      (data) => {
        if (!outdated) setResult({ load, data, errors: [] })
      },
      (error) => {
        if (!outdated) setResult({ load, errors: errorMessages(error) })
      },
    )

    return () => {
      outdated = true
    }
  }, [load])

  // Still loading until the stored result belongs to the current load.
  const loading = result?.load !== load

  return { data: result?.data, errors: loading ? [] : result.errors, loading }
}
