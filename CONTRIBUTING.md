# Contributing

## Prerequisites

- .NET 10 SDK
- Git

## Before submitting

```bash
dotnet restore LaravelSharp.sln
dotnet build LaravelSharp.sln
dotnet test LaravelSharp.sln
```

## Guidelines

- Keep modules independent and avoid circular references.
- Use nullable reference types and asynchronous APIs.
- Parameterize all database values; SQL injection protection is mandatory.
- Add focused tests for public behavior.
- Document public APIs and update `DEVELOPMENT_STATUS.md`.
- Do not commit `bin/`, `obj/`, `*.dll`, `*.pdb`, or generated coverage files.
