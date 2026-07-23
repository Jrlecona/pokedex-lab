import { afterEach, describe, expect, it, vi } from 'vitest'
import { mount } from '@vue/test-utils'
import AppStatus from '@/components/common/AppStatus.vue'
import HomeView from '../HomeView.vue'

describe('HomeView', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('renders the frontend foundation and connectivity status', () => {
    vi.stubGlobal(
      'fetch',
      vi.fn(() => new Promise<Response>(() => undefined)),
    )

    const wrapper = mount(HomeView)

    expect(wrapper.get('h1').text()).toBe('Pokedex Lab')
    expect(wrapper.text()).toContain('The frontend foundation is ready')
    expect(wrapper.findComponent(AppStatus).exists()).toBe(true)
  })
})
