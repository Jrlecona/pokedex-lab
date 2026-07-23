import { describe, expect, it } from 'vitest'
import { mount, RouterLinkStub } from '@vue/test-utils'
import NotFoundView from '../NotFoundView.vue'

describe('NotFoundView', () => {
  it('provides navigation back to Home', () => {
    const wrapper = mount(NotFoundView, {
      global: {
        stubs: {
          RouterLink: RouterLinkStub,
        },
      },
    })

    expect(wrapper.get('h1').text()).toBe('Page not found')
    expect(wrapper.getComponent(RouterLinkStub).props('to')).toBe('/')
    expect(wrapper.getComponent(RouterLinkStub).text()).toBe('Return to Home')
  })
})
