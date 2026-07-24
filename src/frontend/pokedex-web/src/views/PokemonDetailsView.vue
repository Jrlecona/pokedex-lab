<script setup lang="ts">
import { ref, watch } from 'vue'
import { RouterLink, useRoute } from 'vue-router'
import AppErrorState from '@/components/common/AppErrorState.vue'
import FavoriteButton from '@/components/favorites/FavoriteButton.vue'
import PokemonAbilities from '@/components/pokemon/PokemonAbilities.vue'
import PokemonStats from '@/components/pokemon/PokemonStats.vue'
import PokemonTypeBadge from '@/components/pokemon/PokemonTypeBadge.vue'
import { usePokemon } from '@/composables/usePokemon'

const route = useRoute()
const details = usePokemon()
const fallbackImage =
  'data:image/svg+xml,%3Csvg xmlns="http://www.w3.org/2000/svg" width="360" height="360" viewBox="0 0 360 360"%3E%3Crect width="360" height="360" fill="%23eef1f5"/%3E%3Ctext x="180" y="188" text-anchor="middle" font-family="sans-serif" font-size="22" fill="%235f6b7a"%3ENo image%3C/text%3E%3C/svg%3E'
const failedImageId = ref<number | null>(null)

watch(
  () => route.params.nameOrId,
  (value) => {
    const identifier = Array.isArray(value) ? value[0] : value
    if (identifier) {
      failedImageId.value = null
      void details.load(identifier)
    }
  },
  { immediate: true },
)
</script>

<template>
  <div>
    <RouterLink class="back-link" to="/">← Back to Pokémon list</RouterLink>

    <div v-if="details.isLoading.value" class="details-loading" role="status" aria-live="polite">
      Loading Pokémon details
    </div>

    <section
      v-else-if="details.isNotFound.value"
      class="state-panel"
      aria-labelledby="not-found-heading"
    >
      <h1 id="not-found-heading">Pokémon not found</h1>
      <p>No Pokémon matched “{{ details.requestedIdentifier.value }}”.</p>
      <RouterLink to="/">Return to the Pokémon list</RouterLink>
    </section>

    <div v-else-if="details.error.value" class="error-layout">
      <AppErrorState :message="details.error.value" @retry="details.retry" />
      <RouterLink to="/">Return to the Pokémon list</RouterLink>
    </div>

    <article v-else-if="details.pokemon.value" class="details">
      <div class="details__favorite">
        <FavoriteButton :pokemon="details.pokemon.value" variant="icon" />
      </div>
      <header class="details__summary">
        <img
          class="details__image"
          :src="
            failedImageId === details.pokemon.value.id
              ? fallbackImage
              : details.pokemon.value.imageUrl
          "
          :alt="`${details.pokemon.value.displayName} official artwork`"
          width="360"
          height="360"
          @error.once="failedImageId = details.pokemon.value.id"
        />
        <div>
          <p class="details__number">
            #{{ details.pokemon.value.id.toString().padStart(3, '0') }}
          </p>
          <h1>{{ details.pokemon.value.displayName }}</h1>
          <div class="types" aria-label="Pokémon types">
            <PokemonTypeBadge
              v-for="type in details.pokemon.value.types"
              :key="type.slot"
              :name="type.name"
              variant="badge"
            />
          </div>
          <dl class="measurements">
            <div>
              <dt>Height</dt>
              <dd>{{ details.pokemon.value.height.metres }} m</dd>
            </div>
            <div>
              <dt>Weight</dt>
              <dd>{{ details.pokemon.value.weight.kilograms }} kg</dd>
            </div>
          </dl>
        </div>
      </header>

      <div class="details__sections">
        <PokemonAbilities :abilities="details.pokemon.value.abilities" />
        <PokemonStats :stats="details.pokemon.value.stats" />
      </div>
    </article>
  </div>
</template>

<style scoped>
.back-link {
  display: inline-block;
  margin-bottom: var(--space-6);
  font-weight: 700;
  text-decoration-thickness: 0.14em;
  text-underline-offset: 0.2em;
}

.details,
.state-panel,
.details-loading,
.error-layout {
  padding: var(--space-6);
  border: 0.18rem solid var(--color-border);
  border-radius: var(--radius-medium);
  background:
    linear-gradient(145deg, rgb(255 255 255 / 65%), transparent 40%),
    var(--color-surface);
  box-shadow:
    0 0.38rem 0 #78917e,
    inset 0 0 1.4rem rgb(23 37 30 / 10%);
}

.details {
  position: relative;
}

.details__favorite {
  position: absolute;
  z-index: 2;
  inset: var(--space-6) var(--space-6) auto auto;
}

.details-loading {
  min-height: 20rem;
  background:
    linear-gradient(90deg, #b7ccba 25%, #edf4e9 50%, #b7ccba 75%);
  background-size: 200% 100%;
  animation: details-pulse 1.5s infinite;
}

.details__summary {
  display: grid;
  grid-template-columns: minmax(14rem, 1fr) minmax(14rem, 1fr);
  align-items: center;
  gap: var(--space-8);
  padding-top: calc(var(--space-8) + var(--space-4));
}

.details__image {
  display: block;
  width: min(100%, 22rem);
  height: auto;
  aspect-ratio: 1;
  margin-inline: auto;
  object-fit: contain;
  filter: drop-shadow(0 0.8rem 0.7rem rgb(33 61 44 / 28%));
}

.details__number {
  display: inline-block;
  margin: 0 0 var(--space-2);
  padding: var(--space-1) var(--space-3);
  border-radius: 999px;
  background: #263c32;
  color: white;
  font-size: 1.1rem;
  font-weight: 700;
}

.details h1 {
  font-family: var(--font-display);
  font-size: clamp(2.2rem, 6vw, 4rem);
  letter-spacing: -0.05em;
  text-transform: capitalize;
}

.types {
  display: flex;
  flex-wrap: wrap;
  gap: var(--space-2);
}

.measurements {
  display: flex;
  gap: var(--space-4);
  margin-block: var(--space-6) 0;
}

.measurements div {
  display: grid;
  gap: var(--space-1);
  min-width: 7rem;
  padding: var(--space-3);
  border: 0.12rem solid #879d8b;
  border-radius: var(--radius-small);
  background: #edf3e8;
}

.measurements dt {
  color: var(--color-muted);
  font-weight: 600;
}

.measurements dd {
  margin: 0;
  font-size: 1.15rem;
  font-weight: 700;
}

.details__sections {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: var(--space-8);
  margin-top: var(--space-8);
  padding-top: var(--space-6);
  border-top: 0.14rem solid var(--color-border);
}

.error-layout > a {
  display: inline-block;
  margin-top: var(--space-4);
}

@keyframes details-pulse {
  to {
    background-position-x: -200%;
  }
}

@media (max-width: 42rem) {
  .details__favorite {
    inset: var(--space-4) var(--space-4) auto auto;
  }

  .details__summary,
  .details__sections {
    grid-template-columns: 1fr;
  }
}

@media (prefers-reduced-motion: reduce) {
  .details-loading {
    animation: none;
  }
}
</style>
