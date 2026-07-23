<script setup lang="ts">
import { watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AppErrorState from '@/components/common/AppErrorState.vue'
import AppLoadingSkeleton from '@/components/common/AppLoadingSkeleton.vue'
import AppPagination from '@/components/common/AppPagination.vue'
import PokemonGrid from '@/components/pokemon/PokemonGrid.vue'
import { usePokemonList } from '@/composables/usePokemonList'

const route = useRoute()
const router = useRouter()
const pokemonList = usePokemonList()

function parsePage(value: unknown): number {
  const raw = Array.isArray(value) ? value[0] : value
  if (typeof raw !== 'string' || !/^[1-9]\d*$/.test(raw)) return 1

  const parsed = Number(raw)
  return Number.isSafeInteger(parsed) ? parsed : 1
}

watch(
  () => route.query.page,
  async (queryPage) => {
    const normalizedPage = parsePage(queryPage)
    const canonicalQuery = String(normalizedPage)

    if (queryPage !== canonicalQuery) {
      await router.replace({ query: { ...route.query, page: canonicalQuery } })
      return
    }

    await pokemonList.loadPage(normalizedPage)
  },
  { immediate: true },
)

function changePage(page: number): void {
  void router.push({ query: { ...route.query, page: String(page) } })
}
</script>

<template>
  <section aria-labelledby="home-heading">
    <div class="screen-heading">
      <span class="screen-heading__light" aria-hidden="true"></span>
      <div>
        <p class="screen-heading__eyebrow">National Pokédex</p>
        <h1 id="home-heading">Pokedex Lab</h1>
      </div>
      <span class="screen-heading__speaker" aria-hidden="true"></span>
    </div>
    <p class="intro">Select a Pokémon record to inspect its field data.</p>

    <AppLoadingSkeleton v-if="pokemonList.isLoading.value" />
    <AppErrorState
      v-else-if="pokemonList.error.value"
      :message="pokemonList.error.value"
      @retry="pokemonList.retry"
    />
    <p v-else-if="!pokemonList.hasItems.value" class="empty-state" role="status">
      No Pokémon were found.
    </p>
    <template v-else>
      <PokemonGrid :pokemon="pokemonList.items.value" />
      <AppPagination
        :page="pokemonList.page.value"
        :total-pages="pokemonList.totalPages.value"
        @page-change="changePage"
      />
    </template>
  </section>
</template>

<style scoped>
.screen-heading {
  display: grid;
  grid-template-columns: auto 1fr auto;
  align-items: center;
  gap: var(--space-4);
  margin-bottom: var(--space-6);
  padding-bottom: var(--space-4);
  border-bottom: 0.16rem solid rgb(38 60 50 / 28%);
}

.screen-heading__eyebrow {
  margin: 0 0 var(--space-1);
  color: var(--color-muted);
  font-size: 0.75rem;
  font-weight: 900;
  letter-spacing: 0.18em;
  text-transform: uppercase;
}

.screen-heading h1 {
  margin: 0;
  font-family: var(--font-display);
  font-size: clamp(1.8rem, 4vw, 2.8rem);
  letter-spacing: -0.04em;
}

.screen-heading__light {
  width: 1.15rem;
  height: 1.15rem;
  border: 0.14rem solid #651122;
  border-radius: 50%;
  background: #e3223e;
  box-shadow: inset 0.12rem 0.12rem 0 rgb(255 255 255 / 45%);
}

.screen-heading__speaker {
  width: 3.5rem;
  height: 1.5rem;
  background: repeating-linear-gradient(
    to bottom,
    transparent 0 0.18rem,
    rgb(23 37 30 / 65%) 0.18rem 0.28rem
  );
}

.intro {
  margin-bottom: var(--space-6);
  color: var(--color-muted);
  font-weight: 600;
}

.empty-state {
  padding: var(--space-8);
  border: 0.16rem solid var(--color-border);
  border-radius: var(--radius-medium);
  background: var(--color-surface);
  text-align: center;
  box-shadow: inset 0 0 1rem rgb(23 37 30 / 10%);
}
</style>
