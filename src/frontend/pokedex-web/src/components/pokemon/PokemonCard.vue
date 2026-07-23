<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink } from 'vue-router'
import type { PokemonListItem } from '@/models/pokemon'

const props = defineProps<{
  pokemon: PokemonListItem
}>()

const fallbackImage =
  'data:image/svg+xml,%3Csvg xmlns="http://www.w3.org/2000/svg" width="240" height="240" viewBox="0 0 240 240"%3E%3Crect width="240" height="240" fill="%23eef1f5"/%3E%3Ctext x="120" y="126" text-anchor="middle" font-family="sans-serif" font-size="18" fill="%235f6b7a"%3ENo image%3C/text%3E%3C/svg%3E'
const imageSource = ref(props.pokemon.imageUrl)

function handleImageError(): void {
  imageSource.value = fallbackImage
}
</script>

<template>
  <article class="pokemon-card">
    <RouterLink class="pokemon-card__link" :to="`/pokemon/${pokemon.name}`">
      <img
        class="pokemon-card__image"
        :src="imageSource"
        :alt="`${pokemon.displayName} official artwork`"
        loading="lazy"
        width="240"
        height="240"
        @error.once="handleImageError"
      />
      <p class="pokemon-card__number">#{{ pokemon.id.toString().padStart(3, '0') }}</p>
      <h2>{{ pokemon.displayName }}</h2>
    </RouterLink>
  </article>
</template>

<style scoped>
.pokemon-card {
  height: 100%;
  padding: var(--space-4);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-medium);
  background: var(--color-surface);
  text-align: center;
}

.pokemon-card__link {
  display: block;
  color: inherit;
  text-decoration: none;
}

.pokemon-card__link:hover h2 {
  text-decoration: underline;
}

.pokemon-card__image {
  display: block;
  width: min(100%, 12rem);
  height: auto;
  aspect-ratio: 1;
  margin-inline: auto;
  object-fit: contain;
}

.pokemon-card__number {
  margin: var(--space-2) 0 0;
  color: var(--color-muted);
  font-variant-numeric: tabular-nums;
  font-weight: 700;
}

h2 {
  margin: var(--space-1) 0 0;
  font-size: 1.25rem;
}
</style>
