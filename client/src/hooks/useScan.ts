import { useCallback, useEffect, useEffectEvent, useState } from 'react'
import { api } from '../api/client'
import type { ScanRun } from '../api/types'

const pollIntervalMs = 3000

export function useScan(onFinished: () => void) {
  const [scan, setScan] = useState<ScanRun>()
  const [error, setError] = useState<string>()

  // Increased to start watching again, e.g. after "Scan now" is pressed.
  const [watch, setWatch] = useState(0)

  const notifyFinished = useEffectEvent(onFinished)

  useEffect(() => {
    let stopped = false
    let timer: ReturnType<typeof setTimeout> | undefined
    let wasRunning = false

    function check() {
      api
        .getLatestScan()
        .then((latest) => {
          if (stopped) return

          const running = latest?.status === 'Running'
          if (wasRunning && !running) notifyFinished()
          wasRunning = running

          setScan(latest)
          setError(undefined)

          if (running) timer = setTimeout(check, pollIntervalMs)
        })
        .catch((caught: Error) => {
          if (!stopped) setError(caught.message)
        })
    }

    check()

    return () => {
      stopped = true
      clearTimeout(timer)
    }
  }, [watch])

  const start = useCallback(async () => {
    try {
      await api.startScan()
    } catch (caught) {
      setError((caught as Error).message)
    }
    setWatch((current) => current + 1)
  }, [])

  return { scan, error, isRunning: scan?.status === 'Running', start }
}
