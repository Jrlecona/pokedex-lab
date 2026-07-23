# AGENTS.md

## Project overview

Pokedex Lab is a learning-focused full-stack application using:

- ASP.NET Core
- .NET 10
- C#
- Vue 3
- TypeScript
- Vite
- PokéAPI

## Working principles

- Inspect the repository before making changes.
- Make small, reviewable changes.
- Do not modify unrelated files.
- Do not add dependencies without explaining their purpose.
- Do not expose secrets or credentials.
- Add or update tests when behavior changes.
- Update documentation when architecture or public behavior changes.
- Report assumptions and incomplete work clearly.

## Backend conventions

- Use nullable reference types.
- Use async APIs end to end.
- Propagate CancellationToken.
- Use dependency injection.
- Use System.Text.Json.
- Do not expose external PokéAPI models through the public API.
- Treat compiler warnings as errors.
- Prefer explicit and readable code over unnecessary abstractions.

## Frontend conventions

- Use Vue 3 Composition API.
- Use `<script setup lang="ts">`.
- - - - - - - - - - - - call PokéAPI directly from the fron- - - - - - - - - - - - call PokéAPI directly from the fronponen- - - - - - -d -eusable.
-## Architect-## Architeaints

Do not introduce the following unless explicitly requested:

- MediatR
- AutoMapper
- Generic repositories
- Event sourcing
- Kafka
- Kubernetes
- Microservices

## Verification

Backend changes must eventually pBackend changes must eventually pBackeo-changes
dotnet build
dotnet test
