# Architecture

```text
Vue
 │
 │ HTTP
 ▼
ASP.NET Core API
 │
 │ Typed HttpClient
 ▼
PokéAPI
```

The Vue application communicates only with the ASP.NET Core API. It does not call PokéAPI directly. The backend owns external API integration and does not expose PokéAPI models through its public API.
