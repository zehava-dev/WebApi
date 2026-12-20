---
name: add-endpoint
description: Adds a new REST resource to this shop API through every layer - repository, service, Program.cs registration, DTOs, AutoMapper maps and controller. Use when asked to add a new endpoint, resource, entity API or CRUD controller.
argument-hint: "[EntityName]"
---

# Add a new resource

Resource to add: $ARGUMENTS

If no resource is given, ask which one.

Dependencies go one way: `WebApi` -> `Service` -> `Repository` -> `Enitity`. Keep the spelling `Enitity`.

## Placeholders

| Placeholder | Meaning | Example |
|---|---|---|
| `{Entity}` | Entity class, singular | `Supplier` |
| `{Entities}` | `DbSet` name, plural | `Suppliers` |
| `{entity}` | Variable name | `supplier` |

## 1. Check before writing

1. Read `.claude/rules/rest-api.md`. If it differs from the templates below, the rule wins.
2. Find the entity in `Enitity/Models` and its `DbSet` in `_330899386Context.cs`. Read its properties and key type. The templates assume an `int Id` key.
3. If the entity is missing, stop and tell the user. The project is database-first: the table must exist in SQL Server, and the user regenerates the models with EF Core Power Tools after adding the table to `Enitity/efpt.config.json`. Do not hand-write generated models, add migrations or change the database.
4. Search for existing `{Entity}` files in `Repository`, `Service`, `DTO` and `WebApi/Controllers`. If some exist, extend them instead of creating duplicates.
5. Run `dotnet build WebApi.slnx` and note any errors that already exist.

Create all five operations unless the user asks for fewer. If fewer, leave the others out of every layer; do not leave empty stubs.

## 2. Repository

`Repository/I{Entity}Repository.cs`

```csharp
using Enitity.Models;

namespace Repository
{
    public interface I{Entity}Repository
    {
        Task<IEnumerable<{Entity}>> Get();
        Task<{Entity}?> Get(int id);
        Task<{Entity}> Post({Entity} {entity});
        Task<bool> Put(int id, {Entity} {entity});
        Task<bool> Delete(int id);
    }
}
```

`Repository/{Entity}Repository.cs`

```csharp
using Enitity.Models;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class {Entity}Repository : I{Entity}Repository
    {
        _330899386Context myShop;

        public {Entity}Repository(_330899386Context myShop)
        {
            this.myShop = myShop;
        }

        public async Task<IEnumerable<{Entity}>> Get()
        {
            return await myShop.{Entities}.ToListAsync();
        }

        public async Task<{Entity}?> Get(int id)
        {
            return await myShop.{Entities}.FindAsync(id);
        }

        public async Task<{Entity}> Post({Entity} {entity})
        {
            await myShop.{Entities}.AddAsync({entity});
            await myShop.SaveChangesAsync();
            return {entity};
        }

        public async Task<bool> Put(int id, {Entity} {entity})
        {
            {Entity}? existing = await myShop.{Entities}.FindAsync(id);
            if (existing == null)
                return false;

            {entity}.Id = id;
            myShop.Entry(existing).CurrentValues.SetValues({entity});
            await myShop.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Delete(int id)
        {
            {Entity}? existing = await myShop.{Entities}.FindAsync(id);
            if (existing == null)
                return false;

            myShop.{Entities}.Remove(existing);
            await myShop.SaveChangesAsync();
            return true;
        }
    }
}
```

- `Put` and `Delete` return `false` when the row does not exist, so the controller can return 404.
- `SetValues` overwrites every scalar column. If `{Entity}ReqDTO` leaves out a column, assign only the supplied properties on `existing` instead, or the missing column is cleared.

## 3. Service

`Service/I{Entity}Service.cs`

```csharp
using Enitity.Models;

namespace Service
{
    public interface I{Entity}Service
    {
        Task<IEnumerable<{Entity}>> Get();
        Task<{Entity}?> Get(int id);
        Task<{Entity}> Post({Entity} {entity});
        Task<bool> Put(int id, {Entity} {entity});
        Task<bool> Delete(int id);
    }
}
```

`Service/{Entity}Service.cs`

```csharp
using Enitity.Models;
using Repository;

namespace Service
{
    public class {Entity}Service : I{Entity}Service
    {
        I{Entity}Repository repository;

        public {Entity}Service(I{Entity}Repository repository)
        {
            this.repository = repository;
        }

        public async Task<IEnumerable<{Entity}>> Get()
        {
            return await repository.Get();
        }

        public async Task<{Entity}?> Get(int id)
        {
            return await repository.Get(id);
        }

        public async Task<{Entity}> Post({Entity} {entity})
        {
            return await repository.Post({entity});
        }

        public async Task<bool> Put(int id, {Entity} {entity})
        {
            return await repository.Put(id, {entity});
        }

        public async Task<bool> Delete(int id)
        {
            return await repository.Delete(id);
        }
    }
}
```

Business rules go here, not in the controller or repository.

## 4. Registration

In `WebApi/Program.cs`, next to the other registrations:

```csharp
builder.Services.AddTransient<I{Entity}Repository, {Entity}Repository>();
builder.Services.AddTransient<I{Entity}Service, {Entity}Service>();
```

## 5. DTOs

`DTO/{Entity}DTO.cs`, with the entity's real properties in place of `Name`:

```csharp
using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public record {Entity}ResDTO
    (
        int Id,
        string Name
    );

    public record {Entity}ReqDTO
    (
        [Required]
        string Name
    );
}
```

- Name and type each parameter exactly like the entity property, including nullability (`int?`). AutoMapper matches by name.
- `ReqDTO` has no `Id`: it comes from the route or the database.
- Add `[Required]`, `[StringLength]` and similar to match the column limits in `_330899386Context.cs`.
- Never put entities or navigation properties in a DTO, and never return secrets such as passwords.

## 6. Mapping

In the `UserMappingProfile` constructor in `WebApi/Mapper.cs`, which holds the maps for all resources:

```csharp
CreateMap<{Entity}, {Entity}ResDTO>();
CreateMap<{Entity}ReqDTO, {Entity}>();
```

If a DTO name must differ from the entity's, configure it explicitly: `ForCtorParam` when mapping to a record, `ForMember` when mapping to an entity.

## 7. Controller

`WebApi/Controllers/{Entities}Controller.cs` (plural, because the route comes from the class name)

```csharp
using AutoMapper;
using DTO;
using Enitity.Models;
using Microsoft.AspNetCore.Mvc;
using Service;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class {Entities}Controller : ControllerBase
    {
        I{Entity}Service service;
        IMapper mapper;

        public {Entities}Controller(I{Entity}Service service, IMapper mapper)
        {
            this.service = service;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<{Entity}ResDTO>>> Get()
        {
            IEnumerable<{Entity}> {entity}List = await service.Get();
            return Ok(mapper.Map<IEnumerable<{Entity}>, IEnumerable<{Entity}ResDTO>>({entity}List));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<{Entity}ResDTO>> Get(int id)
        {
            {Entity}? {entity} = await service.Get(id);
            if ({entity} == null)
                return NotFound();

            return Ok(mapper.Map<{Entity}, {Entity}ResDTO>({entity}));
        }

        [HttpPost]
        public async Task<ActionResult<{Entity}ResDTO>> Post([FromBody] {Entity}ReqDTO {entity}ReqDTO)
        {
            {Entity} {entity} = mapper.Map<{Entity}ReqDTO, {Entity}>({entity}ReqDTO);
            {Entity} created = await service.Post({entity});
            {Entity}ResDTO {entity}ResDTO = mapper.Map<{Entity}, {Entity}ResDTO>(created);

            return CreatedAtAction(nameof(Get), new { id = {entity}ResDTO.Id }, {entity}ResDTO);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] {Entity}ReqDTO {entity}ReqDTO)
        {
            {Entity} {entity} = mapper.Map<{Entity}ReqDTO, {Entity}>({entity}ReqDTO);
            if (!await service.Put(id, {entity}))
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await service.Delete(id))
                return NotFound();

            return NoContent();
        }
    }
}
```

`{id}` in the route attributes is literal, not a placeholder.

## 8. Verify

1. Run `dotnet build WebApi.slnx`. There must be no errors beyond those noted in step 1.
2. `WebApi/Mapper.cs` may still contain `using static DTO.ProductDTO;`, which refers to a type that does not exist and stops `WebApi` from compiling. Removing that line is the fix; tell the user about it. Until it is fixed, the new controller has not been verified.
3. Check that no placeholder is left in the new files.
4. There is no test project. If you run the app, use only GET requests unless the user approves writing: it connects to the real database.
5. Report the files created and changed, the new routes, and anything not verified. If other tables reference this one, mention that deleting a referenced row fails with a database error.
