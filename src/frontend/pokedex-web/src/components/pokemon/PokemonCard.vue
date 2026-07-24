<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink } from 'vue-router'
import FavoriteButton from '@/components/favorites/FavoriteButton.vue'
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
    <div class="pokemon-card__favorite">
      <FavoriteButton :pokemon="pokemon" variant="icon" />
    </div>
  </article>
</template>

<style scoped>
.pokemon-card {
  position: relative;
  height: 100%;
  padding: var(--space-3);
  overflow: hidden;
  border: 0.16rem solid #263c32;
  border-radius: var(--radius-medium);
  background: linear-gradient(155deg, #ffffff, #e9efe7);
  box-shadow:
    0 0.32rem 0 #78917e,
    0 0.55rem 1rem rgb(30 54 40 / 18%);
  text-align: center;
  transition:
    transform 150ms ease,
    box-shadow 150ms ease;
}

.pokemon-card::before {
  position: absolute;
  inset: 0;
  background: linear-gradient(135deg, rgb(255 255 255 / 65%), transparent 38%);
  content: '';
  pointer-events: none;
}

.pokemon-card:has(.pokemon-card__link:hover) {
  transform: translateY(-0.25rem);
  box-shadow:
    0 0.48rem 0 #627969,
    0 0.8rem 1.2rem rgb(30 54 40 / 24%);
}

.pokemon-card__link {
  position: relative;
  display: block;
  padding: calc(var(--space-8) + var(--space-4)) var(--space-2) var(--space-2);
  color: inherit;
  text-decoration: none;
}

.pokemon-card__favorite {
  position: absolute;
  z-index: 2;
  inset: var(--space-3) var(--space-3) auto auto;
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
  filter: drop-shadow(0 0.55rem 0.5rem rgb(33 61 44 / 25%));
}

.pokemon-card__number {
  display: inline-block;
  margin: var(--space-2) 0 0;
  padding: var(--space-1) var(--space-3);
  border-radius: 999px;
  background: #243c32;
  color: #f0f5e9;
  font-variant-numeric: tabular-nums;
  font-weight: 700;
  letter-spacing: 0.08em;
}

h2 {
  margin: var(--space-3) 0 var(--space-1);
  font-family: var(--font-display);
  font-size: 1.35rem;
  letter-spacing: -0.02em;
  text-transform: capitalize;
}

@media (prefers-reduced-motion: reduce) {
  .pokemon-card {
    transition: none;
  }
}
</style>
