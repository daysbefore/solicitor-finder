import { useEffect, useEffectEvent, useState } from 'react'

interface ApiState<T> {
  data?: T
  error?: string
  loading: boolean
}

interface Result<T> {
  key: string
  data?: T
  error?: string
}

// A change of `key` cancels the request in flight, so an old reply cannot overwrite a newer one.
export function useApi<T>(key: string, load: (signal: AbortSignal) => Promise<T>): ApiState<T> {
  const [result, setResult] = useState<Result<T>>()

  // Lets the effect call the latest `load` without re-running every render.
  const runLoad = useEffectEvent(load)

  useEffect(() => {
    const controller = new AbortController()

    runLoad(controller.signal)
      .then((data) => setResult({ key, data }))
      .catch((error: Error) => {
        if (!controller.signal.aborted) {
          setResult((previous) => ({ key, data: previous?.data, error: error.message }))
        }
      })

    return () => controller.abort()
  }, [key])

  // "Loading" is worked out, not stored: it is true until a result for the current key arrives.
  const isCurrent = result?.key === key
  return {
    data: result?.data,
    error: isCurrent ? result.error : undefined,
    loading: !isCurrent,
  }
}
