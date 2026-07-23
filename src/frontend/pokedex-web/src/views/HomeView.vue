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
    <h1 id="home-heading">Pokedex Lab</h1>
    <p class="intro">Browse Pokémon from the Pokedex API.</p>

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
.intro {
  margin-bottom: var(--space-6);
  color: var(--color-muted);
}

.empty-state {
  padding: var(--space-8);
  border: 1px solid var(--color-border);
  border-radius: var(--radius-medium);
  background: var(--color-surface);
  text-align: center;
}
</style>
