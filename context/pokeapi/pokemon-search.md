# PokéAPI Pokémon Search

PokéAPI does not provide a native partial-name search endpoint. The backend therefore builds a lightweight index from controlled calls to:

```text
GET pokemon?offset={offset}&limit={limit}
```

Retrieval continues according to the response `count` instead of assuming a fixed total. Only `results[].name` and `results[].url` are used. IDs are parsed from resource URLs, display names and artwork URLs use the existing list mapping, and no details endpoints are called.

The complete mapped index is cached in memory for 24 hours using `pokeapi:pokemon:search-index`. A shared load lock prevents unnecessary concurrent cold loads. A failed, cancelled, malformed, or incomplete load is not cached.

Application code trims and lowercases queries. Text queries match canonical names and rank exact, prefix, then contains results with ID ordering inside each group. All-digit queries match an exact positive ID only. Filtering and ordering happen before pagination; no matches return a successful empty page.
