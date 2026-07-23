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
  margin: 0;
  font-variant-numeric: tabular-nums;
  font-weight: 700;
}
</style>
