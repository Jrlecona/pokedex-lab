# PokéAPI Pokémon Details

The backend uses the existing typed client to call:

```text
GET pokemon/{normalizedNameOrId}
```

Names are normalized to lowercase. Numeric identifiers must be positive. Route validation prevents arbitrary paths or query content from reaching PokéAPI.

Only these fields are deserialized:

- `id`, `name`, `height`, and `weight`
- `types[].slot` and `types[].type.name`
- `abilities[].slot`, `abilities[].is_hidden`, and `abilities[].ability.name`
- `stats[].base_stat` and `stats[].stat.name`

Height originates in decimetres and weight in hectograms. The public API provides those source units plus metres and kilograms.

The six required stats are `hp`, `attack`, `defense`, `special-attack`, `special-defense`, and `speed`. They are mapped by name rather than array order. Missing or duplicate required stats are rejected as invalid upstream data.

Types and abilities are ordered by source slot. No type, ability, species, or evolution follow-up requests are made. Artwork uses the same ID-derived official-artwork URL as the list.

PokéAPI 404 becomes public 404 Problem Details. Other upstream and malformed-data failures reuse the established 502/504 behavior. Successful responses are cached for 24 hours using `pokeapi:pokemon:details:{normalizedNameOrId}`; failures and 404 results are not cached.
