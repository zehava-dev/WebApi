---
paths:
  - "WebApi/Controllers/**/*"
---

# REST API guidelines for controllers

## Paths

- Use plural nouns for resource paths: `api/products`, `api/orders`, `api/categories`, `api/users`.
- Routes come from `[Route("api/[controller]")]`, so name the controller class in the plural: `ProductsController`, not `ProductController`.

## Status codes

| Action | Success | Resource not found |
|---|---|---|
| GET | 200 `Ok(dto)` | 404 `NotFound()` |
| POST (creates a resource) | 201 `CreatedAtAction(...)` | - |
| PUT | 204 `NoContent()` | 404 `NotFound()` |
| DELETE | 204 `NoContent()` | 404 `NotFound()` |

- POST returns the created resource as a DTO, with a location that points to the GET-by-id action: `CreatedAtAction(nameof(Get), new { id = dto.Id }, dto)`.
- Never use `NoContent()` to mean "not found".
- An empty collection is not "not found": return 200 with an empty list.
- A POST that creates nothing, such as login, returns 200 instead of 201.

## DTOs only

- Accept and return only types from the `DTO` project, never entities from `Enitity.Models`.
- This includes the declared return type: `Task<ActionResult<ProductResDTO>>`, not `Task<ActionResult<Product>>`.
- Map between entities and DTOs in the controller with the injected `IMapper`. Add missing maps to `UserMappingProfile` in `WebApi/Mapper.cs`.

## Async

- Actions that call a service for data are `async`, return `Task<ActionResult<T>>` or `Task<IActionResult>`, and `await` the call.
- Never use `async void`, `.Result` or `.Wait()`.

## Example

```csharp
[HttpGet("{id}")]
public async Task<ActionResult<OrderResDTO>> Get(int id)
{
    Order order = await service.Get(id);
    if (order == null)
        return NotFound();

    return Ok(mapper.Map<Order, OrderResDTO>(order));
}

[HttpPost]
public async Task<ActionResult<OrderResDTO>> Post([FromBody] OrderReqDTO orderReqDTO)
{
    Order order = mapper.Map<OrderReqDTO, Order>(orderReqDTO);
    await service.Post(order);
    OrderResDTO orderResDTO = mapper.Map<Order, OrderResDTO>(order);

    return CreatedAtAction(nameof(Get), new { id = orderResDTO.Id }, orderResDTO);
}
```
