# REST API principles

Follow these principles whenever you design, write or change an API endpoint, or code that calls one.

- **Resources, not actions:** URLs are plural nouns, and the HTTP method says what happens: `DELETE /api/products/5`, not `/api/deleteProduct?id=5`. Login is an accepted exception.
- **Controller names:** routes come from the class name, so name new controllers in the plural (`ProductsController`).
- **Related resources:** nest one level at most, such as `/api/users/5/orders`.
- **Parameters:** identify an item in the path (`/api/products/5`). Filter, sort and page with the query string (`/api/products?minPrice=20`).
- **Stateless:** every request carries all it needs. Do not keep client state on the server between requests.
- **DTOs only:** accept and return DTOs as JSON, never entities. Never return passwords.

| Method | Use | Success | Item not found |
|---|---|---|---|
| GET | Read; never changes data | 200 | 404 |
| POST | Create | 201 with `CreatedAtAction` | - |
| PUT | Replace an existing item | 204 | 404 |
| DELETE | Remove | 204 | 404 |

- An empty list is 200 with `[]`, not 404.
- A POST that creates nothing, such as login, returns 200. Failed login returns 401.
- Invalid input returns 400. A conflict with existing data, such as an email already in use, returns 409.
- Never return 200 for an error, and never expose exception details to the client.

Renaming an existing route or changing its status codes can break the front end in `WebApi/wwwroot`. Point out existing endpoints that break these principles, but change them only when asked, together with the code that calls them.
