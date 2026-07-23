<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router'
</script>

<template>
  <div class="app-shell">
    <header class="app-header">
      <div class="app-header__content">
        <RouterLink class="app-title" to="/">Pokedex Lab</RouterLink>

        <nav aria-label="Primary navigation">
          <RouterLink to="/">Home</RouterLink>
        </nav>
      </div>
    </header>

    <main class="app-main">
      <RouterView />
    </main>
  </div>
</template>

<style scoped>
.app-shell {
  min-height: 100vh;
}

.app-header {
  border-bottom: 1px solid var(--color-border);
  background: var(--color-surface);
}

.app-header__content,
.app-main {
  width: min(100% - (2 * var(--space-4)), var(--content-width));
  margin-inline: auto;
}

.app-header__content {
  display: flex;
  align-items: center;
  justify-content: space-between;
  min-height: 4rem;
  gap: var(--space-4);
}

.app-title {
  color: var(--color-heading);
  font-size: 1.25rem;
  font-weight: 700;
  text-decoration: none;
}

nav a {
  color: var(--color-link);
  font-weight: 600;
}

nav a.router-link-active {
  text-decoration-thickness: 0.15em;
  text-underline-offset: 0.3em;
}

.app-main {
  padding-block: var(--space-8);
}
</style>
