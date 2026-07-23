# PokéAPI Pokémon List

The backend calls the configured PokéAPI base URL with:

```text
GET pokemon?offset={offset}&limit={limit}
```

Public one-based pagination maps to `offset = (page - 1) * pageSize` and `limit = pageSize`.

Only `count`, `results[].name`, and `results[].url` are deserialized. The numeric identifier is parsed from the final non-empty URL path segment without depending on the PokéAPI host or a trailing slash. Missing or malformed fields are treated as invalid upstream responses.

The list does not make Pokémon detail requests. Official artwork is derived from the identifier:

```text
https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/{id}.png
```

Successful source pages are cached in memory for 30 minutes using `pokeapi:pokemon:list:{offset}:{limit}`. Failed requests and invalid responses are not cached.
