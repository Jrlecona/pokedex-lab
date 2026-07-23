import { describe, expect, it } from 'vitest'
import { mount } from '@vue/test-utils'
import AppPagination from '@/components/common/AppPagination.vue'

describe('AppPagination', () => {
  it('disables boundaries and emits valid next-page changes', async () => {
    const first = mount(AppPagination, { props: { page: 1, totalPages: 2 } })

    expect(first.get('[aria-label="Previous page"]').attributes()).toHaveProperty('disabled')
    expect(first.text()).toContain('Page 1 of 2')
    await first.get('[aria-label="Next page"]').trigger('click')
    expect(first.emitted('pageChange')).toEqual([[2]])

    const last = mount(AppPagination, { props: { page: 2, totalPages: 2 } })
    expect(last.get('[aria-label="Next page"]').attributes()).toHaveProperty('disabled')
  })
})
