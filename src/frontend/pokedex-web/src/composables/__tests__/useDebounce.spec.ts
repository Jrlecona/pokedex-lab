import { effectScope } from 'vue'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { useDebounce } from '@/composables/useDebounce'

describe('useDebounce', () => {
  afterEach(() => {
    vi.useRealTimers()
  })

  it('emits only the latest value after the delay', () => {
    vi.useFakeTimers()
    const callback = vi.fn<(value: string) => void>()
    const scope = effectScope()
    const debounce = scope.run(() => useDebounce(callback, 300))!

    debounce.schedule('p')
    vi.advanceTimersByTime(200)
    expect(callback).not.toHaveBeenCalled()

    debounce.schedule('pika')
    vi.advanceTimersByTime(299)
    expect(callback).not.toHaveBeenCalled()
    vi.advanceTimersByTime(1)
    expect(callback).toHaveBeenCalledExactlyOnceWith('pika')
    scope.stop()
  })

  it('flushes immediately without a duplicate delayed call', () => {
    vi.useFakeTimers()
    const callback = vi.fn<(value: string) => void>()
    const scope = effectScope()
    const debounce = scope.run(() => useDebounce(callback, 300))!

    debounce.schedule('pika')
    debounce.flush('pikachu')
    vi.runAllTimers()

    expect(callback).toHaveBeenCalledExactlyOnceWith('pikachu')
    scope.stop()
  })

  it('cancels the pending timer on scope disposal', () => {
    vi.useFakeTimers()
    const callback = vi.fn<(value: string) => void>()
    const scope = effectScope()
    const debounce = scope.run(() => useDebounce(callback, 300))!

    debounce.schedule('pika')
    scope.stop()
    vi.runAllTimers()

    expect(callback).not.toHaveBeenCalled()
  })
})
