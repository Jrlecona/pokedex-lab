<script setup lang="ts">
import { ref } from 'vue'
import { useFavoritesStore } from '@/stores/favoritesStore'
import type { FavoriteCandidate } from '@/models/favorite'

const props = defineProps<{
  pokemon: FavoriteCandidate
}>()

const favorites = useFavoritesStore()
const actionError = ref<string | null>(null)

async function toggle(): Promise<void> {
  actionError.value = null
  try {
    await favorites.toggleFavorite(props.pokemon)
  } catch {
    actionError.value = 'Unable to update this favorite. Try again.'
  }
}

async function retryLoad(): Promise<void> {
  actionError.value = null
  try {
    await favorites.retry()
  } catch {
    actionError.value = 'Favorites are still unavailable.'
  }
}
</script>

<template>
  <div class="favorite-control">
    <button
      v-if="favorites.initialized"
      type="button"
      class="favorite-button"
      :class="{ 'favorite-button--active': favorites.isFavorite(pokemon.id) }"
      :aria-label="
        favorites.isFavorite(pokemon.id)
          ? `Remove ${pokemon.displayName} from favorites`
          : `Add ${pokemon.displayName} to favorites`
      "
      :aria-pressed="favorites.isFavorite(pokemon.id)"
      :disabled="favorites.isPending(pokemon.id)"
      @click="toggle"
    >
      <span aria-hidden="true">{{ favorites.isFavorite(pokemon.id) ? '♥' : '♡' }}</span>
      {{
        favorites.isPending(pokemon.id)
          ? 'Saving…'
          : favorites.isFavorite(pokemon.id)
            ? 'Favorited'
            : 'Favorite'
      }}
    </button>
    <button
      v-else-if="favorites.error"
      type="button"
      class="favorite-button"
      @click="retryLoad"
    >
      Retry favorites
    </button>
    <button v-else type="button" class="favorite-button" disabled>
      Loading favorites…
    </button>
    <p v-if="actionError" class="favorite-control__error" role="alert">{{ actionError }}</p>
  </div>
</template>

<style scoped>
.favorite-control {
  position: relative;
  z-index: 1;
}

.favorite-button {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: var(--space-2);
  min-height: 2.6rem;
  padding: var(--space-2) var(--space-3);
  border: 0.14rem solid #651122;
  border-radius: 999px;
  background: #f8f3dc;
  box-shadow: 0 0.18rem 0 #7c172b;
  color: #651122;
  cursor: pointer;
  font-weight: 800;
}

.favorite-button--active {
  background: #d92345;
  color: white;
}

.favorite-button:disabled {
  cursor: wait;
  opacity: 0.65;
}

.favorite-control__error {
  max-width: 18rem;
  margin: var(--space-2) 0 0;
  color: #8f1029;
  font-size: 0.85rem;
  font-weight: 700;
}
</style>
