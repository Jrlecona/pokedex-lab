<script setup lang="ts">
import type { PokemonStats } from '@/models/pokemon'

defineProps<{
  stats: PokemonStats
}>()

const labels: Array<{ key: keyof PokemonStats; label: string }> = [
  { key: 'hp', label: 'HP' },
  { key: 'attack', label: 'Attack' },
  { key: 'defense', label: 'Defense' },
  { key: 'specialAttack', label: 'Special Attack' },
  { key: 'specialDefense', label: 'Special Defense' },
  { key: 'speed', label: 'Speed' },
]
</script>

<template>
  <section aria-labelledby="stats-heading">
    <h2 id="stats-heading">Base stats</h2>
    <dl class="stats">
      <template v-for="stat in labels" :key="stat.key">
        <dt>{{ stat.label }}</dt>
        <dd :aria-label="`${stat.label}: ${stats[stat.key]}`">{{ stats[stat.key] }}</dd>
      </template>
    </dl>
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

.stats {
  display: grid;
  grid-template-columns: minmax(8rem, 1fr) auto;
  gap: var(--space-2) var(--space-4);
  margin: 0;
}

dt {
  font-weight: 600;
}

dd {
  min-width: 3rem;
  margin: 0;
  padding-inline: var(--space-2);
  border-radius: var(--radius-small);
  background: #263c32;
  color: white;
  font-variant-numeric: tabular-nums;
  font-weight: 700;
  text-align: center;
}
</style>
