<template>
  <div class="loading" role="status" aria-live="polite">
    <span class="sr-only">Loading Pokémon</span>
    <div v-for="index in 8" :key="index" class="loading__card" aria-hidden="true"></div>
  </div>
</template>

<style scoped>
.loading {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(min(100%, 13rem), 1fr));
  gap: var(--space-4);
}

.loading__card {
  min-height: 18rem;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-medium);
  background: linear-gradient(90deg, #eef1f5 25%, #f8f9fb 50%, #eef1f5 75%);
  background-size: 200% 100%;
  animation: pulse 1.5s infinite;
}

.sr-only {
  position: absolute;
  width: 1px;
  height: 1px;
  padding: 0;
  margin: -1px;
  overflow: hidden;
  clip: rect(0, 0, 0, 0);
  white-space: nowrap;
  border: 0;
}

@keyframes pulse {
  to {
    background-position-x: -200%;
  }
}

@media (prefers-reduced-motion: reduce) {
  .loading__card {
    animation: none;
  }
}
</style>
