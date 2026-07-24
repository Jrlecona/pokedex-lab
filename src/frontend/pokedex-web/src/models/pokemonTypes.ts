export const pokemonTypeNames = [
  'normal',
  'fire',
  'water',
  'electric',
  'grass',
  'ice',
  'fighting',
  'poison',
  'ground',
  'flying',
  'psychic',
  'bug',
  'rock',
  'ghost',
  'dragon',
  'dark',
  'steel',
  'fairy',
] as const

export type PokemonTypeName = (typeof pokemonTypeNames)[number]

export interface PokemonTypePresentation {
  name: string
  displayName: string
  color: string
  foreground: string
  icon: string
  isKnown: boolean
}

type KnownPokemonTypePresentation = Omit<PokemonTypePresentation, 'name' | 'isKnown'>

export const pokemonTypeDefinitions = {
  normal: {
    displayName: 'Normal',
    color: '#eeeae0',
    foreground: '#171a19',
    icon: 'M12 2.2 14.2 9l6.6-2.3-4 5.7 4 5.7-6.6-2.3L12 22.6l-2.2-6.8-6.6 2.3 4-5.7-4-5.7L9.8 9 12 2.2Z',
  },
  fire: {
    displayName: 'Fire',
    color: '#f12d26',
    foreground: '#101313',
    icon: 'M13.3 2.2c.9 3.4-.2 5-1.8 6.5-1.2-2.1-3-3.3-3-3.3.2 2.8-2.8 4.8-2.8 8.5 0 4.2 3 7.4 7.1 7.4 4.3 0 7.5-3 7.5-7.4 0-3.1-1.8-6.1-4.3-8.2.1 2.8-.9 4.4-2.2 5.6.3-3.3.1-6.4-.5-9.1ZM12.7 12c1.6 1.6 2.8 3 2.8 4.8 0 1.7-1.2 3-3 3-1.9 0-3.2-1.3-3.2-3.1 0-1.4.8-2.5 2.1-3.7 0 1 .4 1.8 1.1 2.2.5-.8.6-1.8.2-3.2Z',
  },
  water: {
    displayName: 'Water',
    color: '#1684de',
    foreground: '#101313',
    icon: 'M12 2.2S5.1 10.3 5.1 15.1a6.9 6.9 0 0 0 13.8 0C18.9 10.3 12 2.2 12 2.2Zm-3 14.2c1.1 1.4 2.4 2.1 4.3 2.2-2.4 1.2-5.2-.2-5.8-2.7-.3-1.2.1-2.2.6-3 .1 1.4.3 2.4.9 3.5Z',
  },
  electric: {
    displayName: 'Electric',
    color: '#f9e108',
    foreground: '#101313',
    icon: 'm13.5 1.8-8 11.6 5.2-1.5-1 10.3 8.8-13-5.5 1.6.5-9Z',
  },
  grass: {
    displayName: 'Grass',
    color: '#20ad50',
    foreground: '#101313',
    icon: 'M20.8 3.2C11.3 3 4.1 6.9 3.4 13.3c-.5 4.4 2.8 7.5 7 7.5 6.9 0 10.4-7.6 10.4-17.6ZM7.2 16.9c2.2-3.2 5.1-5.9 9.3-8.4-2.9 2.8-4.7 5.2-5.8 8.8l-3.5-.4Zm4.1-4.9L8 10.2l1.4-1.4 3.1 1.7-1.2 1.5Zm2.8-2.4.1-3.5 2-.5-.3 2.8-1.8 1.2Z',
  },
  ice: {
    displayName: 'Ice',
    color: '#79d3e6',
    foreground: '#101313',
    icon: 'm11 2 2 0v4.3l3-1.8 1 1.8-3 1.7 3 1.7 3.7-2.1 1 1.8-3.7 2.1 3.7 2.1-1 1.8-3.7-2.1-3 1.7 3 1.7-1 1.8-3-1.8V22h-2v-4.3l-3 1.8-1-1.8 3-1.7-3-1.7-3.7 2.1-1-1.8L6 12.5l-3.7-2.1 1-1.8L7 10.7 10 9 7 7.3l1-1.8 3 1.8V2Z',
  },
  fighting: {
    displayName: 'Fighting',
    color: '#e65213',
    foreground: '#101313',
    icon: 'M4.2 5.2h2.6v6H4.2v-6Zm3.5-1.1h2.6v7.1H7.7V4.1Zm3.6-1h2.6v8.1h-2.6V3.1Zm3.6 1h2.6v7.1h-2.6V4.1Zm3.5 2h2.2v7.8c0 4.7-3.2 7.1-7.5 7.1h-3.2v-5.3H6.8a2.8 2.8 0 0 1-2.8-2.8v-.7h10.2v3.1h1.1c2 0 3.1-1.4 3.1-3.3V6.1Z',
  },
  poison: {
    displayName: 'Poison',
    color: '#7e3b91',
    foreground: '#ffffff',
    icon: 'M12 3.1c-4.9 0-8.8 3.3-8.8 7.5 0 2.9 1.8 5.1 4.4 6.4l-.7 3.9h2.4l.5-2.8c.7.1 1.4.2 2.2.2s1.5-.1 2.2-.2l.5 2.8h2.4l-.7-3.9c2.6-1.3 4.4-3.5 4.4-6.4 0-4.2-3.9-7.5-8.8-7.5Zm-3.1 8.8a2 2 0 1 1 0-4 2 2 0 0 1 0 4Zm6.2 0a2 2 0 1 1 0-4 2 2 0 0 1 0 4Z',
  },
  ground: {
    displayName: 'Ground',
    color: '#e8bf61',
    foreground: '#101313',
    icon: 'M2.2 19.8 6.4 8.9h4.1L9 13.4l-.6 6.4H2.2Zm7.7 0 .7-6.1 4.1-9.5h4.1l3 15.6H9.9Z',
  },
  flying: {
    displayName: 'Flying',
    color: '#ad98f4',
    foreground: '#101313',
    icon: 'M20.9 4.1c-1.1 5.8-4.9 8.6-10.4 8.2 3.8 1.4 7.1.8 9.5-.9-2.2 5.4-6.7 8.1-13.8 6.8l-3.1-.6 3-1.7c-1.8-.4-2.8-1.2-3.7-2.2 6.8.7 11.3-1.9 13.4-7.6-2.8 2.6-6.2 3.8-10.2 3.5 5.7-.7 9.9-2.5 15.3-5.5Z',
  },
  psychic: {
    displayName: 'Psychic',
    color: '#f63c8e',
    foreground: '#101313',
    icon: 'M12.2 3.2a8.8 8.8 0 1 0 7.7 13.1c-2.1 2.1-5.2 3-8 2.1-3-.9-5.1-3.5-5.1-6.6 0-3 2.1-5.5 5-5.5 2.7 0 4.9 2 4.9 4.6 0 2.4-1.8 4.2-4 4.2-2 0-3.5-1.4-3.5-3.2 0-1.5 1.1-2.7 2.5-2.7 1.2 0 2.1.8 2.1 1.8 0 .8-.6 1.4-1.3 1.4-.5 0-.9-.3-.9-.7 0-.3.2-.6.5-.6-.2-.3-.5-.5-.9-.5-.7 0-1.2.6-1.2 1.3 0 1.1.9 1.9 2.1 1.9 1.6 0 2.8-1.3 2.8-3 0-2-1.6-3.5-3.7-3.5-2.5 0-4.5 2-4.5 4.7 0 3.2 2.6 5.8 5.9 5.8 3.9 0 7-3.1 7-7.1 0-4.5-3.7-8.1-8.4-7.9Z',
  },
  bug: {
    displayName: 'Bug',
    color: '#99d61d',
    foreground: '#101313',
    icon: 'm7.2 3 2.4 3.4h4.8L16.8 3l1.5 1.1-2 2.9c2.2 1.4 3.6 3.9 3.6 7v4.8h-3.2V22h-2v-3.2H9.3V22h-2v-3.2H4.1V14c0-3.1 1.4-5.6 3.6-7l-2-2.9L7.2 3Zm1.3 5.7c-.9 1.1-1.4 2.8-1.4 5.1v2h3.8V8.7H8.5Zm4.6 0v7.1h3.8v-2c0-2.3-.5-4-1.4-5.1h-2.4Z',
  },
  rock: {
    displayName: 'Rock',
    color: '#bd7900',
    foreground: '#101313',
    icon: 'm3 8.1 6-5h6.1l1.5 3 3.5-1 1.9 5.8-4.2 4.2-1.4 4.8-5.4 1.4-3.2-3.5-4.8-1.4V8.1Zm6.4-2.7L5.5 8.8l.6 5.5 4.2 1.2 4.2-3.2-1.1-6.9h-4Z',
  },
  ghost: {
    displayName: 'Ghost',
    color: '#6f3bd1',
    foreground: '#ffffff',
    icon: 'M12 3.2c-4.8 0-8.2 3.8-8.2 8.7v9l3.2-2 2.5 2 2.5-2 2.5 2 2.5-2 3.2 2v-9c0-4.9-3.4-8.7-8.2-8.7Zm-3 9.3c-1.1 0-2-.9-2-2 .8.5 1.6.7 2.5.6.8-.1 1.5-.5 2.1-1.1-.1 1.4-1.1 2.5-2.6 2.5Zm6 0c-1.5 0-2.5-1.1-2.6-2.5.6.6 1.3 1 2.1 1.1.9.1 1.7-.1 2.5-.6 0 1.1-.9 2-2 2Z',
  },
  dragon: {
    displayName: 'Dragon',
    color: '#d8b900',
    foreground: '#101313',
    icon: 'M4.1 4.2c5.7-.8 10 .7 12.7 4.5l3.1-3.4-.5 6.2 2.4 2.5-4.6.6-2.4 5.2-1.5-5.6-4.8-2.8 3.4-.6C9.8 7.5 7.3 5.5 4.1 4.2Zm5 8.6 3.6 2.1-1.9 5.3-2.5-4.3-4.8-1.1 5.6-2Z',
  },
  dark: {
    displayName: 'Dark',
    color: '#214d66',
    foreground: '#ffffff',
    icon: 'M14.5 2.4a9.8 9.8 0 1 0 7 15.6A8.4 8.4 0 0 1 14.5 2.4Zm-1.7 4.3a6.6 6.6 0 0 0 2.9 10.7A6.6 6.6 0 1 1 12.8 6.7Z',
  },
  steel: {
    displayName: 'Steel',
    color: '#9ea5ad',
    foreground: '#101313',
    icon: 'm6.1 3.6-4 8.4 4 8.4h3.3l2.6-4.2 2.6 4.2h3.3l4-8.4-4-8.4h-4L12 7 10.1 3.6h-4Zm1.3 3.2h2l2.6 4.5 2.6-4.5h2l2.5 5.2-2.5 5.2h-.8L12 11.1l-3.8 6.1h-.8L4.9 12l2.5-5.2Z',
  },
  fairy: {
    displayName: 'Fairy',
    color: '#ef5bec',
    foreground: '#101313',
    icon: 'M12 2.3c.5 4.5 2.2 7.2 5.4 8.1-3.2 1-4.9 3.7-5.4 8.2-.5-4.5-2.2-7.2-5.4-8.2 3.2-.9 4.9-3.6 5.4-8.1Zm6.4 11.4c.3 2.1 1.1 3.4 2.7 3.9-1.6.4-2.4 1.7-2.7 3.8-.3-2.1-1.1-3.4-2.7-3.8 1.6-.5 2.4-1.8 2.7-3.9ZM5.6 2.6c.2 1.7.9 2.7 2.2 3.1-1.3.4-2 1.4-2.2 3.1-.2-1.7-.9-2.7-2.2-3.1 1.3-.4 2-1.4 2.2-3.1Z',
  },
} satisfies Record<PokemonTypeName, KnownPokemonTypePresentation>

const unknownTypeIcon =
  'M9.4 8.6a2.7 2.7 0 0 1 5.2.9c0 1.8-2.6 2.1-2.6 4.1v.5h-2v-.8c0-2.9 2.6-3.3 2.6-4.1a.8.8 0 0 0-1.6-.1L9.4 8.6ZM11 16.5h2v2h-2v-2ZM12 2.5a9.5 9.5 0 1 0 0 19 9.5 9.5 0 0 0 0-19Zm0 2a7.5 7.5 0 1 1 0 15 7.5 7.5 0 0 1 0-15Z'

export function isPokemonTypeName(value: string): value is PokemonTypeName {
  return Object.prototype.hasOwnProperty.call(pokemonTypeDefinitions, value)
}

export function getPokemonTypePresentation(name: string): PokemonTypePresentation {
  const normalizedName = name.trim().toLowerCase()
  if (isPokemonTypeName(normalizedName)) {
    return {
      name: normalizedName,
      ...pokemonTypeDefinitions[normalizedName],
      isKnown: true,
    }
  }

  return {
    name: normalizedName || 'unknown',
    displayName: formatTypeName(normalizedName),
    color: '#718096',
    foreground: '#ffffff',
    icon: unknownTypeIcon,
    isKnown: false,
  }
}

function formatTypeName(value: string): string {
  const displayName = value
    .split('-')
    .filter(Boolean)
    .map((part) => part.charAt(0).toUpperCase() + part.slice(1))
    .join(' ')

  return displayName || 'Unknown'
}
