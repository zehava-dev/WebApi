# Clean code

Follow these practices whenever you write or change code in this project.

- **Names:** use clear, full names that say what a thing is or does. C#: `PascalCase` for types and methods, `camelCase` for parameters and local variables. JavaScript: `camelCase`.
- **Methods:** one job per method. Keep them short, and return early instead of nesting conditions.
- **No duplication:** reuse existing code. Extract shared logic once it is really repeated, not in advance.
- **Simplicity:** write the simplest code that meets the request. Do not add unused options, layers or parameters.
- **No magic values:** give meaningful numbers and strings a named constant or a configuration key.
- **Comments:** explain why, not what. Do not leave commented-out code.
- **Nothing unused:** remove unused `using` lines, variables and empty stubs from code you write.
- **Errors:** handle them where something useful can be done. Never use an empty `catch`.
- **Secrets:** never write passwords or connection strings in code or logs.
- **Layers:** keep HTTP handling in controllers, business rules in services and database access in repositories.

Limits:

- Keep existing names that the project depends on, such as `Enitity`, and service and repository methods named after HTTP verbs.
- Do not edit generated files in `Enitity/Models`.
- Clean up only the code you are changing. Mention other problems instead of fixing them unasked.
