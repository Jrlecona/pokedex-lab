<script setup lang="ts">
import { computed, ref } from 'vue'
import { useFavoritesStore } from '@/stores/favoritesStore'
import type { FavoriteCandidate } from '@/models/favorite'

const props = withDefaults(
  defineProps<{
    pokemon: FavoriteCandidate
    variant?: 'default' | 'icon'
  }>(),
  {
    variant: 'default',
  },
)

const favorites = useFavoritesStore()
const actionError = ref<string | null>(null)
const isIcon = computed(() => props.variant === 'icon')
const isFavorite = computed(() => favorites.isFavorite(props.pokemon.id))
const isPending = computed(() => favorites.isPending(props.pokemon.id))
const actionLabel = computed(() =>
  isFavorite.value
    ? `Remove ${props.pokemon.displayName} from favorites`
    : `Add ${props.pokemon.displayName} to favorites`,
)
const controlLabel = computed(() => {
  if (favorites.initialized) return actionLabel.value
  return favorites.error ? 'Retry favorites' : 'Loading favorites'
})
const isDisabled = computed(
  () => isPending.value || (!favorites.initialized && !favorites.error),
)
const buttonText = computed(() => {
  if (!favorites.initialized) {
    return favorites.error ? 'Retry favorites' : 'Loading favorites…'
  }

  return isPending.value ? 'Saving…' : isFavorite.value ? 'Favorited' : 'Favorite'
})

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

function handleClick(): void {
  if (favorites.initialized) {
    void toggle()
    return
  }

  if (favorites.error) void retryLoad()
}
</script>

<template>
  <div class="favorite-control" :class="{ 'favorite-control--icon': isIcon }">
    <button
      type="button"
      class="favorite-button"
      :class="{
        'favorite-button--active': favorites.initialized && isFavorite,
        'favorite-button--icon': isIcon,
        'favorite-button--pending':
          isIcon && (isPending || (!favorites.initialized && !favorites.error)),
      }"
      :aria-label="controlLabel"
      :title="isIcon ? controlLabel : undefined"
      :aria-pressed="favorites.initialized ? isFavorite : undefined"
      :disabled="isDisabled"
      @click.stop="handleClick"
    >
      <svg
        v-if="isIcon"
        class="favorite-button__icon"
        viewBox="0 0 24 24"
        aria-hidden="true"
        focusable="false"
      >
        <path
          d="M12 21s-7.25-4.38-9.5-8.42C.68 9.31 2.19 5.25 5.83 4.5 8.03 4.04 10.1 5.1 12 7.18c1.9-2.08 3.97-3.14 6.17-2.68 3.64.75 5.15 4.81 3.33 8.08C19.25 16.62 12 21 12 21Z"
        />
      </svg>
      <template v-else>
        <span v-if="favorites.initialized" aria-hidden="true">{{ isFavorite ? '♥' : '♡' }}</span>
        {{ buttonText }}
      </template>
    </button>
    <p
      v-if="actionError"
      class="favorite-control__error"
      :class="{ 'favorite-control__error--visually-hidden': isIcon }"
      role="alert"
    >
      {{ actionError }}
    </p>
  </div>
</template>

<style scoped>
.favorite-control {
  position: relative;
  z-index: 1;
}

.favorite-control--icon {
  line-height: 0;
}

.favorite-button {
  position: relative;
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

.favorite-button--icon {
  width: 2.75rem;
  min-width: 2.75rem;
  height: 2.75rem;
  min-height: 2.75rem;
  padding: 0;
  border-color: var(--color-pokedex-red-dark);
  background: rgb(248 251 242 / 92%);
  box-shadow:
    0 0.16rem 0 var(--color-pokedex-red-dark),
    0 0.2rem 0.6rem rgb(23 37 30 / 28%);
  color: var(--color-pokedex-red-dark);
  backdrop-filter: blur(0.2rem);
}

.favorite-button__icon {
  width: 1.45rem;
  height: 1.45rem;
  overflow: visible;
  fill: transparent;
  stroke: currentcolor;
  stroke-linecap: round;
  stroke-linejoin: round;
  stroke-width: 1.8;
  transition:
    fill 120ms ease,
    transform 120ms ease;
}

.favorite-button--active {
  background: var(--color-pokedex-red);
  color: white;
}

.favorite-button--active .favorite-button__icon {
  fill: currentcolor;
}

.favorite-button--icon:hover:not(:disabled) .favorite-button__icon {
  transform: scale(1.08);
}

.favorite-button--icon:active:not(:disabled) {
  transform: translateY(0.12rem);
  box-shadow: 0 0.06rem 0 var(--color-pokedex-red-dark);
}

.favorite-button:disabled {
  cursor: wait;
  opacity: 0.65;
}

.favorite-button--pending::after {
  position: absolute;
  width: 0.55rem;
  height: 0.55rem;
  border: 0.12rem solid currentcolor;
  border-top-color: transparent;
  border-radius: 50%;
  content: '';
  inset: 0.18rem 0.18rem auto auto;
  animation: favorite-pending 700ms linear infinite;
}

.favorite-control__error {
  max-width: 18rem;
  margin: var(--space-2) 0 0;
  color: #8f1029;
  font-size: 0.85rem;
  font-weight: 700;
}

.favorite-control__error--visually-hidden {
  position: absolute;
  width: 1px;
  height: 1px;
  padding: 0;
  overflow: hidden;
  clip: rect(0 0 0 0);
  clip-path: inset(50%);
  white-space: nowrap;
  border: 0;
}

@keyframes favorite-pending {
  to {
    transform: rotate(360deg);
  }
}

@media (prefers-reduced-motion: reduce) {
  .favorite-button__icon {
    transition: none;
  }

  .favorite-button--pending::after {
    animation: none;
  }
}
</style>
