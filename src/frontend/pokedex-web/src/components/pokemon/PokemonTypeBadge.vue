<script setup lang="ts">
defineProps<{
  name: string
}>()

function formatType(value: string): string {
  return value
    .split('-')
    .filter(Boolean)
    .map((part) => part.charAt(0).toUpperCase() + part.slice(1))
    .join(' ')
}
</script>

<template>
  <span class="type-badge">{{ formatType(name) }}</span>
</template>

<style scoped>
.type-badge {
  display: inline-block;
  padding: var(--space-1) var(--space-3);
  border: 1px solid var(--color-border);
  border-radius: 999px;
  background: var(--color-background);
  color: var(--color-heading);
  font-weight: 700;
}
</style>
