<script setup lang="ts">
import PokemonCard from '@/components/pokemon/PokemonCard.vue'
import type { PokemonListItem } from '@/models/pokemon'

defineProps<{
  pokemon: PokemonListItem[]
}>()
</script>

<template>
  <div class="pokemon-grid">
    <PokemonCard v-for="item in pokemon" :key="item.id" :pokemon="item" />
  </div>
</template>

<style scoped>
.pokemon-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(min(100%, 13rem), 1fr));
  gap: var(--space-4);
}
</style>
