---
name: add-endpoint
description: Creates a new API endpoint in this shop API, for a new or existing resource, through the controller, service and repository layers. Plans the DTO together with the user before writing code. Use when asked to add an endpoint, a controller action, or a new resource.
argument-hint: "[what the endpoint should do]"
---

# Create a new endpoint

Request: $ARGUMENTS

If the resource or the action is unclear, ask before continuing.

## 1. Look first, write nothing

1. Find the entity in `Enitity/Models` and its `DbSet` and column limits in `_330899386Context.cs`.
2. If the entity is missing, stop and tell the user. The models are generated from the database, so the user must create the table and regenerate them. Do not write models by hand.
3. Find the resource's existing controller, service, repository, DTOs and maps. Extend them instead of creating duplicates.
4. Run `dotnet build WebApi.slnx` and note errors that already exist.

## 2. STOP: plan the DTO with the user

Always do this, even when the DTO looks obvious, when an existing DTO could be reused, or when the user asked for the whole endpoint at once.

Show the user:

- the entity's properties and types
- a proposed request DTO (what the client sends) and response DTO (what the API returns), or why one is not needed
- for each property left out, the reason (for example, passwords are never returned)
- open questions: required fields, validation limits, names that differ from the entity, data from related tables

Then ask for approval or changes, and **end the turn**. Do not create or edit any file until the user has answered. If the user changes something, show the updated DTO and ask again. Continue only after clear approval, and use exactly the DTO that was approved.

## 3. Write the code

Work in this order, with only the methods this endpoint needs:

1. **DTO** (`DTO/{Entity}DTO.cs`): the approved positional records, named `{Entity}ReqDTO` and `{Entity}ResDTO` unless agreed otherwise.
2. **Repository** (`I{Entity}Repository`, `{Entity}Repository`): database access through `_330899386Context`.
3. **Service** (`I{Entity}Service`, `{Entity}Service`): business rules; calls the repository.
4. **Mapping**: add the maps to `UserMappingProfile` in `WebApi/Mapper.cs`.
5. **Registration**: add new classes to `WebApi/Program.cs`.
6. **Controller** (`WebApi/Controllers`): receives and returns DTOs, never entities.

### Dependency injection

- Receive every dependency through the constructor, by its interface. Never create a service or repository with `new`.
- Register every new service and repository as transient:

```csharp
builder.Services.AddTransient<I{Entity}Repository, {Entity}Repository>();
builder.Services.AddTransient<I{Entity}Service, {Entity}Service>();
```

### Async

- Use `async`/`await` in every layer when the work reaches the database or other I/O, with EF Core's async methods (`ToListAsync`, `FindAsync`, `SaveChangesAsync`).
- Keep methods that only compute something synchronous.
- Never use `.Result`, `.Wait()` or `async void`.

### AutoMapper

- Convert between entities and DTOs only in the controller, with the injected `IMapper`. Do not copy properties by hand.
- AutoMapper matches by name. If an approved DTO name differs from the entity's, configure it: `ForCtorParam` when mapping to a record, `ForMember` when mapping to an entity.

### Status codes

- GET: 200. POST that creates something: 201 with `CreatedAtAction`, pointing to a GET-by-id action that really works. PUT and DELETE: 204.
- Item not found: 404. Invalid input: 400.

## 4. Verify and report

1. Build again. There must be no new errors. If errors that already existed stop `WebApi` from compiling, say that the endpoint is not verified, and offer to fix them.
2. The app uses the real database. Do not send requests that write data without the user's approval.
3. Report the route, the files created or changed, and anything not verified.
