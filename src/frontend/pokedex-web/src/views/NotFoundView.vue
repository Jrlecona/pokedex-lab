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
