# beauo

A reusable Blazor component library with integrated styling. 

![Nuget](https://img.shields.io/nuget/v/beauo)
![Nuget](https://img.shields.io/nuget/dt/beauo)
![License](https://img.shields.io/github/license/YourUsername/beauo)

## 📦 Installation

Install the Blazor components and styling:

```shell
dotnet add package beauo
```

For framework-independent collections, primitives, and services in backend projects, install Core instead:

```shell
dotnet add package beauo.Core
```

The `beauo` package depends on `beauo.Core`, so Blazor projects can continue installing only `beauo`.

## SVG icons

Use `SvgIcon` to render an SVG file served by your app or by a static-asset package. `Class` accepts a typed CSS class token:

```razor
<SvgIcon Source="icons/search.svg" Alt="Search" Size="20" Class="@SystemCssClass.Active" />
```

Set `Alt` to an empty string for a decorative icon.

## Design tokens

[`beauo/DesignTokens/tokens.json`](beauo/DesignTokens/tokens.json) is the source of truth for CSS classes, properties, variables, and palette data. The library build validates it and generates typed C# token catalogs and Sass maps under `obj`; edit the manifest rather than generated files.

Use the typed catalogs when composing classes and inline styles:

```csharp
var classes = new CssClassBuilder()
    .Add(SystemCssClass.Grid)
    .Add(GapClass.Small)
    .ToString();

var styles = new CssStyleBuilder()
    .AddStyle(CssProperty.Width, CssValue.FromExpression(SizeVar.Size24.AsValue))
    .ToString();
```

`CssClassBuilder` accepts CSS class tokens, while `CssStyleBuilder` takes a typed `CssProperty` and validated `CssValue`. `SmartEnum<T>` remains for coded domain values; CSS tokens use generated catalogs instead of runtime enumeration/reflection.
