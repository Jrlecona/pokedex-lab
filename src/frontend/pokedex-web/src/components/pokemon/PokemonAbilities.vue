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
section {
  height: 100%;
  padding: var(--space-6);
  border: 0.14rem solid #263c32;
  border-radius: var(--radius-medium);
  background: rgb(255 255 255 / 48%);
  box-shadow: inset 0 0 1rem rgb(34 64 46 / 10%);
}

h2 {
  margin-top: 0;
  font-family: var(--font-display);
  font-size: 1.25rem;
  letter-spacing: 0.02em;
}

ul {
  margin: 0;
  padding-left: var(--space-6);
}

li + li {
  margin-top: var(--space-2);
}

.hidden-label {
  display: inline-block;
  padding: 0.05rem var(--space-2);
  border-radius: 999px;
  background: #533b75;
  color: white;
  font-size: 0.9em;
}
</style>
