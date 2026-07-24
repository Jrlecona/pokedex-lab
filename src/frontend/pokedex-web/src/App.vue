<script setup lang="ts">
import { onMounted } from 'vue'
import { RouterLink, RouterView } from 'vue-router'
import { useFavoritesStore } from '@/stores/favoritesStore'

const favorites = useFavoritesStore()

onMounted(() => {
  void favorites.loadFavorites().catch(() => undefined)
})
</script>

<template>
  <div class="app-shell">
    <header class="app-header">
      <div class="app-header__content">
        <div class="device-lights" aria-hidden="true">
          <span class="device-lights__lens"></span>
          <span class="device-lights__dot device-lights__dot--red"></span>
          <span class="device-lights__dot device-lights__dot--yellow"></span>
          <span class="device-lights__dot device-lights__dot--green"></span>
        </div>

        <RouterLink class="app-title" to="/" aria-label="Pokedex Lab home">
          <span>Pokedex</span>
          <small>LAB</small>
        </RouterLink>

        <nav aria-label="Primary navigation">
          <RouterLink to="/">
            <span aria-hidden="true">◉</span>
            Pokémon
          </RouterLink>
          <RouterLink to="/favorites">
            <span aria-hidden="true">♥</span>
            Favorites
          </RouterLink>
        </nav>
      </div>
    </header>

    <main class="app-main">
      <RouterView />
    </main>
  </div>
</template>

<style scoped>
.app-shell {
  width: min(100% - (2 * var(--space-4)), 78rem);
  min-height: calc(100vh - (2 * var(--space-6)));
  margin: var(--space-6) auto;
  overflow: hidden;
  border: 0.3rem solid #4f0817;
  border-radius: 1.8rem;
  background: var(--color-pokedex-red);
  box-shadow: var(--shadow-device);
}

.app-header {
  position: relative;
  border-bottom: 0.35rem solid #710c22;
  background:
    linear-gradient(165deg, rgb(255 255 255 / 22%), transparent 35%),
    linear-gradient(100deg, var(--color-pokedex-red-light), var(--color-pokedex-red) 45%, #b31131);
  box-shadow: 0 0.35rem 0 rgb(255 255 255 / 12%);
}

.app-header__content {
  display: grid;
  grid-template-columns: auto 1fr auto;
  align-items: center;
  min-height: 7.5rem;
  gap: var(--space-6);
  padding: var(--space-4) clamp(var(--space-4), 4vw, var(--space-8));
}

.device-lights {
  display: flex;
  align-items: flex-start;
  gap: var(--space-2);
  align-self: stretch;
}

.device-lights span {
  display: block;
  border: 0.16rem solid #4f0817;
  border-radius: 50%;
  box-shadow: inset 0.16rem 0.16rem 0 rgb(255 255 255 / 50%), 0 0.16rem 0 rgb(79 8 23 / 55%);
}

.device-lights__lens {
  width: 3.5rem;
  height: 3.5rem;
  border: 0.32rem solid #e9f6f7 !important;
  background: radial-gradient(circle at 35% 30%, white 0 9%, #62dfff 12%, #1599d1 48%, #07538b);
  box-shadow: 0 0 0 0.16rem #4f0817, inset 0.2rem 0.2rem 0 rgb(255 255 255 / 45%) !important;
}

.device-lights__dot {
  width: 0.9rem;
  height: 0.9rem;
}

.device-lights__dot--red {
  background: #f02d38;
}

.device-lights__dot--yellow {
  background: #ffd33d;
}

.device-lights__dot--green {
  background: #45c85b;
}

.app-title {
  justify-self: center;
  color: var(--color-pokemon-yellow);
  font-family: var(--font-display);
  font-size: clamp(2rem, 5vw, 3.8rem);
  font-weight: 900;
  font-style: italic;
  letter-spacing: -0.09em;
  line-height: 0.78;
  text-decoration: none;
  transform: rotate(-2deg);
  -webkit-text-stroke: 0.11em var(--color-pokemon-blue);
  paint-order: stroke fill;
  text-shadow:
    0.06em 0.08em 0 #173d79,
    0.1em 0.13em 0 #0d2650;
}

.app-title small {
  display: block;
  margin-top: 0.7em;
  color: white;
  font-family: var(--font-family);
  font-size: 0.22em;
  font-style: normal;
  letter-spacing: 0.62em;
  text-align: center;
  -webkit-text-stroke: 0;
  text-shadow: none;
}

nav a {
  display: inline-flex;
  align-items: center;
  gap: var(--space-2);
  padding: var(--space-2) var(--space-4);
  border: 0.15rem solid #5c091a;
  border-radius: 999px;
  background: #f5f0d8;
  box-shadow: 0 0.22rem 0 #6b0c20;
  color: #4d101c;
  font-weight: 800;
  text-decoration: none;
}

nav {
  display: flex;
  gap: var(--space-2);
}

nav a.router-link-active {
  background: var(--color-pokemon-yellow);
}

.app-main {
  width: min(100% - (2 * clamp(var(--space-4), 4vw, var(--space-8))), var(--content-width));
  min-height: 35rem;
  margin: clamp(var(--space-4), 4vw, var(--space-8)) auto;
  padding: clamp(var(--space-4), 4vw, var(--space-8));
  border: 0.45rem solid #30363b;
  border-radius: var(--radius-large);
  background:
    linear-gradient(rgb(255 255 255 / 15%) 1px, transparent 1px),
    linear-gradient(90deg, rgb(255 255 255 / 15%) 1px, transparent 1px),
    var(--color-screen);
  background-size: 1.25rem 1.25rem;
  box-shadow:
    inset 0 0 1.8rem rgb(26 48 36 / 24%),
    0 0.45rem 0 #750d22,
    0 0 0 0.22rem #e9edf0;
}

@media (max-width: 42rem) {
  .app-shell {
    width: calc(100% - var(--space-3));
    min-height: calc(100vh - var(--space-3));
    margin: var(--space-2) auto;
    border-radius: 1.2rem;
  }

  .app-header__content {
    grid-template-columns: auto 1fr;
    min-height: 6.5rem;
    gap: var(--space-3);
  }

  .device-lights__lens {
    width: 2.65rem;
    height: 2.65rem;
  }

  .device-lights__dot {
    display: none !important;
  }

  nav {
    display: none;
  }

  .app-title {
    justify-self: end;
    font-size: clamp(2rem, 12vw, 3rem);
  }

  .app-main {
    width: calc(100% - (2 * var(--space-4)));
    margin: var(--space-6) auto;
    padding: var(--space-4);
  }
}
</style>
