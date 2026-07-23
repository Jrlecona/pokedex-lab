import { onScopeDispose } from 'vue'

export function useDebounce<T>(callback: (value: T) => void, delay = 300) {
  let timer: ReturnType<typeof setTimeout> | undefined

  function cancel(): void {
    if (timer !== undefined) {
      clearTimeout(timer)
      timer = undefined
    }
  }

  function schedule(value: T): void {
    cancel()
    timer = setTimeout(() => {
      timer = undefined
      callback(value)
    }, delay)
  }

  function flush(value: T): void {
    cancel()
    callback(value)
  }

  onScopeDispose(cancel)

  return { schedule, flush, cancel }
}
