<script setup lang="ts">
import { computed } from 'vue'
import { RouterLink } from 'vue-router'
import AppErrorState from '@/components/common/AppErrorState.vue'
import PokemonGrid from '@/components/pokemon/PokemonGrid.vue'
import { useFavoritesStore } from '@/stores/favoritesStore'

const favorites = useFavoritesStore()
const pokemon = computed(() =>
  favorites.favorites.map((favorite) => ({
    id: favorite.pokemonId,
    name: favorite.name,
    displayName: favorite.displayName,
    imageUrl: favorite.imageUrl,
  })),
)

function retry(): void {
  void favorites.retry().catch(() => undefined)
}
</script>

<template>
  <section aria-labelledby="favorites-heading">
    <h1 id="favorites-heading">Favorite Pokémon</h1>
    <p v-if="favorites.initialized" class="favorite-count" role="status">
      {{ favorites.favorites.length }}
      {{ favorites.favorites.length === 1 ? 'favorite' : 'favorites' }}
    </p>

    <div v-if="favorites.isLoading" class="favorites-loading" role="status" aria-live="polite">
      Loading favorite Pokémon
    </div>
    <AppErrorState
      v-else-if="!favorites.initialized && favorites.error"
      :message="favorites.error"
      @retry="retry"
    />
    <div v-else-if="favorites.favorites.length === 0" class="empty-state" role="status">
      <p>You have not added any favorite Pokémon yet.</p>
      <RouterLink to="/">Browse the Pokémon list</RouterLink>
    </div>
    <PokemonGrid v-else :pokemon="pokemon" />
  </section>
</template>

<style scoped>
h1 {
  margin-top: 0;
  font-family: var(--font-display);
  font-size: clamp(2rem, 5vw, 3rem);
}

.favorite-count {
  color: var(--color-muted);
  font-weight: 800;
}

.favorites-loading,
.empty-state {
  padding: var(--space-8);
  border: 0.16rem solid var(--color-border);
  border-radius: var(--radius-medium);
  background: var(--color-surface);
  text-align: center;
}

.empty-state a {
  font-weight: 800;
}
</style>
