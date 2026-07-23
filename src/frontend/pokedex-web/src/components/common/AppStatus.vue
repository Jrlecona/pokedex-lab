<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'

type ApiStatus = 'checking' | 'available' | 'unavailable'

const status = ref<ApiStatus>('checking')

const statusMessage = computed(() => {
  switch (status.value) {
    case 'available':
      return 'API available'
    case 'unavailable':
      return 'API unavailable'
    default:
      return 'Checking API connectivity'
  }
})

onMounted(async () => {
  try {
    const response = await fetch('/health')
    status.value = response.ok ? 'available' : 'unavailable'
  } catch {
    status.value = 'unavailable'
  }
})
</script>

<template>
  <p class="api-status" :class="`api-status--${status}`" role="status">
    {{ statusMessage }}
  </p>
</template>

<style scoped>
.api-status {
  display: inline-flex;
  align-items: center;
  min-height: 2.5rem;
  margin-block: var(--space-4) 0;
  padding: var(--space-2) var(--space-3);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-small);
  background: var(--color-surface);
  color: var(--color-muted);
  font-weight: 600;
}

.api-status--available {
  color: var(--color-success);
}

.api-status--unavailable {
  color: var(--color-danger);
}
</style>
