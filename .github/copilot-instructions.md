# Copilot instructions for Beauo

## Project overview

Beauo is a .NET 11 library split into two NuGet packages:

- `beauo/`: framework-independent collections, primitives, random, serialization, and state.
- `beauo.style/`: Blazor components and styling (depends on `beauo`).
- `Web.Client/`: Blazor WebAssembly demo site (GitHub Pages).
- `tools/Beauo.DesignTokens.Generator/`: build-time design-token generator.
- `tests/`: MSTest projects, bUnit component tests, and shared test support.

Keep framework-independent code out of `beauo.style/`. Never add ASP.NET Core or Blazor dependencies to `beauo/` unless the task explicitly changes package boundaries.

## Build and test

- Solution build: `dotnet build beauo.slnx`
- All tests: `dotnet test beauo.slnx`
- Core tests: `dotnet test tests/beauo.Tests/beauo.Tests.csproj`
- Style/component tests: `dotnet test tests/beauo.style.Tests/beauo.style.Tests.csproj`
- Test-support tests: `dotnet test tests/TestSupport/beauo.TestSupport.Tests/beauo.TestSupport.Tests.csproj`
- Filtered test run: `dotnet test <project.csproj> --filter "FullyQualifiedName~<ClassOrMethod>"`
- Publish demo: `dotnet publish Web.Client/Web.Client.csproj -c Release`

Use the smallest project or `--filter` that covers the change. Escalate to `dotnet build beauo.slnx` and `dotnet test beauo.slnx` whenever a change crosses package boundaries or touches `tokens.json`. Add or update tests for behavior changes rather than relying on compilation alone.

## Coding conventions

- Follow `.editorconfig`, `Directory.Build.props`, and nearby naming patterns.
- Targets .NET 11 with nullable reference types and implicit usings enabled.
- File-scoped namespaces, four-space indentation, and preserve CRLF line endings on existing files (do not reformat untouched lines).
- Prefer focused APIs and existing helpers over reflection, casts, or duplicated logic.
- Preserve public package APIs and binary compatibility. Public moves between packages require type forwarding (and an assembly forwarding test).
- Never commit generated `obj/` artifacts or build outputs.

## Core package (`beauo/`)

- Keep runtime code strictly framework-independent.
- Match existing namespaces: `Beauo.Collections`, `Beauo.Primitives`, `Beauo.Random`, `Beauo.Serialization`, and `Beauo.State`.
- Use `SmartEnum<T>` for coded domain values that carry identity/metadata; do not replace existing `SmartEnum<T>` types with ad hoc enums or reflection-based discovery, and use plain enums for simple closed flags.
- Use argument validation and clear exceptions consistent with the existing public API.

## Blazor components (`beauo.style/`)

- Place components in `Components/` by feature category using `@namespace Beauo.Components` or the existing subnamespace.
- Pair each component with a colocated `.razor.scss` file when component styling is needed.
- Use Blazor parameters, `EventCallback<T>`, `EditorRequired`, and render fragments consistently with nearby components.
- Preserve semantic HTML, explicit ARIA state, and disabled/loading behavior.
- Use typed CSS catalogs: `CssClassBuilder`, `CssStyleBuilder`, `CssProperty`, and generated `CssValue` types.
- Do not add raw CSS class strings or inline style values when an equivalent typed token exists; if a reusable token is missing, add it to `tokens.json` instead of hard-coding it.

## Design tokens

- `beauo.style/DesignTokens/tokens.json` is the source of truth for CSS classes, properties, variables, colors, spacing, and utility prefixes.
- Edit `tokens.json`, then build to regenerate typed C# catalogs and Sass maps under `beauo.style/obj/DesignTokens/`.
- Keep manifest names, CSS identifiers, spacing sizes, gap classes, and color references consistent; `Beauo.DesignTokens.Generator` validates these at build time.
- Never hand-edit generated files under `beauo.style/obj/`.

## Tests

- Use MSTest; suffix test classes with `Tests` and name methods by behavior (e.g., `SameSeedProducesSameSequence`).
- Core tests use MSTest assertions; style tests use MSTest, Shouldly, and bUnit.
- Put reusable test helpers in `tests/TestSupport/beauo.TestSupport/` and cover them in `tests/TestSupport/beauo.TestSupport.Tests/`.
- In bUnit tests, assert rendered markup, parameters, callbacks, and disabled/loading/accessibility state—not internal implementation details.
- Verify public type moves with an assembly forwarding test.

## Package and CI behavior

- GitHub Actions packs `beauo`, `beauo.style`, and `beauo.TestSupport` with the computed release or preview version; `beauo.TestSupport` is not a production package.
- Do not alter package metadata or project references unless explicitly requested.

## Working with existing changes

- Inspect `git status` before editing. Never revert or overwrite unrelated user changes.
- Keep edits surgical to the files required by the request.