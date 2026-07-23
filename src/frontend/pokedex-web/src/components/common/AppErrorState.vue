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
  border: 0.18rem solid var(--color-danger);
  border-radius: var(--radius-medium);
  background:
    repeating-linear-gradient(
      -45deg,
      rgb(163 19 42 / 5%) 0 0.7rem,
      transparent 0.7rem 1.4rem
    ),
    var(--color-surface);
  box-shadow: 0 0.35rem 0 #7b1023;
}

h2 {
  margin-top: 0;
}

button {
  padding: var(--space-2) var(--space-4);
  border: 0;
  border-radius: var(--radius-small);
  background: var(--color-danger);
  box-shadow: 0 0.22rem 0 #650b1b;
  color: white;
  cursor: pointer;
  font-weight: 700;
}
</style>
