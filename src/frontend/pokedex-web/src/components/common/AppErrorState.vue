<script setup lang="ts">
defineProps<{
  message: string
}>()

defineEmits<{
  retry: []
}>()
</script>

<template>
  <section class="error-state" role="alert">
    <h2>Pokémon could not be loaded</h2>
    <p>{{ message }}</p>
    <button type="button" @click="$emit('retry')">Try again</button>
  </section>
</template>

<style scoped>
.error-state {
  padding: var(--space-6);
  border: 1px solid var(--color-danger);
  border-radius: var(--radius-medium);
  background: var(--color-surface);
}

h2 {
  margin-top: 0;
}

button {
  padding: var(--space-2) var(--space-4);
  border: 0;
  border-radius: var(--radius-small);
  background: var(--color-danger);
  color: white;
  cursor: pointer;
  font-weight: 700;
}
</style>
