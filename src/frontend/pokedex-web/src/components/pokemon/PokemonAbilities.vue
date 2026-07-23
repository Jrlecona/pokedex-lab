<script setup lang="ts">
import type { PokemonAbility } from '@/models/pokemon'

defineProps<{
  abilities: PokemonAbility[]
}>()
</script>

<template>
  <section aria-labelledby="abilities-heading">
    <h2 id="abilities-heading">Abilities</h2>
    <ul>
      <li v-for="ability in abilities" :key="ability.name">
        {{ ability.displayName }}
        <span v-if="ability.isHidden" class="hidden-label">(Hidden ability)</span>
      </li>
    </ul>
  </section>
</template>

<style scoped>
ul {
  margin: 0;
  padding-left: var(--space-6);
}

li + li {
  margin-top: var(--space-2);
}

.hidden-label {
  color: var(--color-muted);
  font-size: 0.9em;
}
</style>
