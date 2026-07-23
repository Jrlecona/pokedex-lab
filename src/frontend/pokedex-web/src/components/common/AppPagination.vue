<script setup lang="ts">
defineProps<{
  page: number
  totalPages: number
}>()

const emit = defineEmits<{
  pageChange: [page: number]
}>()
</script>

<template>
  <nav class="pagination" aria-label="Pokémon list pagination">
    <button
      type="button"
      :disabled="page <= 1"
      aria-label="Previous page"
      @click="emit('pageChange', page - 1)"
    >
      Previous
    </button>
    <span>Page {{ page }} of {{ totalPages }}</span>
    <button
      type="button"
      :disabled="totalPages === 0 || page >= totalPages"
      aria-label="Next page"
      @click="emit('pageChange', page + 1)"
    >
      Next
    </button>
  </nav>
</template>

<style scoped>
.pagination {
  display: flex;
  align-items: center;
  justify-content: center;
  flex-wrap: wrap;
  gap: var(--space-4);
  margin-top: var(--space-8);
}

button {
  min-width: 6.5rem;
  padding: var(--space-2) var(--space-4);
  border: 1px solid var(--color-link);
  border-radius: var(--radius-small);
  background: var(--color-surface);
  color: var(--color-link);
  cursor: pointer;
  font-weight: 700;
}

button:disabled {
  border-color: var(--color-border);
  color: var(--color-muted);
  cursor: not-allowed;
  opacity: 0.65;
}
</style>
