<script setup lang="ts">
import { ref, watch } from 'vue'
import { useDebounce } from '@/composables/useDebounce'

const props = defineProps<{
  modelValue: string
}>()

const emit = defineEmits<{
  search: [query: string]
}>()

const inputValue = ref(props.modelValue)
const debounce = useDebounce<string>((value) => emit('search', value), 300)

watch(
  () => props.modelValue,
  (value) => {
    inputValue.value = value
    debounce.cancel()
  },
)

function normalize(value: string): string {
  return value.trim().toLowerCase()
}

function handleInput(event: Event): void {
  inputValue.value = (event.target as HTMLInputElement).value
  debounce.schedule(normalize(inputValue.value))
}

function submit(): void {
  debounce.flush(normalize(inputValue.value))
}

function clear(): void {
  inputValue.value = ''
  debounce.cancel()
  emit('search', '')
}
</script>

<template>
  <form class="pokemon-search" role="search" @submit.prevent="submit">
    <label for="pokemon-search-input">Search by name or Pokédex number</label>
    <div class="pokemon-search__controls">
      <input
        id="pokemon-search-input"
        :value="inputValue"
        type="search"
        name="query"
        autocomplete="off"
        placeholder="Try “pikachu”, “char”, or “25”"
        @input="handleInput"
      />
      <button type="submit">Search</button>
      <button
        v-if="inputValue"
        class="pokemon-search__clear"
        type="button"
        aria-label="Clear Pokémon search"
        @click="clear"
      >
        Clear
      </button>
    </div>
  </form>
</template>

<style scoped>
.pokemon-search {
  margin-bottom: var(--space-6);
  padding: var(--space-4);
  border: 0.16rem solid var(--color-border);
  border-radius: var(--radius-medium);
  background: rgb(255 255 255 / 48%);
  box-shadow: inset 0 0 1rem rgb(34 64 46 / 10%);
}

label {
  display: block;
  margin-bottom: var(--space-2);
  color: var(--color-heading);
  font-weight: 900;
}

.pokemon-search__controls {
  display: grid;
  grid-template-columns: minmax(0, 1fr) auto auto;
  gap: var(--space-2);
}

input {
  width: 100%;
  min-height: 2.9rem;
  padding: var(--space-2) var(--space-4);
  border: 0.14rem solid #263c32;
  border-radius: 999px;
  background: #f8fbf2;
  color: var(--color-foreground);
  box-shadow: inset 0 0.16rem 0.35rem rgb(30 54 40 / 16%);
}

button {
  min-height: 2.9rem;
  padding: var(--space-2) var(--space-4);
  border: 0.14rem solid #111c17;
  border-radius: 999px;
  background: linear-gradient(#394a42, #18251f);
  box-shadow: 0 0.2rem 0 #09100d;
  color: white;
  cursor: pointer;
  font-weight: 800;
}

.pokemon-search__clear {
  border-color: #7d1024;
  background: linear-gradient(#dc3150, #9d1630);
  box-shadow: 0 0.2rem 0 #650b1b;
}

@media (max-width: 36rem) {
  .pokemon-search__controls {
    grid-template-columns: 1fr 1fr;
  }

  input {
    grid-column: 1 / -1;
  }
}
</style>
