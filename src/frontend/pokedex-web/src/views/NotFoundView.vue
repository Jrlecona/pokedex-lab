<script setup lang="ts">
import { RouterLink } from 'vue-router'
</script>

<template>
  <section aria-labelledby="not-found-heading">
    <h1 id="not-found-heading">Page not found</h1>
    <p>The page you requested does not exist.</p>
    <RouterLink to="/">Return to Home</RouterLink>
  </section>
</template>

<style scoped>
section {
  padding: clamp(var(--space-6), 7vw, 4rem);
  border: 0.18rem solid var(--color-border);
  border-radius: var(--radius-medium);
  background: rgb(255 255 255 / 58%);
  box-shadow: 0 0.38rem 0 #78917e;
  text-align: center;
}

h1 {
  font-family: var(--font-display);
  font-size: clamp(2rem, 6vw, 3.5rem);
}

p {
  margin-inline: auto;
}

a {
  display: inline-block;
  margin-top: var(--space-4);
  padding: var(--space-2) var(--space-4);
  border: 0.14rem solid #111c17;
  border-radius: 999px;
  background: #263c32;
  color: white;
  font-weight: 800;
  text-decoration: none;
}
</style>
