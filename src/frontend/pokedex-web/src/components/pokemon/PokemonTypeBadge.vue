<script setup lang="ts">
defineProps<{
  name: string
}>()

function formatType(value: string): string {
  return value
    .split('-')
    .filter(Boolean)
    .map((part) => part.charAt(0).toUpperCase() + part.slice(1))
    .join(' ')
}
</script>

<template>
  <span class="type-badge" :class="`type-badge--${name}`">{{ formatType(name) }}</span>
</template>

<style scoped>
.type-badge {
  display: inline-block;
  padding: var(--space-1) var(--space-3);
  border: 0.12rem solid rgb(0 0 0 / 35%);
  border-radius: 999px;
  background: #718096;
  box-shadow: inset 0 0.1rem 0 rgb(255 255 255 / 32%);
  color: white;
  font-weight: 700;
  text-shadow: 0 0.08rem 0 rgb(0 0 0 / 45%);
}

.type-badge--normal {
  background: #767676;
}

.type-badge--fire {
  background: #c74422;
}

.type-badge--water {
  background: #3273c8;
}

.type-badge--electric {
  background: #b68000;
}

.type-badge--grass {
  background: #347a3c;
}

.type-badge--ice {
  background: #31828a;
}

.type-badge--fighting {
  background: #98402f;
}

.type-badge--poison {
  background: #86458e;
}

.type-badge--ground {
  background: #8b652d;
}

.type-badge--flying {
  background: #5969ad;
}

.type-badge--psychic {
  background: #b83261;
}

.type-badge--bug {
  background: #66791d;
}

.type-badge--rock {
  background: #76662f;
}

.type-badge--ghost {
  background: #585180;
}

.type-badge--dragon {
  background: #5940a7;
}

.type-badge--dark {
  background: #51433c;
}

.type-badge--steel {
  background: #65727a;
}

.type-badge--fairy {
  background: #a84f79;
}
</style>
