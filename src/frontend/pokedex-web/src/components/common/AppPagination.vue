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
  padding: var(--space-4);
  border: 0.16rem solid #263c32;
  border-radius: 999px;
  background: #eff4eb;
  box-shadow: inset 0 0 0.8rem rgb(30 54 40 / 12%);
}

button {
  min-width: 6.5rem;
  padding: var(--space-2) var(--space-4);
  border: 0.16rem solid #111c17;
  border-radius: 999px;
  background: linear-gradient(#394a42, #18251f);
  box-shadow: 0 0.22rem 0 #09100d;
  color: white;
  cursor: pointer;
  font-weight: 700;
}

button:disabled {
  border-color: var(--color-border);
  background: #9da9a1;
  color: #435048;
  cursor: not-allowed;
  opacity: 0.65;
}

span {
  font-weight: 800;
  font-variant-numeric: tabular-nums;
}

@media (max-width: 32rem) {
  .pagination {
    border-radius: var(--radius-medium);
  }

  button {
    min-width: 5.5rem;
  }
}
</style>
