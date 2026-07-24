<script setup lang="ts">
import { computed } from 'vue'
import { getPokemonTypePresentation } from '@/models/pokemonTypes'

const props = withDefaults(
  defineProps<{
    name: string
    variant?: 'icon' | 'badge'
  }>(),
  {
    variant: 'badge',
  },
)

const type = computed(() => getPokemonTypePresentation(props.name))
const accessibleName = computed(() => `${type.value.displayName} type`)
const style = computed(() => ({
  '--type-color': type.value.color,
  '--type-foreground': type.value.foreground,
}))
</script>

<template>
  <span
    class="type-badge"
    :class="`type-badge--${variant}`"
    :style="style"
    :data-type="type.name"
    :data-known-type="type.isKnown"
    :role="variant === 'icon' ? 'img' : undefined"
    :aria-label="variant === 'icon' ? accessibleName : undefined"
    :title="accessibleName"
  >
    <span class="type-badge__symbol" aria-hidden="true">
      <svg viewBox="0 0 24 24" aria-hidden="true" focusable="false">
        <path :d="type.icon" />
      </svg>
    </span>
    <span v-if="variant === 'badge'" class="type-badge__name">{{ type.displayName }}</span>
  </span>
</template>

<style scoped>
.type-badge {
  --type-color: #718096;
  --type-foreground: #ffffff;

  display: inline-flex;
  align-items: center;
  justify-content: center;
  flex: 0 0 auto;
  border: 0.12rem solid rgb(0 0 0 / 36%);
  background: var(--type-color);
  box-shadow:
    inset 0 0.1rem 0 rgb(255 255 255 / 35%),
    0 0.16rem 0 rgb(23 37 30 / 28%);
  color: var(--type-foreground);
}

.type-badge--badge {
  gap: var(--space-2);
  min-height: 2.5rem;
  padding: var(--space-1) var(--space-3) var(--space-1) var(--space-1);
  border-radius: 999px;
}

.type-badge--icon {
  width: 2.5rem;
  height: 2.5rem;
  border-radius: 50%;
}

.type-badge__symbol {
  display: grid;
  width: 2rem;
  height: 2rem;
  place-items: center;
  border-radius: 50%;
}

.type-badge__symbol svg {
  width: 1.45rem;
  height: 1.45rem;
  fill: currentcolor;
}

.type-badge__name {
  color: inherit;
  font-weight: 800;
  line-height: 1;
  text-shadow: 0 0.08rem 0 rgb(0 0 0 / 32%);
}
</style>
