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

## Backend platform

- ASP.NET Core controllers define API endpoints.
- Built-in Problem Details and a centralized `IExceptionHandler` provide stable error responses.
- Unexpected exceptions are logged with request path and trace identifier.
- Built-in HTTP logging records method, path, response status, and duration without bodies, cookies, authorization headers, or external payloads.
- Strongly typed `PokeApi` options are validated during startup.
- `/health` reports process health without calling external services.
- OpenAPI and Swagger UI remain available only in Development.

Exception handling is registered before request logging and endpoint middleware so it can handle downstream failures consistently.
