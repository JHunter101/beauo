# Auto-generated Demo Code Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Make every component demo show code derived from the Razor markup that actually renders it, without hand-maintained duplicate code strings.

**Architecture:** Embed component-detail Razor pages as assembly resources and resolve each `ComponentExample`'s source by its existing literal ID. Extract and normalize its inner markup for `CodeBlock`. Keep the existing demo rendering and page structure; leave the legacy `Code` parameter optional for source compatibility, but do not use it to render snippets.

**Tech Stack:** .NET 11 Blazor WebAssembly, Razor, MSTest, bUnit.

**Spec:** `docs/superpowers/specs/2026-12-19-auto-demo-code-design.md`

## Global Constraints

- The client project remains Blazor WebAssembly.
- Keep existing Razor authoring and demo behavior.
- Generated markup comes from source inside the matching `ComponentExample`.
- The legacy `Code` parameter remains optional for source compatibility but does not control displayed snippets.
- Do not add a new runtime or test dependency.

## Review Focus

- Example IDs that are missing, dynamic, or duplicated must produce an explicit diagnostic rather than blank code; test missing and duplicate IDs.
- Attribute values containing `>` and nested child markup must not truncate extraction; test both in one sample.
- Tabs/newlines and common indentation must normalize without altering markup content; assert the exact extracted string.
- Embedded resources must be available to the WebAssembly client and bUnit; render real component-demo routes and assert generated code is present.
- Stateful examples with bindings must display the exact source markup rather than their old handwritten snippet; verify a bound example.

---

### Task 1: Resolve and extract example markup from Razor source

**Files:**
- Create: `Web.Client\Components\Documentation\ComponentExampleSource.cs`
- Create: `Web.Client\AssemblyInfo.cs`
- Modify: `Web.Client\Web.Client.csproj`
- Test: `tests\beauo.style.Tests\ComponentExampleSourceTests.cs`

**Interfaces:**
- Produces: `ComponentExampleSource.GetMarkup(string id) -> string`, which returns normalized inner markup for exactly one matching literal example ID and throws a descriptive `InvalidOperationException` if the match is absent or ambiguous.

- [ ] **Step 1: Add failing extraction tests**

Add tests for extracting an example body with nested tags, an attribute value containing `>`, and common indentation; add missing-ID and duplicate-ID assertions for the source parser.

- [ ] **Step 2: Run the focused tests and verify they fail**

Run: `dotnet test tests\beauo.style.Tests\beauo.style.Tests.csproj --filter FullyQualifiedName~ComponentExampleSource`
Expected: FAIL because the source extractor is not implemented.

- [ ] **Step 3: Implement source inclusion and extraction**

Include `Pages\ComponentDetails\**\*.razor` as embedded resources. Implement the lookup/parser in `ComponentExampleSource.cs`; match literal IDs, find the corresponding component boundary, and return whitespace-normalized inner markup. Fail explicitly on no or multiple matches.

- [ ] **Step 4: Run the focused tests**

Run: `dotnet test tests\beauo.style.Tests\beauo.style.Tests.csproj --filter FullyQualifiedName~ComponentExampleSource`
Expected: PASS.

### Task 2: Make generated markup the default for all demos

**Files:**
- Modify: `Web.Client\Components\Documentation\ComponentExample.razor`
- Test: `tests\beauo.style.Tests\ComponentExampleRenderingTests.cs`

**Interfaces:**
- Consumes: `ComponentExampleSource.GetMarkup(string id) -> string` from Task 1.
- Produces: `ComponentExample` renders extracted markup in its existing code disclosure; its legacy `Code` parameter is optional and does not override the generated snippet.

- [ ] **Step 1: Add failing component-rendering tests**

Render the Shape and Accordion documentation routes. Assert the displayed code includes their actual child markup and excludes the Accordion page's old manually supplied `@code` snippet.

- [ ] **Step 2: Run the focused tests and verify they fail**

Run: `dotnet test tests\beauo.style.Tests\beauo.style.Tests.csproj --filter FullyQualifiedName~GeneratedComponentExampleCode`
Expected: FAIL because `ComponentExample` still displays its `Code` parameter.

- [ ] **Step 3: Integrate generated code and migrate the demo pages**

Have `ComponentExample` retrieve and display code using its `Id`, regardless of a legacy `Code` value. Keep the existing `Code` parameter optional so current pages remain source-compatible; new demo pages need not supply it. Preserve each live demo fragment, interaction, title, and description.

- [ ] **Step 4: Run the focused component-rendering tests**

Run: `dotnet test tests\beauo.style.Tests\beauo.style.Tests.csproj --filter FullyQualifiedName~GeneratedComponentExampleCode`
Expected: PASS for both real routes, with generated snippets matching their live markup.

### Task 3: Verify component-demo coverage and client build

**Files:**
- Test: `tests\beauo.style.Tests\DocumentationSiteTests.cs`

**Interfaces:**
- Consumes: generated snippet behavior from Task 2.

- [ ] **Step 1: Add a catalog-wide snippet assertion**

Extend the existing component-route rendering test to assert every catalog page exposes at least one non-empty generated snippet.

- [ ] **Step 2: Run the documentation test project**

Run: `dotnet test tests\beauo.style.Tests\beauo.style.Tests.csproj`
Expected: PASS, including all component routes and their code disclosures.

- [ ] **Step 3: Build the WebAssembly client**

Run: `dotnet build Web.Client\Web.Client.csproj`
Expected: Build succeeds with embedded page resources and no compilation errors.
