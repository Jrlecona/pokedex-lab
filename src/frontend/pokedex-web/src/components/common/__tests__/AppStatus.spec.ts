import { afterEach, describe, expect, it, vi } from 'vitest'
import { flushPromises, mount } from '@vue/test-utils'
import AppStatus from '../AppStatus.vue'

describe('AppStatus', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows the loading state while checking connectivity', () => {
    vi.stubGlobal(
      'fetch',
      vi.fn(() => new Promise<Response>(() => undefined)),
    )

    const wrapper = mount(AppStatus)

    expect(wrapper.get('[role="status"]').text()).toBe('Checking API connectivity')
  })

  it('shows the available state after a successful health response', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response('Healthy', { status: 200 })))

    const wrapper = mount(AppStatus)
    await flushPromises()

    expect(wrapper.get('[role="status"]').text()).toBe('API available')
  })

  it('shows the unavailable state when the health request fails', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new Error('Network unavailable')))

    const wrapper = mount(AppStatus)
    await flushPromises()

    expect(wrapper.get('[role="status"]').text()).toBe('API unavailable')
  })
})
