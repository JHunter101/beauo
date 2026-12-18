# beauo

Framework-independent collections, primitives, and services, with a separate Blazor components package.

![NuGet beauo](https://img.shields.io/nuget/v/beauo)
![NuGet beauo.style](https://img.shields.io/nuget/v/beauo.style)
![License](https://img.shields.io/github/license/YourUsername/beauo)

## 📦 Installation

For backend projects, install the framework-independent core package:

```shell
dotnet add package beauo
```

For Blazor components and styling, install `beauo.style`:

```shell
dotnet add package beauo.style
```

The `beauo.style` package depends on `beauo`, so Blazor projects can install the style package alone.

## SVG icons

Use `SvgIcon` to render an SVG file served by your app or by a static-asset package. `Class` accepts a typed CSS class token:

```razor
<SvgIcon Source="icons/search.svg" Alt="Search" Size="20" Class="@SystemCssClass.Active" />
```

Set `Alt` to an empty string for a decorative icon.

## Design tokens

[`beauo.style/DesignTokens/tokens.json`](beauo.style/DesignTokens/tokens.json) is the source of truth for CSS classes, properties, variables, and palette data. The library build validates it and generates typed C# token catalogs and Sass maps under `obj`; edit the manifest rather than generated files.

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
