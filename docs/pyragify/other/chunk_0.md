<a id="source-2e656469746f72636f6e666967"></a>

### File: .editorconfig

Lines: 1-288

```text
# Remove the line below if you want to inherit .editorconfig settings from higher directories
root = true

# C# files
[*.cs]

[*.razor]
dotnet_diagnostic.RZ2012.severity = error

#### Core EditorConfig Options ####

# Indentation and spacing
indent_size = 4
indent_style = space
tab_width = 4

# New line preferences
end_of_line = crlf
insert_final_newline = false

#### .NET Code Actions ####

# Type members
dotnet_hide_advanced_members = false
dotnet_member_insertion_location = with_other_members_of_the_same_kind
dotnet_property_generation_behavior = prefer_throwing_properties

# Symbol search
dotnet_search_reference_assemblies = true

#### .NET Coding Conventions ####

# Organize usings
dotnet_separate_import_directive_groups = false
dotnet_sort_system_directives_first = true
file_header_template = unset

# this. and Me. preferences
dotnet_style_qualification_for_event = false
dotnet_style_qualification_for_field = false
dotnet_style_qualification_for_method = false
dotnet_style_qualification_for_property = false

# Language keywords vs BCL types preferences
dotnet_style_predefined_type_for_locals_parameters_members = true
dotnet_style_predefined_type_for_member_access = true

# Parentheses preferences
dotnet_style_parentheses_in_arithmetic_binary_operators = always_for_clarity
dotnet_style_parentheses_in_other_binary_operators = always_for_clarity
dotnet_style_parentheses_in_other_operators = never_if_unnecessary
dotnet_style_parentheses_in_relational_binary_operators = always_for_clarity

# Modifier preferences
dotnet_style_require_accessibility_modifiers = for_non_interface_members

# Expression-level preferences
dotnet_prefer_system_hash_code = true
dotnet_style_coalesce_expression = true
dotnet_style_collection_initializer = true
dotnet_style_explicit_tuple_names = true
dotnet_style_namespace_match_folder = true
dotnet_style_null_propagation = true
dotnet_style_object_initializer = true
dotnet_style_operator_placement_when_wrapping = beginning_of_line
dotnet_style_prefer_auto_properties = true
dotnet_style_prefer_collection_expression = when_types_loosely_match
dotnet_style_prefer_compound_assignment = true
dotnet_style_prefer_conditional_expression_over_assignment = true
dotnet_style_prefer_conditional_expression_over_return = true
dotnet_style_prefer_foreach_explicit_cast_in_source = when_strongly_typed
dotnet_style_prefer_inferred_anonymous_type_member_names = true
dotnet_style_prefer_inferred_tuple_names = true
dotnet_style_prefer_is_null_check_over_reference_equality_method = true
dotnet_style_prefer_non_hidden_explicit_cast_in_source = true
dotnet_style_prefer_simplified_boolean_expressions = true
dotnet_style_prefer_simplified_interpolation = true

# Field preferences
dotnet_style_readonly_field = true

# Parameter preferences
dotnet_code_quality_unused_parameters = all

# Suppression preferences
dotnet_remove_unnecessary_suppression_exclusions = none

# New line preferences
dotnet_style_allow_multiple_blank_lines_experimental = true
dotnet_style_allow_statement_immediately_after_block_experimental = true

#### C# Coding Conventions ####

# var preferences
csharp_style_var_elsewhere = true
csharp_style_var_for_built_in_types = false
csharp_style_var_when_type_is_apparent = true

# Expression-bodied members
csharp_style_expression_bodied_accessors = when_on_single_line
csharp_style_expression_bodied_constructors = when_on_single_line
csharp_style_expression_bodied_indexers = when_on_single_line
csharp_style_expression_bodied_lambdas = when_on_single_line
csharp_style_expression_bodied_local_functions = when_on_single_line
csharp_style_expression_bodied_methods = when_on_single_line
csharp_style_expression_bodied_operators = when_on_single_line
csharp_style_expression_bodied_properties = when_on_single_line

# Pattern matching preferences
csharp_style_pattern_matching_over_as_with_null_check = true
csharp_style_pattern_matching_over_is_with_cast_check = true
csharp_style_prefer_extended_property_pattern = true
csharp_style_prefer_not_pattern = true
csharp_style_prefer_pattern_matching = true
csharp_style_prefer_switch_expression = true

# Null-checking preferences
csharp_style_conditional_delegate_call = true

# Modifier preferences
csharp_prefer_static_anonymous_function = true
csharp_prefer_static_local_function = true
csharp_preferred_modifier_order = public,private,protected,internal,file,static,extern,new,virtual,abstract,sealed,override,readonly,unsafe,required,volatile,async
csharp_style_prefer_readonly_struct = true
csharp_style_prefer_readonly_struct_member = true

# Code-block preferences
csharp_prefer_braces = true
csharp_prefer_simple_using_statement = true
csharp_prefer_system_threading_lock = true
csharp_style_namespace_declarations = file_scoped
csharp_style_prefer_method_group_conversion = true
csharp_style_prefer_primary_constructors = true
csharp_style_prefer_simple_property_accessors = true
csharp_style_prefer_top_level_statements = true

# Expression-level preferences
csharp_prefer_simple_default_expression = true
csharp_style_deconstructed_variable_declaration = true
csharp_style_implicit_object_creation_when_type_is_apparent = true
csharp_style_inlined_variable_declaration = true
csharp_style_prefer_implicitly_typed_lambda_expression = true
csharp_style_prefer_index_operator = true
csharp_style_prefer_local_over_anonymous_function = true
csharp_style_prefer_null_check_over_type_check = true
csharp_style_prefer_range_operator = true
csharp_style_prefer_tuple_swap = true
csharp_style_prefer_unbound_generic_type_in_nameof = true
csharp_style_prefer_utf8_string_literals = true
csharp_style_throw_expression = true
csharp_style_unused_value_assignment_preference = discard_variable:silent
csharp_style_unused_value_expression_statement_preference = discard_variable

# 'using' directive preferences
csharp_using_directive_placement = outside_namespace

# New line preferences
csharp_style_allow_blank_line_after_colon_in_constructor_initializer_experimental = true
csharp_style_allow_blank_line_after_token_in_arrow_expression_clause_experimental = true
csharp_style_allow_blank_line_after_token_in_conditional_expression_experimental = true
csharp_style_allow_blank_lines_between_consecutive_braces_experimental = true
csharp_style_allow_embedded_statements_on_same_line_experimental = true

#### C# Formatting Rules ####

# New line preferences
csharp_new_line_before_catch = true
csharp_new_line_before_else = true
csharp_new_line_before_finally = true
csharp_new_line_before_members_in_anonymous_types = true
csharp_new_line_before_members_in_object_initializers = true
csharp_new_line_before_open_brace = all
csharp_new_line_between_query_expression_clauses = true

# Indentation preferences
csharp_indent_block_contents = true
csharp_indent_braces = false
csharp_indent_case_contents = true
csharp_indent_case_contents_when_block = false
csharp_indent_labels = one_less_than_current
csharp_indent_switch_labels = true

# Space preferences
csharp_space_after_cast = false
csharp_space_after_colon_in_inheritance_clause = true
csharp_space_after_comma = true
csharp_space_after_dot = false
csharp_space_after_keywords_in_control_flow_statements = true
csharp_space_after_semicolon_in_for_statement = true
csharp_space_around_binary_operators = before_and_after
csharp_space_around_declaration_statements = false
csharp_space_before_colon_in_inheritance_clause = true
csharp_space_before_comma = false
csharp_space_before_dot = false
csharp_space_before_open_square_brackets = false
csharp_space_before_semicolon_in_for_statement = false
csharp_space_between_empty_square_brackets = false
csharp_space_between_method_call_empty_parameter_list_parentheses = false
csharp_space_between_method_call_name_and_opening_parenthesis = false
csharp_space_between_method_call_parameter_list_parentheses = false
csharp_space_between_method_declaration_empty_parameter_list_parentheses = false
csharp_space_between_method_declaration_name_and_open_parenthesis = false
csharp_space_between_method_declaration_parameter_list_parentheses = false
csharp_space_between_parentheses = false
csharp_space_between_square_brackets = false

# Wrapping preferences
csharp_preserve_single_line_blocks = true
csharp_preserve_single_line_statements = true

#### Naming styles ####

# Naming rules

dotnet_naming_rule.interface_should_be_begins_with_i.severity = error
dotnet_naming_rule.interface_should_be_begins_with_i.symbols = interface
dotnet_naming_rule.interface_should_be_begins_with_i.style = begins_with_i

dotnet_naming_rule.types_should_be_pascal_case.severity = error
dotnet_naming_rule.types_should_be_pascal_case.symbols = types
dotnet_naming_rule.types_should_be_pascal_case.style = pascal_case

dotnet_naming_rule.non_field_members_should_be_pascal_case.severity = error
dotnet_naming_rule.non_field_members_should_be_pascal_case.symbols = non_field_members
dotnet_naming_rule.non_field_members_should_be_pascal_case.style = pascal_case

dotnet_naming_rule.class_should_be_pascal_case.severity = error
dotnet_naming_rule.class_should_be_pascal_case.symbols = class
dotnet_naming_rule.class_should_be_pascal_case.style = pascal_case

dotnet_naming_rule.enum_should_be_pascal_case.severity = error
dotnet_naming_rule.enum_should_be_pascal_case.symbols = enum
dotnet_naming_rule.enum_should_be_pascal_case.style = pascal_case

dotnet_naming_rule.method_should_be_pascal_case.severity = error
dotnet_naming_rule.method_should_be_pascal_case.symbols = method
dotnet_naming_rule.method_should_be_pascal_case.style = pascal_case

dotnet_naming_rule.constants_should_be_con_stants.severity = error
dotnet_naming_rule.constants_should_be_con_stants.symbols = constants
dotnet_naming_rule.constants_should_be_con_stants.style = con_stants

# Symbol specifications

dotnet_naming_symbols.class.applicable_kinds = class
dotnet_naming_symbols.class.applicable_accessibilities = public, internal, private, protected, protected_internal, private_protected
dotnet_naming_symbols.class.required_modifiers = 

dotnet_naming_symbols.interface.applicable_kinds = interface
dotnet_naming_symbols.interface.applicable_accessibilities = public, internal, private, protected, protected_internal, private_protected
dotnet_naming_symbols.interface.required_modifiers = 

dotnet_naming_symbols.enum.applicable_kinds = enum
dotnet_naming_symbols.enum.applicable_accessibilities = public, internal, private, protected, protected_internal, private_protected
dotnet_naming_symbols.enum.required_modifiers = 

dotnet_naming_symbols.method.applicable_kinds = method
dotnet_naming_symbols.method.applicable_accessibilities = public
dotnet_naming_symbols.method.required_modifiers = 

dotnet_naming_symbols.types.applicable_kinds = class, struct, interface, enum
dotnet_naming_symbols.types.applicable_accessibilities = public, internal, private, protected, protected_internal, private_protected
dotnet_naming_symbols.types.required_modifiers = 

dotnet_naming_symbols.non_field_members.applicable_kinds = property, event, method
dotnet_naming_symbols.non_field_members.applicable_accessibilities = public, internal, private, protected, protected_internal, private_protected
dotnet_naming_symbols.non_field_members.required_modifiers = 

dotnet_naming_symbols.constants.applicable_kinds = *
dotnet_naming_symbols.constants.applicable_accessibilities = *
dotnet_naming_symbols.constants.required_modifiers = const

# Naming styles

dotnet_naming_style.pascal_case.required_prefix = 
dotnet_naming_style.pascal_case.required_suffix = 
dotnet_naming_style.pascal_case.word_separator = 
dotnet_naming_style.pascal_case.capitalization = pascal_case

dotnet_naming_style.begins_with_i.required_prefix = I
dotnet_naming_style.begins_with_i.required_suffix = 
dotnet_naming_style.begins_with_i.word_separator = 
dotnet_naming_style.begins_with_i.capitalization = pascal_case

dotnet_naming_style.con_stants.required_prefix = 
dotnet_naming_style.con_stants.required_suffix = 
dotnet_naming_style.con_stants.word_separator = _
dotnet_naming_style.con_stants.capitalization = all_upper

```

<a id="source-2e67697461747472696275746573"></a>

### File: .gitattributes

Lines: 1-63

```text
###############################################################################
# Set default behavior to automatically normalize line endings.
###############################################################################
* text=auto

###############################################################################
# Set default behavior for command prompt diff.
#
# This is need for earlier builds of msysgit that does not have it on by
# default for csharp files.
# Note: This is only used by command line
###############################################################################
#*.cs     diff=csharp

###############################################################################
# Set the merge driver for project and solution files
#
# Merging from the command prompt will add diff markers to the files if there
# are conflicts (Merging from VS is not affected by the settings below, in VS
# the diff markers are never inserted). Diff markers may cause the following 
# file extensions to fail to load in VS. An alternative would be to treat
# these files as binary and thus will always conflict and require user
# intervention with every merge. To do so, just uncomment the entries below
###############################################################################
#*.sln       merge=binary
#*.csproj    merge=binary
#*.vbproj    merge=binary
#*.vcxproj   merge=binary
#*.vcproj    merge=binary
#*.dbproj    merge=binary
#*.fsproj    merge=binary
#*.lsproj    merge=binary
#*.wixproj   merge=binary
#*.modelproj merge=binary
#*.sqlproj   merge=binary
#*.wwaproj   merge=binary

###############################################################################
# behavior for image files
#
# image files are treated as binary by default.
###############################################################################
#*.jpg   binary
#*.png   binary
#*.gif   binary

###############################################################################
# diff behavior for common document formats
# 
# Convert binary document formats to text before diffing them. This feature
# is only available from the command line. Turn it on by uncommenting the 
# entries below.
###############################################################################
#*.doc   diff=astextplain
#*.DOC   diff=astextplain
#*.docx  diff=astextplain
#*.DOCX  diff=astextplain
#*.dot   diff=astextplain
#*.DOT   diff=astextplain
#*.pdf   diff=astextplain
#*.PDF   diff=astextplain
#*.rtf   diff=astextplain
#*.RTF   diff=astextplain

```

<a id="source-2e67697469676e6f7265"></a>

### File: .gitignore

Lines: 1-37

```text
## .NET / Visual Studio
bin/
obj/
*.user
*.suo
*.cache
*.dll
*.exe
*.pdb
.vs/
*.DotSettings.user
*.css
*.css.min
*.razor.css

## NuGet Packages (Local build outputs)
nupkg/
*.nupkg
*.snupkg

## IDE / Editor
.idea/
.vscode/
*.swp
*.swo

## OS Files
.DS_Store
Thumbs.db
desktop.ini

# Sass
.sass-cache/
*.css
*.css.map
*.sass.map
*.scss.map
```

<a id="source-4c4943454e53452e747874"></a>

### File: LICENSE.txt

Lines: 1-21

```text
MIT License

Copyright (c) [year] [fullname]

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.

```

<a id="source-5765622e436c69656e742f4170702e72617a6f72"></a>

### File: Web.Client/App.razor

Lines: 1-6

```text
﻿<Router AppAssembly="@typeof(App).Assembly" NotFoundPage="typeof(Pages.NotFound)">
    <Found Context="routeData">
        <RouteView RouteData="@routeData" DefaultLayout="@typeof(MainLayout)"/>
        <FocusOnNavigate RouteData="@routeData" Selector="h1" />
    </Found>
</Router>

```

<a id="source-5765622e436c69656e742f4c61796f75742f4d61696e4c61796f75742e72617a6f72"></a>

### File: Web.Client/Layout/MainLayout.razor

Lines: 1-3

```text
﻿@inherits LayoutComponentBase

@Body

```

<a id="source-5765622e436c69656e742f50616765732f486f6d652e72617a6f72"></a>

### File: Web.Client/Pages/Home.razor

Lines: 1-4

```text
﻿@page "/"

<PageTitle>beauo</PageTitle>
<ReleaseNotes />
```

<a id="source-5765622e436c69656e742f50616765732f4e6f74466f756e642e72617a6f72"></a>

### File: Web.Client/Pages/NotFound.razor

Lines: 1-4

```text
﻿@page "/not-found"
@using Beauo.Components.Core

<BeauoPageNotFound />
```

<a id="source-5765622e436c69656e742f50616765732f52656c656173654e6f7465732e72617a6f72"></a>

### File: Web.Client/Pages/ReleaseNotes.razor

Lines: 1-91

```text
﻿@page "/releases"
@using Beauo.Components.Core
@using Beauo.Components.Documentation

<BeauoPage>
	<ReleaseNotesTimeline>
		<Release Major="0" Minor="1" Patch="0" Date="@(new DateOnly(2026, 07, 19))" Tags="@([ReleaseTag.Initial])">
			<Overview>
				Initial beta release of beauo with the first collection of reusable Blazor UI components,
				layout primitives, styling utilities, and documentation components.
			</Overview>

			<New>
				<InlineList>
					<InlineListItem>
						Added page components:
						<InlineList>
							<InlineListItem>BeauoPage</InlineListItem>
							<InlineListItem>NotFound</InlineListItem>
						</InlineList>
					</InlineListItem>

					<InlineListItem>
						Added structure components:
						<InlineList>
							<InlineListItem>Row</InlineListItem>
							<InlineListItem>Column</InlineListItem>
							<InlineListItem>StackResponsive</InlineListItem>
							<InlineListItem>Grid</InlineListItem>
							<InlineListItem>Container</InlineListItem>
							<InlineListItem>Timeline</InlineListItem>
							<InlineListItem>TimelineItem</InlineListItem>
							<InlineListItem>Horizontal rule</InlineListItem>
						</InlineList>
					</InlineListItem>

					<InlineListItem>
						Added inline components:
						<InlineList>
							<InlineListItem>Text</InlineListItem>
							<InlineListItem>Heading</InlineListItem>
							<InlineListItem>Paragraph</InlineListItem>
							<InlineListItem>DateText</InlineListItem>
							<InlineListItem>Inline lists</InlineListItem>
						</InlineList>
					</InlineListItem>

					<InlineListItem>
						Added action components:
						<InlineList>
							<InlineListItem>Button</InlineListItem>
							<InlineListItem>Link</InlineListItem>
						</InlineList>
					</InlineListItem>

					<InlineListItem>
						Added settings components:
						<InlineList>
							<InlineListItem>Input</InlineListItem>
							<InlineListItem>Select</InlineListItem>
							<InlineListItem>Checkbox</InlineListItem>
							<InlineListItem>RadioGroup</InlineListItem>
							<InlineListItem>Field</InlineListItem>
							<InlineListItem>Fieldset</InlineListItem>
						</InlineList>
					</InlineListItem>

					<InlineListItem>
						Added documentation components:
						<InlineList>
							<InlineListItem>Release (Item)</InlineListItem>
							<InlineListItem>ReleaseNotesTimeline</InlineListItem>
						</InlineList>
					</InlineListItem>

					<InlineListItem>
						Added animation wrappers:
						<InlineList>
							<InlineListItem>FlipWrapper</InlineListItem>
							<InlineListItem>ShakeWrapper</InlineListItem>
						</InlineList>
					</InlineListItem>

					<InlineListItem>
						Introduced reusable shape components and styling primitives.
					</InlineListItem>
				</InlineList>
			</New>
		</Release>
	</ReleaseNotesTimeline>
</BeauoPage>
```

<a id="source-5765622e436c69656e742f50726f6772616d2e6373"></a>

### File: Web.Client/Program.cs

Lines: 1-10

```text
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Web.Client;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

await builder.Build().RunAsync();
```

<a id="source-5765622e436c69656e742f50726f706572746965732f6c61756e636853657474696e67732e6a736f6e"></a>

### File: Web.Client/Properties/launchSettings.json

Lines: 1-25

```text
{
  "$schema": "https://json.schemastore.org/launchsettings.json",
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "inspectUri": "{wsProtocol}://{url.hostname}:{url.port}/_framework/debug/ws-proxy?browser={browserInspectUri}",
      "applicationUrl": "http://localhost:5035",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "inspectUri": "{wsProtocol}://{url.hostname}:{url.port}/_framework/debug/ws-proxy?browser={browserInspectUri}",
      "applicationUrl": "https://localhost:7045;http://localhost:5035",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}

```

<a id="source-5765622e436c69656e742f5374796c65732f6170702e73637373"></a>

### File: Web.Client/Styles/app.scss

Lines: 1-89

```text
.valid.modified:not([type=checkbox]) {
    outline: 1px solid #26b050;
}

.invalid {
    outline: 1px solid red;
}

.validation-message {
    color: red;
}

#blazor-error-ui {
    color-scheme: light only;
    background: lightyellow;
    bottom: 0;
    box-shadow: 0 -1px 2px rgba(0, 0, 0, 0.2);
    box-sizing: border-box;
    display: none;
    left: 0;
    padding: 0.6rem 1.25rem 0.7rem 1.25rem;
    position: fixed;
    width: 100%;
    z-index: 1000;
}

    #blazor-error-ui .dismiss {
        cursor: pointer;
        position: absolute;
        right: 0.75rem;
        top: 0.5rem;
    }

.blazor-error-boundary {
    background: url(data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iNTYiIGhlaWdodD0iNDkiIHhtbG5zPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyIgeG1sbnM6eGxpbms9Imh0dHA6Ly93d3cudzMub3JnLzE5OTkveGxpbmsiIG92ZXJmbG93PSJoaWRkZW4iPjxkZWZzPjxjbGlwUGF0aCBpZD0iY2xpcDAiPjxyZWN0IHg9IjIzNSIgeT0iNTEiIHdpZHRoPSI1NiIgaGVpZ2h0PSI0OSIvPjwvY2xpcFBhdGg+PC9kZWZzPjxnIGNsaXAtcGF0aD0idXJsKCNjbGlwMCkiIHRyYW5zZm9ybT0idHJhbnNsYXRlKC0yMzUgLTUxKSI+PHBhdGggZD0iTTI2My41MDYgNTFDMjY0LjcxNyA1MSAyNjUuODEzIDUxLjQ4MzcgMjY2LjYwNiA1Mi4yNjU4TDI2Ny4wNTIgNTIuNzk4NyAyNjcuNTM5IDUzLjYyODMgMjkwLjE4NSA5Mi4xODMxIDI5MC41NDUgOTIuNzk1IDI5MC42NTYgOTIuOTk2QzI5MC44NzcgOTMuNTEzIDI5MSA5NC4wODE1IDI5MSA5NC42NzgyIDI5MSA5Ny4wNjUxIDI4OS4wMzggOTkgMjg2LjYxNyA5OUwyNDAuMzgzIDk5QzIzNy45NjMgOTkgMjM2IDk3LjA2NTEgMjM2IDk0LjY3ODIgMjM2IDk0LjM3OTkgMjM2LjAzMSA5NC4wODg2IDIzNi4wODkgOTMuODA3MkwyMzYuMzM4IDkzLjAxNjIgMjM2Ljg1OCA5Mi4xMzE0IDI1OS40NzMgNTMuNjI5NCAyNTkuOTYxIDUyLjc5ODUgMjYwLjQwNyA1Mi4yNjU4QzI2MS4yIDUxLjQ4MzcgMjYyLjI5NiA1MSAyNjMuNTA2IDUxWk0yNjMuNTg2IDY2LjAxODNDMjYwLjczNyA2Ni4wMTgzIDI1OS4zMTMgNjcuMTI0NSAyNTkuMzEzIDY5LjMzNyAyNTkuMzEzIDY5LjYxMDIgMjU5LjMzMiA2OS44NjA4IDI1OS4zNzEgNzAuMDg4N0wyNjEuNzk1IDg0LjAxNjEgMjY1LjM4IDg0LjAxNjEgMjY3LjgyMSA2OS43NDc1QzI2Ny44NiA2OS43MzA5IDI2Ny44NzkgNjkuNTg3NyAyNjcuODc5IDY5LjMxNzkgMjY3Ljg3OSA2Ny4xMTgyIDI2Ni40NDggNjYuMDE4MyAyNjMuNTg2IDY2LjAxODNaTTI2My41NzYgODYuMDU0N0MyNjEuMDQ5IDg2LjA1NDcgMjU5Ljc4NiA4Ny4zMDA1IDI1OS43ODYgODkuNzkyMSAyNTkuNzg2IDkyLjI4MzcgMjYxLjA0OSA5My41Mjk1IDI2My41NzYgOTMuNTI5NSAyNjYuMTE2IDkzLjUyOTUgMjY3LjM4NyA5Mi4yODM3IDI2Ny4zODcgODkuNzkyMSAyNjcuMzg3IDg3LjMwMDUgMjY2LjExNiA4Ni4wNTQ3IDI2My41NzYgODYuMDU0N1oiIGZpbGw9IiNGRkU1MDAiIGZpbGwtcnVsZT0iZXZlbm9kZCIvPjwvZz48L3N2Zz4=) no-repeat 1rem/1.8rem, #b32121;
    padding: 1rem 1rem 1rem 3.7rem;
    color: white;
}

.blazor-error-boundary::after {
    content: "An error has occurred."
}

.loading-progress {
    position: absolute;
    display: block;
    width: 8rem;
    height: 8rem;
    inset: 20vh 0 auto 0;
    margin: 0 auto 0 auto;
}

.loading-progress circle {
    fill: none;
    stroke: #e0e0e0;
    stroke-width: 0.6rem;
    transform-origin: 50% 50%;
    transform: rotate(-90deg);
}

.loading-progress circle:last-child {
    stroke: #1b6ec2;
    stroke-dasharray: calc(3.141 * var(--blazor-load-percentage, 0%) * 0.8), 500%;
    transition: stroke-dasharray 0.05s ease-in-out;
}

.loading-progress-text {
    position: absolute;
    text-align: center;
    font-weight: bold;
    inset: calc(20vh + 3.25rem) 0 auto 0.2rem;
}

.loading-progress-text:after {
    content: var(--blazor-load-percentage-text, "Loading");
}

code {
    color: #c02d76;
}

.form-floating > .form-control-plaintext::placeholder, .form-floating > .form-control::placeholder {
    color: var(--bs-secondary-color);
    text-align: end;
}

.form-floating > .form-control-plaintext:focus::placeholder, .form-floating > .form-control:focus::placeholder {
    text-align: start;
}
```

<a id="source-5765622e436c69656e742f5765622e436c69656e742e637370726f6a"></a>

### File: Web.Client/Web.Client.csproj

Lines: 1-25

```text
﻿<Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <OverrideHtmlAssetPlaceholders>true</OverrideHtmlAssetPlaceholders>
    <ServiceWorkerAssetsManifest>service-worker-assets.js</ServiceWorkerAssetsManifest>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" Version="10.0.10" />
    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly.DevServer" Version="10.0.10" PrivateAssets="all" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="AspNetCore.SassCompiler" Version="1.101.0" PrivateAssets="all" />
    <ProjectReference Include="..\beauo\beauo.csproj" />
  </ItemGroup>

  <ItemGroup>
    <ServiceWorker Include="wwwroot\service-worker.js" PublishedContent="wwwroot\service-worker.published.js" />
  </ItemGroup>

</Project>

```

<a id="source-5765622e436c69656e742f5f496d706f7274732e72617a6f72"></a>

### File: Web.Client/_Imports.razor

Lines: 1-11

```text
﻿@using System.Net.Http
@using System.Net.Http.Json
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Routing
@using Microsoft.AspNetCore.Components.Web
@using Microsoft.AspNetCore.Components.Web.Virtualization
@using Microsoft.AspNetCore.Components.WebAssembly.Http
@using Microsoft.JSInterop
@using Web.Client
@using Web.Client.Layout
@using Beauo.Components

```

<a id="source-626561756f2e54657374732f436f6d706f6e656e74496e746572616374696f6e54657374732e6373"></a>

### File: beauo.Tests/ComponentInteractionTests.cs

Lines: 1-48

```text
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Bunit;
using Shouldly;
using Microsoft.AspNetCore.Components.Web;

namespace beauo.Tests;

[TestClass]
public class ComponentInteractionTests
{
    private Bunit.TestContext ctx = null!;

    [TestInitialize]
    public void Setup() => ctx = new Bunit.TestContext();

    [TestCleanup]
    public void Cleanup() => ctx.Dispose();

    [TestMethod]
    public void Button_OnClick_InvokesCallback()
    {
        var clicked = false;

        var cut = ctx.RenderComponent<Beauo.Components.Button>(parameters => parameters
            .Add(p => p.Text, "Click Me")
            .Add(p => p.OnClick, Microsoft.AspNetCore.Components.EventCallback.Factory.Create<MouseEventArgs>(this, (MouseEventArgs _) => clicked = true))
        );

        cut.Find("button").Click();
        clicked.ShouldBeTrue();
    }

    [TestMethod]
    public void Checkbox_Toggle_InvokesCallback()
    {
        var state = false;

        var cut = ctx.RenderComponent<Beauo.Components.Settings.Checkbox>(parameters => parameters
            .Add(p => p.Value, state)
            .Add(p => p.ValueChanged, Microsoft.AspNetCore.Components.EventCallback.Factory.Create<bool>(this, (bool v) => state = v))
            .AddChildContent("Enable")
        );

        var input = cut.Find("input[type=checkbox]");
        input.Change(true);
        state.ShouldBeTrue();
    }
}

```

<a id="source-626561756f2e54657374732f53746f726965734578697374656e636554657374732e6373"></a>

### File: beauo.Tests/StoriesExistenceTests.cs

Lines: 1-34

```text
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace beauo.Tests;

[TestClass]
public class StoriesExistenceTests
{
    [TestMethod]
    public void AllPublicComponentsHaveStories()
    {
        string solutionRoot = Path.GetFullPath(Path.Combine("..", ""));
        string projectRoot = Path.Combine(solutionRoot, "beauo");
        IEnumerable<string> components = Directory.GetFiles(Path.Combine(projectRoot, "Components"), "*.razor", SearchOption.AllDirectories)
            .Select(p => Path.GetRelativePath(projectRoot, p).Replace("\', " / '))
            .Where(p => !p.Contains("/Internal/") && !p.Contains("\\Internal\\"))
            .ToList();

        string storiesRoot = Path.Combine(solutionRoot, "beauo.stories", "Stories");
        var stories = Directory.GetFiles(storiesRoot, "*.stories.razor", SearchOption.AllDirectories)
            .Select(p => Path.GetFileNameWithoutExtension(p).Replace(".stories", ""))
            .ToHashSet();

        var missing = components.Where(c =>
        {
            string file = Path.GetFileNameWithoutExtension(c);
            return !stories.Contains(file);
        }).ToList();

        missing.Count.ShouldBe(0, "Missing stories for components: " + string.Join(", ", missing));
    }
}
```

<a id="source-626561756f2e54657374732f626561756f2e54657374732e637370726f6a"></a>

### File: beauo.Tests/beauo.Tests.csproj

Lines: 1-17

```text
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <IsPackable>false</IsPackable>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="18.4.0" />
    <PackageReference Include="MSTest.TestAdapter" Version="3.1.0" />
    <PackageReference Include="MSTest.TestFramework" Version="3.1.0" />
    <PackageReference Include="Shouldly" Version="4.0.0" />
    <PackageReference Include="bunit" Version="2.9.0" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\beauo\beauo.csproj" />
  </ItemGroup>
</Project>

```

<a id="source-626561756f2e736c6e78"></a>

### File: beauo.slnx

Lines: 1-15

```text
<Solution>
  <Folder Name="/Solution Items/">
    <File Path=".editorconfig" />
    <File Path=".gitattributes" />
    <File Path=".github/workflows/build-and-publish.yml" />
    <File Path=".github/workflows/pyragify.yml" />
    <File Path=".gitignore" />
    <File Path="LICENSE.txt" />
    <File Path="README.md" />
  </Folder>
  <Project Path="beauo.stories/beauo.stories.csproj" />
  <Project Path="beauo.Tests/beauo.Tests.csproj" />
  <Project Path="beauo/beauo.csproj" />
  <Project Path="Web.Client/Web.Client.csproj" />
</Solution>

```

<a id="source-626561756f2e73746f726965732f4170702e72617a6f72"></a>

### File: beauo.stories/App.razor

Lines: 1-2

```text
﻿<BlazingStoryApp Assemblies="[typeof(App).Assembly]" DefaultLayout="typeof(DefaultLayout)">
</BlazingStoryApp>

```

<a id="source-626561756f2e73746f726965732f506172616d65746572436f6e74726f6c6c6572732f44617465506172616d65746572436f6e74726f6c6c65722e72617a6f72"></a>

### File: beauo.stories/ParameterControllers/DateParameterController.razor

Lines: 1-44

```text
@using BlazingStory.Addons.BuiltIns.Panel.Controls.ParameterControllers.Controllers
@inherits ParameterControllerBase

<input type="date" value="@GetValueString()" @onchange="OnChange" />

@code {
    private string GetValueString()
    {
        var val = this.Context.Value;
        if (val == null) return string.Empty;
        if (val is DateOnly d) return d.ToString("yyyy-MM-dd");
        if (val is DateTime dt) return dt.ToString("yyyy-MM-dd");
        try
        {
            var asDt = Convert.ToDateTime(val);
            return asDt.ToString("yyyy-MM-dd");
        }
        catch
        {
            return string.Empty;
        }
    }

    private async Task OnChange(ChangeEventArgs e)
    {
        var s = e?.Value?.ToString();
        if (string.IsNullOrEmpty(s))
        {
            await this.OnInputAsync(null);
            return;
        }

        if (!DateTime.TryParse(s, out var dt))
        {
            await this.OnInputAsync(null);
            return;
        }

        // We don't always have the parameter type available via Context.Parameter in all versions,
        // so default to DateTime which is the most common scenario in stories. If the consumer
        // expects DateOnly they can use a DateOnly-specific story or the component's own Arg value.
        await this.OnInputAsync(dt);
    }
}

```

<a id="source-626561756f2e73746f726965732f506172616d65746572436f6e74726f6c6c6572732f456e756d65726174696f6e506172616d65746572436f6e74726f6c6c65722e72617a6f72"></a>

### File: beauo.stories/ParameterControllers/EnumerationParameterController.razor

Lines: 1-24

```text
@using BlazingStory.Addons.BuiltIns.Panel.Controls.ParameterControllers.Controllers
@using Beauo.Types.Style.Base
@inherits ParameterControllerBase
@typeparam T where T : Enumeration

<select @onchange="OnChange" class="bs-enum-controller">
	<option value="">(none)</option>
	@foreach (var opt in _options)
	{
		<option value="@opt.DisplayText" selected="@(opt.DisplayText == _currentText)">@opt.DisplayText</option>
	}
</select>

@code {
	private readonly T[] _options = Enumeration.GetAll<T>().ToArray();
	private string _currentText => (Context.Value as Enumeration)?.DisplayText ?? "";

	private async Task OnChange(ChangeEventArgs e)
	{
		var text = e.Value?.ToString();
		var found = string.IsNullOrEmpty(text) ? null : _options.FirstOrDefault(x => x.DisplayText == text);
		await OnInputAsync(found);
	}
}
```

<a id="source-626561756f2e73746f726965732f50726f6772616d2e6373"></a>

### File: beauo.stories/Program.cs

Lines: 1-11

```text
﻿using beauo.stories;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

await builder.Build().RunAsync();

```

<a id="source-626561756f2e73746f726965732f50726f706572746965732f6c61756e636853657474696e67732e6a736f6e"></a>

### File: beauo.stories/Properties/launchSettings.json

Lines: 1-24

```text
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "inspectUri": "{wsProtocol}://{url.hostname}:{url.port}/_framework/debug/ws-proxy?browser={browserInspectUri}",
      "applicationUrl": "http://localhost:5147",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "inspectUri": "{wsProtocol}://{url.hostname}:{url.port}/_framework/debug/ws-proxy?browser={browserInspectUri}",
      "applicationUrl": "https://localhost:7220;http://localhost:5147",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

<a id="source-626561756f2e73746f726965732f5368617265642f44656661756c744c61796f75742e72617a6f72"></a>

### File: beauo.stories/Shared/DefaultLayout.razor

Lines: 1-3

```text
@inherits LayoutComponentBase
@* See also: https://blazingstory.github.io/docs/configure-layouts/ *@
@Body

```

<a id="source-626561756f2e73746f726965732f53746f726965732f416e696d6174696f6e732e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Animations.stories.razor

Lines: 1-47

```text
@attribute [Stories("Examples/Animations")]

<Stories TComponent="FlipWrapper" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.ChildContent" />

    <Story Name="Flip">
        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_content" />
        </Arguments>
        <Template>
            <div>
                <FlipWrapper @attributes="context.Args">
                    <Button Text="Toggle" OnClick="OnAnimClick" />
                </FlipWrapper>
                <Text>@($"Clicks: {_animClicks}")</Text>
            </div>
        </Template>
    </Story>

    <Story Name="Shake">
        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_content" />
        </Arguments>
        <Template>
            <div>
                <ShakeWrapper @attributes="context.Args">
                    <Button Text="Toggle" OnClick="OnAnimClick" />
                </ShakeWrapper>
                <Text>@($"Clicks: {_animClicks}")</Text>
            </div>
        </Template>
    </Story>

</Stories>

@code {
    private RenderFragment _content = @<text>
        <div style="padding:8px;border:1px dashed var(--bs-docs-text,#888);display:inline-block">Animated content</div>
    </text>;

    private int _animClicks = 0;
    private void OnAnimClick(Microsoft.AspNetCore.Components.Web.MouseEventArgs _)
    {
        _animClicks++;
    }
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f426561756f506167654e6f74466f756e642e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/BeauoPageNotFound.stories.razor

Lines: 0-0

```text

```

<a id="source-626561756f2e73746f726965732f53746f726965732f427574746f6e2e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Button.stories.razor

Lines: 1-91

```text
@attribute [Stories("Examples/Button")]

@using Beauo.Types.Style.Classes

<Stories TComponent="Button" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.Text" />
    <ArgType For="_ => _.Size" Control="ControlType.Radio" />
    <ArgType For="_ => _.IconLeft" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.Text" Value='"Default"' />
        </Arguments>
        <Template>
            <Button @attributes="context.Args" OnClick="OnClickHandler">
            </Button>
        </Template>
    </Story>

    <Story Name="Interactive">
        <Arguments>
            <Arg For="_ => _.Text" Value='"Click Me"' />
        </Arguments>
        <Template>
            <div>
                <Button Text="@_interactiveText" OnClick="OnInteractiveClick" />
                <Text>@_interactiveText</Text>
            </div>
        </Template>
    </Story>

    <Story Name="Large">	
        <Arguments>
            <Arg For="_ => _.Text" Value='"Large"' />
            <Arg For="_ => _.Size" Value="TextSizeClass.Large" />
        </Arguments>
        <Template>
            <Button @attributes="context.Args" OnClick="OnClickHandler">
            </Button>
        </Template>
    </Story>

    <Story Name="With Icon">
        <Arguments>
            <Arg For="_ => _.Text" Value='"With Icon"' />
            <Arg For="_ => _.Icon" Value="_icon" />
        </Arguments>
        <Template>
            <Button @attributes="context.Args" OnClick="OnClickHandler">
            </Button>
        </Template>
    </Story>

    <Story Name="Icon Left">
        <Arguments>
            <Arg For="_ => _.Text" Value='"Icon Left"' />
            <Arg For="_ => _.IconLeft" Value="true" />
            <Arg For="_ => _.Icon" Value="_icon" />
        </Arguments>
        <Template>
            <Button @attributes="context.Args" OnClick="OnClickHandler">
            </Button>
        </Template>
    </Story>

</Stories>

@code {
    // Simple inline SVG used as the icon in stories.
    private RenderFragment _icon = @<text>
        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" xmlns="http://www.w3.org/2000/svg" aria-hidden="true">
            <circle cx="12" cy="12" r="10" stroke="currentColor" stroke-width="2" />
            <path d="M8 12l2 2 6-6" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
        </svg>
    </text>;

    private void OnClickHandler(MouseEventArgs _)
    {
        // Intentionally left blank for story preview (no-op click handler).
    }

    private int _clickCount = 0;
    private string _interactiveText = "Click Me";
    private void OnInteractiveClick(MouseEventArgs _)
    {
        _clickCount++;
        _interactiveText = $"Clicked {_clickCount}x";
    }

}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f436865636b626f782e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Checkbox.stories.razor

Lines: 1-52

```text
@attribute [Stories("Examples/Checkbox")]

<Stories TComponent="Checkbox" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.Value" />
    <ArgType For="_ => _.IsDisabled" />
    <ArgType For="_ => _.ChildContent" />

    <Story Name="Unchecked">
        <Arguments>
            <Arg For="_ => _.Value" Value="false" />
            <Arg For="_ => _.ChildContent" Value="_label" />
        </Arguments>
        <Template>
            <Checkbox @attributes="context.Args" />
        </Template>
    </Story>

    <Story Name="Interactive">
        <Template>
            <div>
                <Checkbox Value="@_checked" ValueChanged="@((bool v) => OnToggle(v))">
                    @_label
                </Checkbox>
                <Text>@($"Toggles: {_toggleCount}")</Text>
            </div>
        </Template>
    </Story>

    <Story Name="Checked">
        <Arguments>
            <Arg For="_ => _.Value" Value="true" />
            <Arg For="_ => _.ChildContent" Value="_label" />
        </Arguments>
        <Template>
            <Checkbox @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

@code {
    private RenderFragment _label = @<text>Enable feature</text>;
    private bool _checked = false;
    private int _toggleCount = 0;

    private void OnToggle(bool v)
    {
        _checked = v;
        _toggleCount++;
    }
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f436f6c756d6e2e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Column.stories.razor

Lines: 1-25

```text
@attribute [Stories("Examples/Column")]

<Stories TComponent="Column" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.ChildContent" />
    <ArgType For="_ => _.Gap" />
    <ArgType For="_ => _.Align" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_content" />
        </Arguments>
        <Template>
            <Column @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

@code {
    private RenderFragment _content = @<text>
        <Text>Top</Text>
        <Text>Bottom</Text>
    </text>;
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f436f6e7461696e65722e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Container.stories.razor

Lines: 1-26

```text
@attribute [Stories("Examples/Container")]

<Stories TComponent="Container" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.Title" />
    <ArgType For="_ => _.Subtitle" />
    <ArgType For="_ => _.ChildContent" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.Title" Value="_title" />
            <Arg For="_ => _.Subtitle" Value="_subtitle" />
            <Arg For="_ => _.ChildContent" Value="_content" />
        </Arguments>
        <Template>
            <Container @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

@code {
    private RenderFragment _title = @<text><Heading Level="2">Section</Heading></text>;
    private RenderFragment _subtitle = @<text><Text>Subtitle</Text></text>;
    private RenderFragment _content = @<text><Paragraph>Container content goes here.</Paragraph></text>;
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f436f6e7461696e657253696d706c652e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/ContainerSimple.stories.razor

Lines: 1-27

```text
@attribute [Stories("Examples/BeauoPage")]

@using Beauo.Types.Style.Classes

<Stories TComponent="BeauoPage" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.ChildContent" />

    <Story Name="Simple Page">
        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_content" />
        </Arguments>
        <Template>
            <BeauoPage @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

@code {
    private RenderFragment _content = @<text>
        <Column Align="AlignItemsClass.Center" Justify="JustifyContentClass.Center">
            <Heading Level="1">Page</Heading>
            <Paragraph>Sample page content.</Paragraph>
        </Column>
    </text>;
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f44617465546578742e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/DateText.stories.razor

Lines: 1-21

```text
@using beauo.stories.ParameterControllers
@attribute [Stories("Examples/DateText")]

<Stories TComponent="DateText<DateTime>" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.Value">
        <DateParameterController />
    </ArgType>
    <ArgType For="_ => _.Format" />

    <Story Name="Today">
        <Arguments>
            <Arg For="_ => _.Value" Value="@(DateTime.Now)" />
            <Arg For="_ => _.Format" Value='"yyyy-MM-dd"' />
        </Arguments>
        <Template>
            <DateText T="DateTime" @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

```

<a id="source-626561756f2e73746f726965732f53746f726965732f477269642e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Grid.stories.razor

Lines: 1-50

```text
@attribute [Stories("Examples/Grid")]

@using Beauo.Types.Style.Variables

<Stories TComponent="Grid" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.Columns" />

    <Story Name="Three Columns">
        <Arguments>
            <Arg For="_ => _.Columns" Value="3" />
        </Arguments>
        <Template>
            <Grid @attributes="context.Args">
                @_cells
            </Grid>
        </Template>
    </Story>

    <Story Name="Two Columns Wide">
        <Arguments>
            <Arg For="_ => _.Columns" Value="2" />
        </Arguments>
        <Template>
            <Grid @attributes="context.Args" ColumnMaxWidth="SizeVar.Size48">
                @_cells
            </Grid>
        </Template>
    </Story>

    <Story Name="Four Columns Narrow">
        <Arguments>
            <Arg For="_ => _.Columns" Value="4" />
        </Arguments>
        <Template>
            <Grid @attributes="context.Args" ColumnMaxWidth="SizeVar.Size16">
                @_cells
            </Grid>
        </Template>
    </Story>

</Stories>

@code {
    private RenderFragment _cells = @<text>
        <Column><Paragraph>Cell 1</Paragraph></Column>
        <Column><Paragraph>Cell 2</Paragraph></Column>
        <Column><Paragraph>Cell 3</Paragraph></Column>
    </text>;
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f48522e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/HR.stories.razor

Lines: 1-11

```text
@attribute [Stories("Examples/HR")]

<Stories TComponent="HR" Layout="typeof(CenteredLayout)">

    <Story Name="Default">
        <Template>
            <HR />
        </Template>
    </Story>

</Stories>

```

<a id="source-626561756f2e73746f726965732f53746f726965732f48656164696e672e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Heading.stories.razor

Lines: 1-29

```text
@attribute [Stories("Examples/Heading")]

@using Beauo.Types.Style.Classes
@using Beauo.Types.Style.Variables

<Stories TComponent="Heading" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.ChildContent" />
    <ArgType For="_ => _.Level" />
    <ArgType For="_ => _.Size" Control="ControlType.Radio" />
    <ArgType For="_ => _.Color" />
    <ArgType For="_ => _.Align" />

    <Story Name="H1 Large">
        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_content" />
            <Arg For="_ => _.Level" Value="1" />
            <Arg For="_ => _.Size" Value="TextSizeClass.Billboard" />
        </Arguments>
        <Template>
            <Heading @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

@code {
    private RenderFragment _content = @<text>Page title</text>;
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f496e6c696e654c6973742e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/InlineList.stories.razor

Lines: 1-24

```text
@attribute [Stories("Examples/InlineList")]

<Stories TComponent="InlineList" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.ChildContent" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_items" />
        </Arguments>
        <Template>
            <InlineList @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

@code {
    private RenderFragment _items = @<text>
        <InlineListItem>First</InlineListItem>
        <InlineListItem>Second</InlineListItem>
        <InlineListItem>Third</InlineListItem>
    </text>;
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f496e7075742e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Input.stories.razor

Lines: 1-34

```text
@attribute [Stories("Examples/Input")]

<Stories TComponent="Input" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.ChildContent" />
    <ArgType For="_ => _.Value" />
    <ArgType For="_ => _.IsDisabled" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_label" />
            <Arg For="_ => _.Value" Value='"Hello"' />
        </Arguments>
        <Template>
            <Input @attributes="context.Args" />
        </Template>
    </Story>

    <Story Name="Disabled">
        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_label" />
            <Arg For="_ => _.Value" Value='"Disabled"' />
            <Arg For="_ => _.IsDisabled" Value="true" />
        </Arguments>
        <Template>
            <Input @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

@code {
    private RenderFragment _label = @<text>Label</text>;
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f4c696e6b2e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Link.stories.razor

Lines: 1-31

```text
@attribute [Stories("Examples/Link")]

<Stories TComponent="Link" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.Text" />
    <ArgType For="_ => _.Href" />
    <ArgType For="_ => _.AsButton" />

    <Story Name="Anchor">
        <Arguments>
            <Arg For="_ => _.Href" Value='"https://example.com"' />
            <Arg For="_ => _.Text" Value='"Visit Example"' />
            <Arg For="_ => _.AsButton" Value="false" />
        </Arguments>
        <Template>
            <Link @attributes="context.Args" />
        </Template>
    </Story>

    <Story Name="As Button">
        <Arguments>
            <Arg For="_ => _.Href" Value='"/home"' />
            <Arg For="_ => _.Text" Value='"Go Home"' />
            <Arg For="_ => _.AsButton" Value="true" />
        </Arguments>
        <Template>
            <Link @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

```

<a id="source-626561756f2e73746f726965732f53746f726965732f4c6f616465722e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Loader.stories.razor

Lines: 1-35

```text
@attribute [Stories("Examples/Loader")]

<Stories TComponent="Loader<object>" Layout="typeof(CenteredLayout)">

	<ArgType For="_ => _.LoadingContent" />
	<ArgType For="_ => _.Value" />
	<ArgType For="_ => _.ChildContent" />

	<Story Name="Loading">
		<Arguments>
			<Arg For="_ => _.Value" Value="null" />
			<Arg For="_ => _.LoadingContent" Value="_loading" />
		</Arguments>
       <Template Context="storyContext">
			<Loader T="object" @attributes="storyContext.Args" />
		</Template>
	</Story>

	<Story Name="Loaded">
		<Arguments>
			<Arg For="_ => _.Value" Value="_data" />
			<Arg For="_ => _.ChildContent" Value="_childContent" />
		</Arguments>
       <Template Context="storyContext">
			<Loader T="object" @attributes="storyContext.Args" />
		</Template>
	</Story>

</Stories>

@code {
	private RenderFragment _loading = @<text>Loading...</text>;
	private RenderFragment<object> _childContent = _ => @<text>ChildContent</text>;
	private object _data = new { Message = "Hello" };
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f5061726167726170682e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Paragraph.stories.razor

Lines: 1-26

```text
@attribute [Stories("Examples/Paragraph")]

@using Beauo.Types.Style.Classes
@using Beauo.Types.Style.Variables

<Stories TComponent="Paragraph" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.ChildContent" />
    <ArgType For="_ => _.Size" Control="ControlType.Radio" />
    <ArgType For="_ => _.Color" />
    <ArgType For="_ => _.Align" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_content" />
        </Arguments>
        <Template>
            <Paragraph @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

@code {
    private RenderFragment _content = @<text>This is a paragraph of text used for documentation and examples.</text>;
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f526164696f47726f75702e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/RadioGroup.stories.razor

Lines: 1-33

```text
@attribute [Stories("Examples/RadioGroup")]

<Stories TComponent="RadioGroup<string>" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.Value" />
    <ArgType For="_ => _.Options" />
    <ArgType For="_ => _.Label" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.Label" Value='"Choose one"' />
            <Arg For="_ => _.Options" Value="_options" />
            <Arg For="_ => _.Value" Value='"One"' />
        </Arguments>
        <Template>
            <div>
                <RadioGroup TValue="string" @attributes="context.Args" ValueChanged="@((string v) => OnSelect(v))" />
                <Text>@($"Selected: {_selected}")</Text>
            </div>
        </Template>
    </Story>

</Stories>

@code {
    private HashSet<string> _options = new() { "One", "Two", "Three" };
    private string _selected = "One";

    private void OnSelect(string v)
    {
        _selected = v;
    }
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f52656c656173652e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Release.stories.razor

Lines: 1-38

```text
@attribute [Stories("Examples/Release")]

@using Beauo.Types.Contents
@using Beauo.Components.Documentation

<Stories TComponent="Release" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.Major" />
    <ArgType For="_ => _.Minor" />
    <ArgType For="_ => _.Patch" />
    <ArgType For="_ => _.Date" />

    <Story Name="Example Release">
        <Arguments>
            <Arg For="_ => _.Major" Value="1" />
            <Arg For="_ => _.Minor" Value="0" />
            <Arg For="_ => _.Patch" Value="0" />
            <Arg For="_ => _.Date" Value="@(DateOnly.FromDateTime(DateTime.Now))" />
        </Arguments>
        <Template>
            <Release @attributes="context.Args">
                <Overview>
                    <Text>Overview of release.</Text>
                </Overview>
                <New>
                    <Paragraph>New features added in this release.</Paragraph>
                </New>
                <Changed>
                    <Paragraph>Notable changes.</Paragraph>
                </Changed>
                <Fixes>
                    <Paragraph>Bug fixes and small improvements.</Paragraph>
                </Fixes>
            </Release>
        </Template>
    </Story>

</Stories>

```

<a id="source-626561756f2e73746f726965732f53746f726965732f526f772e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Row.stories.razor

Lines: 1-25

```text
@attribute [Stories("Examples/Row")]

<Stories TComponent="Row" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.ChildContent" />
    <ArgType For="_ => _.Gap" />
    <ArgType For="_ => _.Align" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_content" />
        </Arguments>
        <Template>
            <Row @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

@code {
    private RenderFragment _content = @<text>
        <Column><Text>Left</Text></Column>
        <Column><Text>Right</Text></Column>
    </text>;
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f53656c6563742e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Select.stories.razor

Lines: 1-24

```text
@attribute [Stories("Examples/Select")]

<Stories TComponent="Select<string>" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.Label" />
    <ArgType For="_ => _.Value" />
    <ArgType For="_ => _.Options" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.Label" Value='"Choose"' />
            <Arg For="_ => _.Options" Value="_options" />
            <Arg For="_ => _.Value" Value='"One"' />
        </Arguments>
        <Template>
            <Select TValue="string" @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

@code {
    private IEnumerable<string> _options = new[] { "One", "Two", "Three" };
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f53686170652e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Shape.stories.razor

Lines: 1-40

```text
@attribute [Stories("Examples/Shape")]

@using Beauo.Types.Contents
@using Beauo.Types.Style.Classes
@using Beauo.Types.Style.Variables

<Stories TComponent="Shape" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.Content" />
    <ArgType For="_ => _.Type" />
    <ArgType For="_ => _.Size" />

    <Story Name="Tag Blue">
        <Arguments>
            <Arg For="_ => _.Content" Value="_tagBlue" />
            <Arg For="_ => _.Type" Value="ShapeClass.Tag" />
        </Arguments>
        <Template>
            <Shape @attributes="context.Args" />
        </Template>
    </Story>

    <Story Name="Editable Content">
        <Arguments>
            <Arg For="_ => _.Content" Value="_tagBlue" />
            <Arg For="_ => _.Type" Value="ShapeClass.Tag" />
        </Arguments>
        <Template>
            <div>
                <Shape @attributes="context.Args" />
                <Paragraph>Note: ShapeContent is immutable; update via code to change values.</Paragraph>
            </div>
        </Template>
    </Story>

</Stories>

@code {
    private ShapeContent _tagBlue = new ShapeContent(BgColorVar.Blue, "42");
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f537461636b526573706f6e736976652e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/StackResponsive.stories.razor

Lines: 1-22

```text
@attribute [Stories("Examples/StackResponsive")]

@using Beauo.Types.Style.Classes

<Stories TComponent="StackResponsive" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.Gap" />
    <ArgType For="_ => _.Align" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.Gap" Value="GapClass.Medium" />
        </Arguments>
        <Template>
            <StackResponsive @attributes="context.Args">
                <Text>Top</Text>
                <Text>Bottom</Text>
            </StackResponsive>
        </Template>
    </Story>

</Stories>

```

<a id="source-626561756f2e73746f726965732f53746f726965732f546578742e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Text.stories.razor

Lines: 1-38

```text
@attribute [Stories("Examples/Text")]

@using Beauo.Types.Style.Classes
@using Beauo.Types.Style.Variables

<Stories TComponent="Text" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.ChildContent" />
    <ArgType For="_ => _.Size" Control="ControlType.Radio" />
    <ArgType For="_ => _.Align" />
    <ArgType For="_ => _.Color" />

    <Story Name="Default">
        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_content" />
        </Arguments>
        <Template>
            <Text @attributes="context.Args" />
        </Template>
    </Story>

    <Story Name="Small Centered">
        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_content" />
            <Arg For="_ => _.Size" Value="TextSizeClass.Small" />
            <Arg For="_ => _.Align" Value="TextAlignClass.Center" />
            <Arg For="_ => _.Color" Value="FgColorVar.Blue" />
        </Arguments>
        <Template>
            <Text @attributes="context.Args" />
        </Template>
    </Story>

</Stories>

@code {
    private RenderFragment _content = @<text>Sample text</text>;
}

```

<a id="source-626561756f2e73746f726965732f53746f726965732f54696d656c696e652e73746f726965732e72617a6f72"></a>

### File: beauo.stories/Stories/Timeline.stories.razor

Lines: 1-27

```text
@attribute [Stories("Examples/Timeline")]

<Stories TComponent="Timeline" Layout="typeof(CenteredLayout)">

    <ArgType For="_ => _.Title" />
    <ArgType For="_ => _.ChildContent" />

    <Story Name="Release Notes">
        <Arguments>
            <Arg For="_ => _.Title" Value='"Releases"' />
        </Arguments>
        <Template>
            <Timeline Title="Releases">
                <TimelineItem>
                    <Date>
                        <DateText Value="@(DateTime.Now)" />
                    </Date>
                    <Title>
                        <Text>Release 1.0</Text>
                    </Title>
                </TimelineItem>
            </Timeline>
        </Template>
    </Story>

</Stories>


```

<a id="source-626561756f2e73746f726965732f5f496d706f7274732e72617a6f72"></a>

### File: beauo.stories/_Imports.razor

Lines: 1-24

```text
@using System.Net.Http
@using System.Net.Http.Json
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Routing
@using Microsoft.AspNetCore.Components.Web
@using Microsoft.AspNetCore.Components.Web.Virtualization
@using Microsoft.AspNetCore.Components.WebAssembly.Http
@using Microsoft.JSInterop
@using BlazingStory.Components
@using BlazingStory.Components.Layouts
@using BlazingStory.Configurations
@using BlazingStory.Types
@using beauo.stories
@using beauo.stories.Shared
@using beauo.stories.Stories
@using Beauo.Components
@using Beauo.Components.Core
@using Beauo.Components.Animations
@using Beauo.Types.Contents
@using Beauo.Components.Settings
@using Beauo.Components.Internal
@using BlazingStory.Addons.BuiltIns.Panel.Controls.ParameterControllers.Controllers
@using Beauo.Types.Style.Base


```

<a id="source-626561756f2e73746f726965732f626561756f2e73746f726965732e637370726f6a"></a>

### File: beauo.stories/beauo.stories.csproj

Lines: 1-26

```text
<Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <OverrideHtmlAssetPlaceholders>true</OverrideHtmlAssetPlaceholders>
    <GenerateDocumentationFile>True</GenerateDocumentationFile>
    <MD2RazorDefaultBaseClass>global::BlazingStory.Internals.Pages.MarkdownPageBase</MD2RazorDefaultBaseClass>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="BlazingStory" Version="1.0.0-preview.88" />
    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" Version="10.0.9" />
    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly.DevServer" Version="10.0.9" PrivateAssets="all" />
    <PackageReference Include="MD2RazorGenerator" Version="1.2.4">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers</IncludeAssets>
    </PackageReference>
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\beauo\beauo.csproj" />
  </ItemGroup>

</Project>
```

<a id="source-626561756f2f436f6c6c656374696f6e732f4261672e6373"></a>

### File: beauo/Collections/Bag.cs

Lines: 1-40

```text
﻿using System.Text.Json.Serialization;
using Beauo.Random;

namespace Beauo.Collections;

public sealed record Bag<T>(
    IReadOnlyList<T> Items,
    IReadOnlyList<T> DiscardPile,
    IReadOnlyList<T> BurnedPile)
{
    [JsonIgnore] public int Count => Items.Count;
    [JsonIgnore] public bool IsEmpty => Items.Count == 0;

    public static Bag<T> Create(IEnumerable<T> items)
        => new([.. items], [], []);

    public Bag<T> Refill()
        => DiscardPile.Count == 0
            ? this
            : this with { Items = [.. Items, .. DiscardPile], DiscardPile = [] };

    public (Bag<T> Bag, T? Item) Draw(IRandomSource rng, bool refillIfEmpty = false)
    {
        Bag<T> source = Items.Count == 0 && refillIfEmpty ? Refill() : this;
        if (source.Items.Count == 0)
        {
            return (source, default);
        }

        int index = rng.NextInt(0, source.Items.Count);
        var next = source.Items.ToList();
        T? item = next[index];
        next.RemoveAt(index);
        return (source with { Items = next }, item);
    }

    public Bag<T> Discard(T item) => this with { DiscardPile = [.. DiscardPile, item] };
    public Bag<T> Burn(T item) => this with { BurnedPile = [.. BurnedPile, item] };
    public Bag<T> Return(T item) => this with { Items = [.. Items, item] };
}
```

<a id="source-626561756f2f436f6c6c656374696f6e732f4465636b2e6373"></a>

### File: beauo/Collections/Deck.cs

Lines: 1-80

```text
﻿using System.Text.Json.Serialization;
using Beauo.Random;

namespace Beauo.Collections;

public sealed record Deck<T>(
    IReadOnlyList<T> Items,
    IReadOnlyList<T> DiscardPile,
    IReadOnlyList<T> BurnedPile)
{
    [JsonIgnore] public int Count => Items.Count;
    [JsonIgnore] public bool IsEmpty => Items.Count == 0;

    public static Deck<T> Create(IEnumerable<T> items, IRandomSource? shuffleWith = null)
    {
        var list = items.ToList();
        shuffleWith?.Shuffle(list);
        return new Deck<T>(list, [], []);
    }

    public Deck<T> Shuffle(IRandomSource rng)
    {
        var next = Items.ToList();
        rng.Shuffle(next);
        return this with { Items = next };
    }

    public Deck<T> ReshuffleDiscards(IRandomSource rng)
    {
        if (DiscardPile.Count == 0)
        {
            return this;
        }

        var combined = Items.Concat(DiscardPile).ToList();
        rng.Shuffle(combined);
        return this with { Items = combined, DiscardPile = [] };
    }

    public (Deck<T> Deck, T? Item) DrawTop(IRandomSource? reshuffleIfEmpty = null)
    {
        Deck<T> source = Items.Count == 0 && reshuffleIfEmpty is not null
            ? ReshuffleDiscards(reshuffleIfEmpty)
            : this;

        if (source.Items.Count == 0)
        {
            return (source, default);
        }

        var next = source.Items.ToList();
        T? item = next[^1];
        next.RemoveAt(next.Count - 1);
        return (source with { Items = next }, item);
    }

    public (Deck<T> Deck, T? Item) DrawBottom()
    {
        if (Items.Count == 0)
        {
            return (this, default);
        }

        var next = Items.ToList();
        T? item = next[0];
        next.RemoveAt(0);
        return (this with { Items = next }, item);
    }

    public Deck<T> Discard(T item) => this with { DiscardPile = [.. DiscardPile, item] };
    public Deck<T> Burn(T item) => this with { BurnedPile = [.. BurnedPile, item] };
    public Deck<T> PutOnTop(T item) => this with { Items = [.. Items, item] };
    public Deck<T> PutOnBottom(T item) => this with { Items = [item, .. Items] };
    public Deck<T> Return(T item, IRandomSource rng)
    {
        var next = Items.ToList();
        next.Insert(rng.NextInt(0, next.Count + 1), item);
        return this with { Items = next };
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f416e696d6174696f6e732f416e696d6174696f6e57726170706572426173652e6373"></a>

### File: beauo/Components/Animations/AnimationWrapperBase.cs

Lines: 1-80

```text
﻿using Microsoft.AspNetCore.Components;

namespace Beauo.Components.Animations;

public abstract class AnimationWrapperBase : ComponentBase, IDisposable
{
    [Parameter] public EventCallback OnAnimationComplete { get; set; }
    [Parameter, EditorRequired] public int AnimationToken { get; set; }
    [Parameter] public TimeSpan Duration { get; set; } = TimeSpan.FromMilliseconds(500);
    [Parameter] public TimeSpan Stagger { get; set; } = TimeSpan.Zero;
    [Parameter] public int Index { get; set; }
    [Parameter] public bool IsTarget { get; set; } = true;
    [Parameter, EditorRequired] public RenderFragment? ChildContent { get; set; }

    protected abstract string AnimationName { get; }

    protected bool IsAnimating { get; set; }

    protected string WrapperStyle =>
        $"--{AnimationName}-duration: {Duration.TotalMilliseconds}ms; " +
        $"--{AnimationName}-stagger-delay: {Index * Stagger.TotalMilliseconds}ms;";

    protected string CssClass => IsAnimating ? "active" : "";

    private int _lastToken;
    private bool _disposed;

    protected override void OnParametersSet()
    {
        if (!IsTarget || AnimationToken == _lastToken || IsAnimating)
        {
            return;
        }

        _ = StartAnimationAsync();
    }

    private async Task StartAnimationAsync()
    {
        if (_disposed || IsAnimating)
        {
            return;
        }

        _lastToken = AnimationToken;

        IsAnimating = true;
        StateHasChanged();

        await Task.Delay(Duration + TimeSpan.FromMilliseconds((Index * Stagger.TotalMilliseconds) + 200));

        if (_disposed)
        {
            return;
        }

        IsAnimating = false;
        StateHasChanged();

        if (OnAnimationComplete.HasDelegate)
        {
            await OnAnimationComplete.InvokeAsync(Index);
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f416e696d6174696f6e732f466c6970577261707065722e72617a6f72"></a>

### File: beauo/Components/Animations/FlipWrapper.razor

Lines: 1-11

```text
﻿@namespace Beauo.Components.Animations

@inherits AnimationWrapperBase

<div class="@CssClass" style="@WrapperStyle">
	@ChildContent
</div>

@code {
    protected override string AnimationName => "flip";
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f416e696d6174696f6e732f466c6970577261707065722e72617a6f722e73637373"></a>

### File: beauo/Components/Animations/FlipWrapper.razor.scss

Lines: 1-29

```text
$flip-duration: 0.5s;

div {
    &.active {
        animation: flip var(--flip-duration, $flip-duration) linear;
        animation-delay: var(--flip-stagger-delay, 0s);
        animation-fill-mode: forwards;
    }
}

@keyframes flip {
    0% {
        transform: rotateX(0);
    }

    50% {
        transform: rotateX(90deg);
    }

    100% {
        transform: rotateX(0);
    }
}

@media (prefers-reduced-motion: reduce) {
    .active {
        animation: none;
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f416e696d6174696f6e732f5368616b65577261707065722e72617a6f72"></a>

### File: beauo/Components/Animations/ShakeWrapper.razor

Lines: 1-11

```text
﻿@namespace Beauo.Components.Animations

@inherits AnimationWrapperBase

<div class="@CssClass" style="@WrapperStyle">
	@ChildContent
</div>

@code {
	protected override string AnimationName => "shake";
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f416e696d6174696f6e732f5368616b65577261707065722e72617a6f722e73637373"></a>

### File: beauo/Components/Animations/ShakeWrapper.razor.scss

Lines: 1-60

```text
$shake-duration: 0.5s;

div {
    &.active {
        animation: shake var(--shake-duration, $shake-duration) ease-in-out forwards;
        animation-delay: var(--shake-stagger-delay, 0s);
    }
}

@keyframes shake {
    0% {
        transform: translateX(0);
    }

    10% {
        transform: translateX(-10px);
    }

    20% {
        transform: translateX(10px);
    }

    30% {
        transform: translateX(-10px);
    }

    40% {
        transform: translateX(10px);
    }

    50% {
        transform: translateX(-10px);
    }

    60% {
        transform: translateX(10px);
    }

    70% {
        transform: translateX(-10px);
    }

    80% {
        transform: translateX(10px);
    }

    90% {
        transform: translateX(-10px);
    }

    100% {
        transform: translateX(0);
    }
}

@media (prefers-reduced-motion: reduce) {
    .active {
        animation: none;
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f426561756f5265616374697665436f6d706f6e656e742e6373"></a>

### File: beauo/Components/BeauoReactiveComponent.cs

Lines: 1-43

```text
﻿using Beauo.State;
using Microsoft.AspNetCore.Components;

namespace Beauo.Components;

public abstract class BeauoReactiveComponent : ComponentBase, IDisposable
{
    private readonly List<IStateNotifier> _subscriptions = [];
    private bool _disposed;

    protected void Subscribe(IStateNotifier notifier)
    {
        if (_subscriptions.Contains(notifier))
        {
            return;
        }

        notifier.Changed += OnSourceChanged;
        _subscriptions.Add(notifier);
    }

    private void OnSourceChanged()
    {
        if (_disposed)
        {
            return;
        }

        _ = InvokeAsync(StateHasChanged);
    }

    public virtual void Dispose()
    {
        _disposed = true;
        foreach (IStateNotifier notifier in _subscriptions)
        {
            notifier.Changed -= OnSourceChanged;
        }

        _subscriptions.Clear();
        GC.SuppressFinalize(this);
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f416374696f6e732f427574746f6e2e72617a6f72"></a>

### File: beauo/Components/Common/Actions/Button.razor

Lines: 1-26

```text
﻿@namespace Beauo.Components

<button type="button" class="@ClassNames" @onclick="OnClick">
    <Row Align="@AlignItemsClass.Center" Reverse="@IconLeft" Gap="@GapClass.Small">
        <Text Size="Size" >
            @Text
        </Text>
        @if (Icon is not null)
        {
            @Icon
        }
    </Row>
</button>

@code {
    [Parameter, EditorRequired] public string Text { get; set; }
    [Parameter] public TextSizeClass? Size { get; set; } = TextSizeClass.Medium;
	[Parameter] public RenderFragment? Icon { get; set; }

	[Parameter] public bool IconLeft { get; set; } = false;
	[Parameter] public bool Thick { get; set; } = false;

    [Parameter, EditorRequired] public EventCallback<MouseEventArgs> OnClick { get; set; }

    private string ClassNames => $"{Size} {(Thick ? "thick" : null)}".Trim();
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f416374696f6e732f427574746f6e2e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Actions/Button.razor.scss

Lines: 1-27

```text
button {
    padding: var(--size-4x) var(--size-12x);
    font-weight: 500;
    color: rgb(var(--rgb-alt-fg));
    background-color: rgb(var(--rgb-alt-bg));
    border: none;
    border-radius: 8px;
    text-decoration: none;
    box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.05);

    &.thick {
        padding-block: var(--size-8x)
    }

    &:hover {
        background-color: rgb(var(--rgb-alt-bg), 0.85);
        box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.08);
    }

    &:active {
        box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.05);
    }

    ::deep svg {
        height: 1lh;
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f416374696f6e732f4c696e6b2e72617a6f72"></a>

### File: beauo/Components/Common/Actions/Link.razor

Lines: 1-31

```text
﻿@namespace Beauo.Components

@inject NavigationManager NavigationManager

@if (AsButton)
{
    <Button Text="@Text" IconLeft="@(!IconRight)" Icon="@Icon" OnClick="() => NavigationManager.NavigateTo(Href)" />
}
else
{
    <a href="@Href">
        <Row Align="@AlignItemsClass.Center" Gap="GapClass.Tiny" Reverse="@IconRight">
            @if (Icon is not null)
            {
                @Icon
            }
            <Text Size="TextSizeClass.Inherit" >
                @Text
            </Text>
        </Row>
    </a>
}

@code {
    [Parameter, EditorRequired] public string Href { get; set; }
    [Parameter, EditorRequired] public string Text { get; set; }
    [Parameter] public bool IconRight { get; set; } = false;
    [Parameter] public bool AsButton { get; set; }

    [Parameter] public RenderFragment? Icon { get; set; }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f416374696f6e732f4c696e6b2e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Actions/Link.razor.scss

Lines: 1-23

```text
a {
    display: inline-flex;
    align-items: baseline;
    color: #2563eb;
    font-weight: 500;
    text-decoration: none;

    &:focus-visible {
        outline: 2px solid #2563eb;
        outline-offset: 3px;
        border-radius: 2px;
    }

    ::deep .row {
        align-items: baseline;
    }

    ::deep svg {
        height: 1em;
        flex-shrink: 0;
        align-self: center;
    }
}

```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f496e6c696e652f44617465546578742e72617a6f72"></a>

### File: beauo/Components/Common/Inline/DateText.razor

Lines: 1-18

```text
﻿@namespace Beauo.Components
@typeparam T where T : struct

<Text Color="@Color">@FormattedDate</Text>

@code {
	[Parameter, EditorRequired] public T Value { get; set; }
	[Parameter] public string Format { get; set; } = "yyyy-MM-dd";
	[Parameter] public FgColorVar? Color { get; set; }

	private string FormattedDate => Value switch
	{
		DateOnly date => date.ToString(Format),
		DateTime dateTime => dateTime.ToString(Format),
		DateTimeOffset offset => offset.ToString(Format),
		_ => Convert.ToDateTime(Value).ToString(Format)
	};
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f496e6c696e652f48656164696e672e72617a6f72"></a>

### File: beauo/Components/Common/Inline/Heading.razor

Lines: 1-46

```text
﻿@namespace Beauo.Components

@if (Level == 1)
{
	<h1 class="@Align">
		<Text ChildContent="@ChildContent" Size="@Size" Color="@Color" />
	</h1>
}
else if (Level == 2)
{
	<h2 class="@Align">
		<Text ChildContent="@ChildContent" Size="@Size" Color="@Color" />
	</h2>
}
else if (Level == 3)
{
	<h3 class="@Align">
		<Text ChildContent="@ChildContent" Size="@Size" Color="@Color" />
	</h3>
}
else if (Level == 4)
{
	<h4 class="@Align">
		<Text ChildContent="@ChildContent" Size="@Size" Color="@Color" />
	</h4>
}
else if (Level == 5)
{
	<h5 class="@Align">
		<Text ChildContent="@ChildContent" Size="@Size" Color="@Color" />
	</h5>
}
else
{
	<h6 class="@Align">
		<Text ChildContent="@ChildContent" Size="@Size" Color="@Color" />
	</h6>
}

@code {
    [Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }
    [Parameter] public int Level { get; set; } = 1;
    [Parameter] public TextSizeClass Size { get; set; } = TextSizeClass.Large;
	[Parameter] public FgColorVar? Color { get; set; }
	[Parameter] public TextAlignClass Align { get; set; } = TextAlignClass.Left;
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f496e6c696e652f496e6c696e654c6973742e72617a6f72"></a>

### File: beauo/Components/Common/Inline/InlineList.razor

Lines: 1-7

```text
﻿@namespace Beauo.Components

<ul>@ChildContent</ul>

@code {
	[Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f496e6c696e652f496e6c696e654c6973742e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Inline/InlineList.razor.scss

Lines: 0-0

```text

```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f496e6c696e652f496e6c696e654c6973744974656d2e72617a6f72"></a>

### File: beauo/Components/Common/Inline/InlineListItem.razor

Lines: 1-7

```text
﻿@namespace Beauo.Components

<li>@ChildContent</li>

@code {
	[Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f496e6c696e652f5061726167726170682e72617a6f72"></a>

### File: beauo/Components/Common/Inline/Paragraph.razor

Lines: 1-14

```text
﻿@namespace Beauo.Components

<p class="@Align">
	<Text ChildContent="@ChildContent"
		  Size="@Size"
		  Color="@Color" />
</p>

@code {
    [Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }
    [Parameter] public TextSizeClass Size { get; set; } = TextSizeClass.Medium;
    [Parameter] public FgColorVar? Color { get; set; }
    [Parameter] public TextAlignClass Align { get; set; } = TextAlignClass.Left;
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f496e6c696e652f5061726167726170682e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Inline/Paragraph.razor.scss

Lines: 1-3

```text
p {
    line-height: 1.5;
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f496e6c696e652f546578742e72617a6f72"></a>

### File: beauo/Components/Common/Inline/Text.razor

Lines: 1-12

```text
﻿@namespace Beauo.Components

<span class="@ClassNames">@ChildContent</span>

@code {
	[Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }
	[Parameter] public TextSizeClass Size { get; set; } = TextSizeClass.Medium;
	[Parameter]	public TextAlignClass Align { get; set; } = TextAlignClass.Inherit;	
	[Parameter] public FgColorVar? Color { get; set; }

	private string ClassNames => $"{Size} {Color?.AsClass} {Align}".Trim();
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f496e6c696e652f546578742e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Inline/Text.razor.scss

Lines: 1-53

```text
// Alignment
.text-align-inherit {
    text-align: inherit;
}

.text-left {
    text-align: left;
}

.text-center {
    text-align: center;
}

.text-right {
    text-align: right;
}

.text-justify {
    text-align: justify;
}

.text-start {
    text-align: start;
}

.text-end {
    text-align: end;
}

// Size
.text-tiny {
    font-size: clamp(8px, 0.5vw, 10px);
}

.text-small {
    font-size: clamp(12px, 1.5vw, 14px);
}

.text-medium {
    font-size: clamp(16px, 2vw, 18px);
}

.text-large {
    font-size: clamp(24px, 4vw, 32px);
}

.text-huge {
    font-size: clamp(48px, 6vw, 160px);
}

.text-billboard {
    font-size: clamp(96px, 8vw, 256px);
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f4c6f616465722e72617a6f72"></a>

### File: beauo/Components/Common/Loader.razor

Lines: 1-28

```text
﻿@namespace Beauo.Components

@typeparam T where T : class

@if (Value is null)
{
	@if (LoadingContent is not null)
	{
		@LoadingContent
	}
	else
	{
		<p>Loading...</p>
	}
}
else
{
	@ChildContent(_output)
}

@code {
	[Parameter, EditorRequired] public T? Value { get; set; }

	[Parameter, EditorRequired] public RenderFragment<T> ChildContent { get; set; }
	[Parameter] public RenderFragment? LoadingContent { get; set; }
	
	private T _output => Value ?? throw new InvalidOperationException("Value is required when rendering ChildContent.");
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5368617065732f53686170652e72617a6f72"></a>

### File: beauo/Components/Common/Shapes/Shape.razor

Lines: 1-16

```text
﻿@namespace Beauo.Components

@using Beauo.Types.Contents
@using Beauo.Types.Style

<div class=@($"{Type} {Content.Color.AsClass}")>
	<Text Size="Size" Color="Content.Color.Accent">
		@Content.Text
	</Text>
</div>

@code {
	[Parameter, EditorRequired] public ShapeContent Content { get; set; }
	[Parameter, EditorRequired] public ShapeClass Type { get; set; }
	[Parameter] public TextSizeClass Size { get; set; } = TextSizeClass.Medium;
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5368617065732f53686170652e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Shapes/Shape.razor.scss

Lines: 1-7

```text
div {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    padding: var(--size-2x) var(--size-8x);
    font-weight: 500;
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f436f6c756d6e2e72617a6f72"></a>

### File: beauo/Components/Common/Structure/Column.razor

Lines: 1-13

```text
﻿@namespace Beauo.Components

<div class="col @Gap @Align @Justify @(Reverse ? "reverse" : "")">
	@ChildContent
</div>

@code {
	[Parameter, EditorRequired] public required RenderFragment ChildContent { get; set; }
	[Parameter] public GapClass Gap { get; set; } = GapClass.Medium;
	[Parameter] public AlignItemsClass Align { get; set; } = AlignItemsClass.Start;
	[Parameter] public JustifyContentClass Justify { get; set; } = JustifyContentClass.Start;
	[Parameter] public bool Reverse { get; set; } = false;
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f436f6c756d6e2e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Structure/Column.razor.scss

Lines: 1-9

```text
.col {
    flex: 1;
    display: flex;
    flex-direction: column;

    &.reverse {
        flex-direction: column-reverse;
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f436f6e7461696e65722e72617a6f72"></a>

### File: beauo/Components/Common/Structure/Container.razor

Lines: 1-17

```text
﻿@namespace Beauo.Components

<section>
	<div class="header">
		<Column Gap="GapClass.Tiny">
			@Title
			@Subtitle
		</Column>
	</div>
	<div class="content">@ChildContent</div>
</section>

@code {
	[Parameter, EditorRequired] public RenderFragment Title { get; set; } = default!;
	[Parameter] public RenderFragment? Subtitle { get; set; }
	[Parameter] public RenderFragment? ChildContent { get; set; }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f436f6e7461696e65722e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Structure/Container.razor.scss

Lines: 1-10

```text
section {
    .header {
        padding: var(--size-8x) var(--size-16x);
    }

    & > .content {
        border-top: 1px solid var(--rgb-light);
        padding: var(--size-8x) var(--size-16x) var(--size-8x) var(--size-16x);
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f477269642e72617a6f72"></a>

### File: beauo/Components/Common/Structure/Grid.razor

Lines: 1-22

```text
﻿@namespace Beauo.Components

@using Beauo.Types.Style

<div class="grid @Gap @Align @Justify"
	 style="@GridStyle">
	@ChildContent
</div>

@code {
	[Parameter, EditorRequired] public required RenderFragment ChildContent { get; set; }
	[Parameter, EditorRequired] public int Columns { get; set; }
	[Parameter] public SizeVar? ColumnMaxWidth { get; set; }
	[Parameter] public GapClass Gap { get; set; } = GapClass.Medium;
	[Parameter] public AlignItemsClass Align { get; set; } = AlignItemsClass.Center;
	[Parameter] public JustifyContentClass Justify { get; set; } = JustifyContentClass.Center;
	
	private string GridStyle => new CssStyleBuilder()
		.AddStyle(CssProperty.GridTemplateColumns, $"repeat({Columns}, 1fr)")
		.AddStyle(CssProperty.Width, ColumnMaxWidth != null ? $"min(100%, calc({Columns} * {ColumnMaxWidth.AsValue}))" : null)
		.ToString();
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f477269642e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Structure/Grid.razor.scss

Lines: 1-3

```text
.grid {
    display: grid;
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f48522e72617a6f72"></a>

### File: beauo/Components/Common/Structure/HR.razor

Lines: 1-3

```text
﻿@namespace Beauo.Components

<hr />
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f48522e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Structure/HR.razor.scss

Lines: 1-4

```text
hr {
    width: 100%;
    border-color: #e5e7eb;
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f526f772e72617a6f72"></a>

### File: beauo/Components/Common/Structure/Row.razor

Lines: 1-15

```text
﻿@namespace Beauo.Components

<div class="row @Gap @Align @Justify @(Reverse ? "reverse" : "") @(Wrap ? "wrap" : "")">
	@ChildContent
</div>

@code{
	[Parameter, EditorRequired] public required RenderFragment ChildContent { get; set; }
	[Parameter] public GapClass Gap { get; set; } = GapClass.Medium;
	[Parameter] public AlignItemsClass Align { get; set; } = AlignItemsClass.Start;
	[Parameter] public JustifyContentClass Justify { get; set; } = JustifyContentClass.Start;
	[Parameter] public bool Reverse { get; set; } = false;
	[Parameter] public bool Wrap { get; set; } = false;

}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f526f772e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Structure/Row.razor.scss

Lines: 1-13

```text
.row {
    flex: 1;
    display: flex;
    flex-direction: row;

    &.wrap {
        flex-wrap: wrap;
    }

    &.reverse {
        flex-direction: row-reverse;
    }
}

```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f537461636b526573706f6e736976652e72617a6f72"></a>

### File: beauo/Components/Common/Structure/StackResponsive.razor

Lines: 1-13

```text
﻿@namespace Beauo.Components

<div class="col @Gap @Align @Justify @(Reverse ? "reverse" : "")">
	@ChildContent
</div>

@code {
	[Parameter, EditorRequired] public required RenderFragment ChildContent { get; set; }
	[Parameter] public GapClass Gap { get; set; } = GapClass.Medium;
	[Parameter] public AlignItemsClass Align { get; set; } = AlignItemsClass.Start;
	[Parameter] public JustifyContentClass Justify { get; set; } = JustifyContentClass.Start;
	[Parameter] public bool Reverse { get; set; } = false;
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f537461636b526573706f6e736976652e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Structure/StackResponsive.razor.scss

Lines: 1-19

```text
div {
    flex: 1;
    display: flex;
    flex-direction: column;

    &.reverse {
        flex-direction: column-reverse;
    }
}

@media (min-width: 768px) {
    div {
        flex-direction: row;

        &.reverse {
            flex-direction: row-reverse;
        }
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f54696d656c696e652e72617a6f72"></a>

### File: beauo/Components/Common/Structure/Timeline.razor

Lines: 1-12

```text
﻿@namespace Beauo.Components

<Column>
	<Heading>@Title</Heading>

	@ChildContent
</Column>

@code {
    [Parameter, EditorRequired] public string Title { get; set; }
    [Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f54696d656c696e654974656d2e72617a6f72"></a>

### File: beauo/Components/Common/Structure/TimelineItem.razor

Lines: 1-20

```text
﻿@namespace Beauo.Components

<StackResponsive Gap="GapClass.Tiny">
	<div class="meta">
		@Date
		@Extras
	</div>
	
	<Container Title="@Title" Subtitle="@Subtitle" ChildContent="@ExpandedContent" />
</StackResponsive>

<HR/>

@code {
	[Parameter, EditorRequired] public RenderFragment Date { get; set; }
	[Parameter, EditorRequired] public RenderFragment Title { get; set; }
	[Parameter] public RenderFragment? Subtitle { get; set; }
	[Parameter] public RenderFragment? ExpandedContent { get; set; }
	[Parameter] public RenderFragment? Extras { get; set; }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f6d6d6f6e2f5374727563747572652f54696d656c696e654974656d2e72617a6f722e73637373"></a>

### File: beauo/Components/Common/Structure/TimelineItem.razor.scss

Lines: 1-16

```text
.meta {
    flex-shrink: 0;
    display: flex;
    gap: var(--size-8x);
    flex-direction: row;
    padding: var(--size-8x) var(--size-16x);
}

@media (min-width: 768px) {
    .meta {
        flex-direction: column;
        margin-top: var(--size-8x);
        align-items: flex-end;
        gap: var(--size-2x);
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f72652f426561756f506167652e72617a6f72"></a>

### File: beauo/Components/Core/BeauoPage.razor

Lines: 1-10

```text
﻿@namespace Beauo.Components.Core

<div class="@((NoScroll ? "no-scroll" : ""))">
	@ChildContent
</div>

@code {
	[Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }
	[Parameter] public bool NoScroll { get; set; }
}

```

<a id="source-626561756f2f436f6d706f6e656e74732f436f72652f426561756f506167652e72617a6f722e73637373"></a>

### File: beauo/Components/Core/BeauoPage.razor.scss

Lines: 1-15

```text
$breakpoints: ( tablet: 768px, desktop: 1200px, desktop-large: 1440px, desktop-xl: 1920px, desktop-4k: 2560px );

div {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    min-height: 100dvh;
    padding-inline: clamp(10%, 30vw - 192px, 35%) !important;
    padding-block: 5dvh;

    &.no-scroll {
        height: 100dvh;
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f72652f426561756f506167654e6f74466f756e642e72617a6f72"></a>

### File: beauo/Components/Core/BeauoPageNotFound.razor

Lines: 1-25

```text
﻿@namespace Beauo.Components.Core

<BeauoPage>
    <Column Align="AlignItemsClass.Center" Justify="JustifyContentClass.Center">
        <Heading Level="1" Size="TextSizeClass.Billboard" Align="TextAlignClass.Center">
			404
		</Heading>
        <Heading Level="2" Size="TextSizeClass.Large" Align="TextAlignClass.Center">
			Page Not Found
		</Heading>

        <Paragraph Color="FgColorVar.Grey" Size="TextSizeClass.Medium" Align="TextAlignClass.Center" >
			The page you are looking for might have been removed, had its name changed, or is temporarily unavailable.
		</Paragraph>
            
		<Link Href="./" Text="Go Back Home" AsButton>
            <Icon>
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                    <line x1="5" y1="12" x2="19" y2="12"></line>
                    <polyline points="12 5 19 12 12 19"></polyline>
                </svg>
            </Icon>
        </Link>
    </Column>
</BeauoPage>
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f72652f5472616e736974696f6e506167652f506167655472616e736974696f6e2e72617a6f72"></a>

### File: beauo/Components/Core/TransitionPage/PageTransition.razor

Lines: 1-83

```text
﻿@using Web.Client.Pages
@typeparam TKey where TKey : struct, Enum
@implements IDisposable

<div class="page-transition-viewport">
    <CascadingValue Value="this" IsFixed="true">
        @ChildContent
    </CascadingValue>
</div>

@code {
	[Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }
	[Parameter, EditorRequired] public TKey ActiveKey { get; set; }

	private readonly HashSet<PageTransitionPage<TKey>> _pages = new();

	private TKey? _activeKey;
	private TKey? _exitingKey;
	private TransitionDirection _direction = TransitionDirection.Forward;
	private CancellationTokenSource? _cts;

	internal event Action? StateChanged;

	internal TransitionDirection Direction => _direction;

	internal void RegisterPage(PageTransitionPage<TKey> page) =>
		_pages.Add(page);

	internal void UnregisterPage(PageTransitionPage<TKey> page) =>
		_pages.Remove(page);

	protected override async Task OnParametersSetAsync()
	{
		if (IsActive(ActiveKey))
		{
			return;
		}

        var previousKey = _activeKey;

        _direction = Convert.ToInt64(ActiveKey) >= Convert.ToInt64(previousKey)
            ? TransitionDirection.Forward
            : TransitionDirection.Backward;

        _exitingKey = previousKey;
        _activeKey = ActiveKey;

        _cts?.CancelAsync();
        _cts?.Dispose();

        _cts = new CancellationTokenSource();

        StateChanged?.Invoke();

        await RunExitAnimationAsync(_cts.Token);
    }

    private async Task RunExitAnimationAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(2000, token);

            _exitingKey = null;

            await InvokeAsync(() => StateChanged?.Invoke());
        }
        catch (OperationCanceledException)
        {
            // A newer transition superseded this one.
        }
    }

	internal bool IsActive(TKey key) => _activeKey.HasValue &&		EqualityComparer<TKey>.Default.Equals(_activeKey.Value, key);

	internal bool IsExiting(TKey key) => _exitingKey.HasValue &&		EqualityComparer<TKey>.Default.Equals(_exitingKey.Value, key);

    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }
}

```

<a id="source-626561756f2f436f6d706f6e656e74732f436f72652f5472616e736974696f6e506167652f506167655472616e736974696f6e2e72617a6f722e73637373"></a>

### File: beauo/Components/Core/TransitionPage/PageTransition.razor.scss

Lines: 1-5

```text
.page-transition-viewport {
    position: relative;
    width: 100%;
    height: 100%;
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f72652f5472616e736974696f6e506167652f506167655472616e736974696f6e506167652e72617a6f72"></a>

### File: beauo/Components/Core/TransitionPage/PageTransitionPage.razor

Lines: 1-63

```text
﻿@typeparam TKey where TKey : struct, Enum
@implements IDisposable

@if (IsRelevant)
{
	<div class="page-transition-panel @GetStateClass()">
		@ChildContent
	</div>
}

@code {
	[CascadingParameter] public required PageTransition<TKey> Parent { get; set; }
	[Parameter, EditorRequired] public TKey Key { get; set; }
	[Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }
	[Parameter] public bool HideExiting { get; set; }

	private bool IsRelevant => Parent.IsActive(Key) || (!HideExiting && Parent.IsExiting(Key));

	protected override void OnInitialized()
	{
		if (Parent is null)
		{
			throw new InvalidOperationException($"{nameof(PageTransitionPage<TKey>)} must be used inside a matching " + $"{nameof(PageTransition<TKey>)}.");
		}

		Parent.RegisterPage(this);
		Parent.StateChanged += OnParentStateChanged;
	}

	private void OnParentStateChanged() => InvokeAsync(StateHasChanged);

	private string GetStateClass()
	{
		if (Parent is null)
		{
			return string.Empty;
		}

		var direction = Parent.Direction.ToString().ToLowerInvariant();

		if (Parent.IsExiting(Key))
		{
			return $"exiting {direction}";
		}

		if (Parent.IsActive(Key))
		{
			return $"active {direction}";
		}

		return string.Empty;
	}

	public void Dispose()
	{
		if (Parent is null)
			return;

		Parent.StateChanged -= OnParentStateChanged;
		Parent.UnregisterPage(this);
	}
}


```

<a id="source-626561756f2f436f6d706f6e656e74732f436f72652f5472616e736974696f6e506167652f506167655472616e736974696f6e506167652e72617a6f722e73637373"></a>

### File: beauo/Components/Core/TransitionPage/PageTransitionPage.razor.scss

Lines: 1-79

```text
.page-transition-panel {
    position: absolute;
    inset: 0;
    display: flex;
    align-items: center;
    justify-content: center;
}

/* Forward Animations (Slide Up) */
@keyframes slideOutUp {
    from {
        transform: translateY(0);
        opacity: 1;
    }

    to {
        transform: translateY(-100%);
        opacity: 0;
    }
}

@keyframes slideInUp {
    from {
        transform: translateY(100%);
        opacity: 0;
    }

    to {
        transform: translateY(0);
        opacity: 1;
    }
}

/* Backward Animations (Slide Down) */
@keyframes slideOutDown {
    from {
        transform: translateY(0);
        opacity: 1;
    }

    to {
        transform: translateY(100%);
        opacity: 0;
    }
}

@keyframes slideInDown {
    from {
        transform: translateY(-100%);
        opacity: 0;
    }

    to {
        transform: translateY(0);
        opacity: 1;
    }
}

.exiting.forward {
    animation: slideOutUp 2s cubic-bezier(0.76, 0, 0.24, 1) forwards;
    pointer-events: none;
    z-index: 2;
}

.active.forward {
    animation: slideInUp 2s cubic-bezier(0.76, 0, 0.24, 1) forwards;
    z-index: 1;
}

.exiting.backward {
    animation: slideOutDown 2s cubic-bezier(0.76, 0, 0.24, 1) forwards;
    pointer-events: none;
    z-index: 2;
}

.active.backward {
    animation: slideInDown 2s cubic-bezier(0.76, 0, 0.24, 1) forwards;
    z-index: 1;
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f436f72652f5472616e736974696f6e506167652f5472616e736974696f6e446972656374696f6e2e6373"></a>

### File: beauo/Components/Core/TransitionPage/TransitionDirection.cs

Lines: 1-7

```text
﻿namespace Beauo.Components.Core.TransitionPage;

public enum TransitionDirection
{
    Forward,
    Backward
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f446f63756d656e746174696f6e2f52656c656173652e72617a6f72"></a>

### File: beauo/Components/Documentation/Release.razor

Lines: 1-69

```text
﻿@namespace Beauo.Components.Documentation

@using Beauo.Types.Contents

<TimelineItem>
	<Date>
		<DateText Value="@Date" Color="FgColorVar.Grey" />
	</Date>

	<Title>
		<Heading Level="2">Release @($"{Major}.{Minor}.{Patch}")</Heading>
	</Title>

	<Subtitle>
		<Text Color="FgColorVar.Grey" Align="TextAlignClass.Left">@Overview</Text>
	</Subtitle>

	<Extras>
		<Row Wrap>
		@foreach (var tag in Tags)
		{
			
			<Shape Type="ShapeClass.Tag" Content="@tag" Size="TextSizeClass.Medium" />
			}
		</Row>
	</Extras>

	<ExpandedContent>
		<Column>
			@if (New is not null)
			{
				<div>
					<Heading Level="3" Size="@TextSizeClass.Medium">What's New</Heading>
					@New
				</div>
			}

			@if (Changed is not null)
			{
				<div>
					<Heading Level="3" Size="@TextSizeClass.Medium">What's Changed</Heading>
					@Changed
				</div>
			}

			@if (Fixes is not null)
			{
				<div>
					<Heading Level="3" Size="@TextSizeClass.Medium">Fixes</Heading>
					@Fixes
				</div>
			}
		</Column>
	</ExpandedContent>
</TimelineItem>

@code {
	[Parameter, EditorRequired] public int Major { get; set; }
	[Parameter, EditorRequired] public int Minor { get; set; }
	[Parameter, EditorRequired] public int Patch { get; set; }
	[Parameter, EditorRequired] public DateOnly Date { get; set; }

	[Parameter] public IReadOnlyList<ShapeContent> Tags { get; set; } = [];

	[Parameter] public RenderFragment? Overview { get; set; }
	[Parameter] public RenderFragment? New { get; set; }
	[Parameter] public RenderFragment? Changed { get; set; }
	[Parameter] public RenderFragment? Fixes { get; set; }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f446f63756d656e746174696f6e2f52656c656173654e6f74657354696d656c696e652e72617a6f72"></a>

### File: beauo/Components/Documentation/ReleaseNotesTimeline.razor

Lines: 1-9

```text
﻿@namespace Beauo.Components.Documentation

<Timeline Title="Release Notes">
	@ChildContent
</Timeline>

@code {
	[Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f446f63756d656e746174696f6e2f52656c65617365546167732e6373"></a>

### File: beauo/Components/Documentation/ReleaseTags.cs

Lines: 1-21

```text
﻿using Beauo.Types.Contents;
using Beauo.Types.Style.Variables;

namespace Beauo.Components.Documentation;

public static class ReleaseTag
{
    public static readonly ShapeContent Initial = new(BgColorVar.Blue, "Initial");
    public static readonly ShapeContent Technical = new(BgColorVar.Blue, "Technical");
    public static readonly ShapeContent Performance = new(BgColorVar.Blue, "Performance");

    public static readonly ShapeContent New = new(BgColorVar.Green, "New");

    public static readonly ShapeContent Overhaul = new(BgColorVar.Yellow, "Overhaul");
    public static readonly ShapeContent Patch = new(BgColorVar.Yellow, "Patch");

    public static readonly ShapeContent Balance = new(BgColorVar.Orange, "Balance");
    public static readonly ShapeContent Fix = new(BgColorVar.Orange, "Fix");

    public static readonly ShapeContent Breaking = new(BgColorVar.Red, "Breaking");
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f436865636b626f782e72617a6f72"></a>

### File: beauo/Components/Settings/Checkbox.razor

Lines: 1-18

```text
﻿@namespace Beauo.Components.Settings

<Field Label="@ChildContent" InputFirst>
		<input type="checkbox"
			   @bind="@Value"
			   @bind:after="@(() => ValueChanged.InvokeAsync(Value))"
			   disabled="@IsDisabled" />
</Field>


@code {
	[Parameter, EditorRequired]	public bool Value { get; set; }
	[Parameter, EditorRequired]	public EventCallback<bool> ValueChanged { get; set; }

	[Parameter] public bool IsDisabled { get; set; }

	[Parameter] public RenderFragment? ChildContent { get; set; }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f436865636b626f782e72617a6f722e73637373"></a>

### File: beauo/Components/Settings/Checkbox.razor.scss

Lines: 1-11

```text
input[type="checkbox"] {
    width: 1.125rem;
    height: 1.125rem;
    margin: 0;
    cursor: pointer;
    accent-color: #111827;

    &:disabled {
        cursor: not-allowed;
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f436865636b626f7847726f75702e72617a6f72"></a>

### File: beauo/Components/Settings/CheckboxGroup.razor

Lines: 1-54

```text
﻿@namespace Beauo.Components.Settings

@typeparam TValue where TValue : notnull

<Fieldset Label="@Label" IsDisabled="@IsDisabled">
	<Column>
		@foreach (var option in Options)
		{
			var currentOption = option;

			<Checkbox Value="@Values.Contains(currentOption)"
					  ValueChanged="@(value => ToggleOption(currentOption, value))"
					  IsDisabled="@(IsDisabled || (IsOptionDisabled?.Invoke(currentOption) ?? false))">
				@if (ChildContent != null)
				{
					@ChildContent(option)
				}
				else
				{
					@option.ToString()
				}
			</Checkbox>
		}
	</Column>
</Fieldset>

@code {
	[Parameter, EditorRequired] public HashSet<TValue> Values { get; set; }
	[Parameter, EditorRequired] public EventCallback<HashSet<TValue>> ValuesChanged { get; set; }

	[Parameter, EditorRequired] public string Label { get; set; }
	[Parameter, EditorRequired] public HashSet<TValue> Options { get; set; }

	[Parameter] public bool IsDisabled { get; set; }
	[Parameter] public Func<TValue, bool>? IsOptionDisabled { get; set; }

	[Parameter] public RenderFragment<TValue>? ChildContent { get; set; }

	private async Task ToggleOption(TValue option, bool selected)
	{
		var newValues = new HashSet<TValue>(Values);

		if (selected)
		{
			newValues.Add(option);
		}
		else
		{
			newValues.Remove(option);
		}

		await ValuesChanged.InvokeAsync(newValues);
	}
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f4669656c642e72617a6f72"></a>

### File: beauo/Components/Settings/Field.razor

Lines: 1-15

```text
﻿@namespace Beauo.Components.Internal

<label>
	<Row Align=AlignItemsClass.Center Reverse="InputFirst">
		@Label
		@ChildContent
	</Row>
</label>


@code {
	[Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }
	[Parameter, EditorRequired] public RenderFragment Label { get; set; }
	[Parameter] public bool InputFirst { get; set; } = false;
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f4669656c642e72617a6f722e73637373"></a>

### File: beauo/Components/Settings/Field.razor.scss

Lines: 1-6

```text
label {
    &:has(:disabled) {
        cursor: not-allowed;
        opacity: 0.6;
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f4669656c647365742e72617a6f72"></a>

### File: beauo/Components/Settings/Fieldset.razor

Lines: 1-14

```text
﻿@namespace Beauo.Components.Settings

<fieldset disabled="@IsDisabled">
	<legend>@Label</legend>

	@ChildContent
</fieldset>

@code {
	[Parameter, EditorRequired] public string Label { get; set; }
	[Parameter] public bool IsDisabled { get; set; }

	[Parameter, EditorRequired] public RenderFragment ChildContent { get; set; }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f4669656c647365742e72617a6f722e73637373"></a>

### File: beauo/Components/Settings/Fieldset.razor.scss

Lines: 1-16

```text
fieldset {
    border: 1px solid #e5e7eb;
    border-radius: 8px;
    padding: var(--size-12x) var(--size-16x);
    margin: 0;

    legend {
        font-weight: 500;
        padding: 0 0.5rem;
        color: #374151;
    }

    &:disabled {
        opacity: 0.6;
    }
}

```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f496e7075742e72617a6f72"></a>

### File: beauo/Components/Settings/Input.razor

Lines: 1-22

```text
﻿@namespace Beauo.Components.Settings

@using Beauo.Components.Internal

<Field Label="@ChildContent">
	<input type="text"
		   id="@_id"
		   @bind="@Value"
		   @bind:after="@(() => ValueChanged.InvokeAsync(Value))"
		disabled="@IsDisabled" />
</Field>

@code {
	[Parameter, EditorRequired] public string Value { get; set; }
	[Parameter, EditorRequired] public EventCallback<string> ValueChanged { get; set; }

	[Parameter] public bool IsDisabled { get; set; }

	[Parameter] public RenderFragment? ChildContent { get; set; }
	
	private readonly string _id = Guid.NewGuid().ToString("N");
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f496e7075742e72617a6f722e73637373"></a>

### File: beauo/Components/Settings/Input.razor.scss

Lines: 1-19

```text
input[type="text"] {
    padding: var(--size-4x) var(--size-12x);
    color: #111827;
    background-color: #fff;
    border: 1px solid #d1d5db;
    border-radius: 4px;
    outline: none;
    transition: border-color 0.15s ease, box-shadow 0.15s ease;

    &:focus {
        border-color: #111827;
        box-shadow: 0 0 0 2px rgba(17, 24, 39, 0.1);
    }

    &:disabled {
        background-color: #f3f4f6;
        cursor: not-allowed;
    }
}

```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f526164696f47726f75702e72617a6f72"></a>

### File: beauo/Components/Settings/RadioGroup.razor

Lines: 1-42

```text
﻿@namespace Beauo.Components.Settings

@typeparam TValue

<Fieldset Label="@Label" IsDisabled="@IsDisabled">
	<Column>
		@foreach (var option in Options)
		{
			<Field InputFirst>
				<ChildContent>
					<input type="radio"
						   disabled="@IsOptionDisabled(option)"
						   checked="@(EqualityComparer<TValue>.Default.Equals(Value, option))"
						   @onchange="() => ValueChanged.InvokeAsync(option)" />
				</ChildContent>
				<Label>
					@if (ChildContent != null)
					{
						@ChildContent(option)
					}
					else
					{
						@(option?.ToString() ?? "null")
					}
				</Label>
			</Field>
		}
	</Column>
</Fieldset>

	@code {
	[Parameter, EditorRequired] public TValue Value { get; set; }
	[Parameter, EditorRequired] public EventCallback<TValue> ValueChanged { get; set; }

	[Parameter, EditorRequired] public string Label { get; set; }
	[Parameter, EditorRequired] public HashSet<TValue> Options { get; set; } = [];

	[Parameter] public bool IsDisabled { get; set; }
	[Parameter] public Func<TValue, bool> IsOptionDisabled { get; set; } = _ => false;

	[Parameter]	public RenderFragment<TValue>? ChildContent { get; set; }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f526164696f47726f75702e72617a6f722e73637373"></a>

### File: beauo/Components/Settings/RadioGroup.razor.scss

Lines: 1-11

```text
input[type="radio"] {
    width: 1.125rem;
    height: 1.125rem;
    margin: 0;
    cursor: pointer;
    accent-color: #111827;

    &:disabled {
        cursor: not-allowed;
    }
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f53656c6563742e72617a6f72"></a>

### File: beauo/Components/Settings/Select.razor

Lines: 1-44

```text
﻿@namespace Beauo.Components.Settings

@typeparam TValue where TValue : notnull

<Field>
	<ChildContent>
		<select id="@_id"
				@bind="@Value"
				@bind:after="@(() => ValueChanged.InvokeAsync(Value))"
				disabled="@IsDisabled">
			@foreach (var option in Options)
			{
				<option value="@option">
					@if (ChildContent != null)
					{
						@ChildContent(option)
					}
					else
					{
						@option.ToString()
					}
				</option>
			}
		</select>
	</ChildContent>

	<Label>
		@Label
	</Label>
</Field>

@code {
	[Parameter, EditorRequired] public TValue Value { get; set; }
	[Parameter, EditorRequired] public EventCallback<TValue> ValueChanged { get; set; }

	[Parameter, EditorRequired] public string Label { get; set; }
	[Parameter, EditorRequired] public IEnumerable<TValue> Options { get; set; }

	[Parameter] public bool IsDisabled { get; set; }

	[Parameter] public RenderFragment<TValue>? ChildContent { get; set; }

	private readonly string _id = Guid.NewGuid().ToString("N");
}
```

<a id="source-626561756f2f436f6d706f6e656e74732f53657474696e67732f53656c6563742e72617a6f722e73637373"></a>

### File: beauo/Components/Settings/Select.razor.scss

Lines: 1-20

```text
select {
    padding: var(--size-4x) var(--size-12x);
    font-size: 1rem;
    color: #111827;
    background-color: #fff;
    border: 1px solid #d1d5db;
    border-radius: 4px;
    outline: none;
    transition: border-color 0.15s ease, box-shadow 0.15s ease;

    &:focus {
        border-color: #111827;
        box-shadow: 0 0 0 2px rgba(17, 24, 39, 0.1);
    }

    &:disabled {
        background-color: #f3f4f6;
        cursor: not-allowed;
    }
}

```

<a id="source-626561756f2f476c6f62616c496d706f7274732e6373"></a>

### File: beauo/GlobalImports.cs

Lines: 1-1

```text
﻿
```

<a id="source-626561756f2f5072696d6974697665732f436f646552656769737472792e6373"></a>

### File: beauo/Primitives/CodeRegistry.cs

Lines: 1-41

```text
﻿namespace Beauo.Primitives;

public sealed class CodeRegistry<T> where T : class, ICodeDisplayable
{
    private readonly Dictionary<string, T> _items;

    public CodeRegistry(IEnumerable<T> items)
    {
        _items = new Dictionary<string, T>(StringComparer.OrdinalIgnoreCase);
        foreach (T item in items)
        {
            if (!_items.TryAdd(item.Code, item))
            {
                throw new InvalidOperationException(
                    $"Duplicate {typeof(T).Name} code '{item.Code}'.");
            }
        }
    }

    public IReadOnlyCollection<T> All => _items.Values;

    public bool Contains(string? code)
        => !string.IsNullOrWhiteSpace(code) && _items.ContainsKey(code.Trim());

    public bool TryGet(string? code, out T item)
    {
        if (!string.IsNullOrWhiteSpace(code) && _items.TryGetValue(code.Trim(), out T? match))
        {
            item = match;
            return true;
        }

        item = null!;
        return false;
    }

    public T Get(string code)
        => TryGet(code, out T? item)
            ? item
            : throw new KeyNotFoundException($"Unknown {typeof(T).Name} code '{code}'.");
}
```

<a id="source-626561756f2f5072696d6974697665732f536d617274456e756d2e6373"></a>

### File: beauo/Primitives/SmartEnum.cs

Lines: 1-89

```text
﻿using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Beauo.Primitives;

public interface ICodeDisplayable
{
    string Code { get; }
    string DisplayText { get; }
}

public abstract class SmartEnum<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] TSelf>
    : ICodeDisplayable, IEquatable<TSelf>
    where TSelf : SmartEnum<TSelf>
{
    private static readonly Lazy<FrozenDictionary<string, TSelf>> ByCode = new(BuildLookup);

    protected SmartEnum(string code, string displayText)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayText);

        Code = code.Trim();
        DisplayText = displayText;
    }

    public string Code { get; }
    public string DisplayText { get; }

    public static IReadOnlyCollection<TSelf> All => ByCode.Value.Values;

    public static bool TryFromCode(string? code, [NotNullWhen(true)] out TSelf? value)
    {
        if (!string.IsNullOrWhiteSpace(code) && ByCode.Value.TryGetValue(code.Trim(), out TSelf? match))
        {
            value = match;
            return true;
        }

        value = null;
        return false;
    }

    public static TSelf FromCode(string code)
        => TryFromCode(code, out TSelf? value)
            ? value
            : throw new ArgumentException($"Unknown {typeof(TSelf).Name} code '{code}'.", nameof(code));

    public bool Equals(TSelf? other)
        => other is not null && string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => obj is TSelf other && Equals(other);

    public override int GetHashCode()
        => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

    public override string ToString() => DisplayText;

    public static bool operator ==(SmartEnum<TSelf>? left, SmartEnum<TSelf>? right) => Equals(left, right);

    public static bool operator !=(SmartEnum<TSelf>? left, SmartEnum<TSelf>? right) => !Equals(left, right);

    private static FrozenDictionary<string, TSelf> BuildLookup()
    {
        RuntimeHelpers.RunClassConstructor(typeof(TSelf).TypeHandle);

        var lookup = new Dictionary<string, TSelf>(StringComparer.OrdinalIgnoreCase);
        FieldInfo[] fields = typeof(TSelf).GetFields(
            BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);

        foreach (FieldInfo field in fields)
        {
            if (field.GetValue(null) is not TSelf instance)
            {
                continue;
            }

            if (!lookup.TryAdd(instance.Code, instance))
            {
                throw new InvalidOperationException(
                    $"Duplicate {typeof(TSelf).Name} code '{instance.Code}'.");
            }
        }

        return lookup.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
    }
}
```

<a id="source-626561756f2f52616e646f6d2f4952616e646f6d536f757263652e6373"></a>

### File: beauo/Random/IRandomSource.cs

Lines: 1-8

```text
﻿namespace Beauo.Random;

public interface IRandomSource
{
    int NextInt(int minInclusive, int maxExclusive);

    double NextDouble();
}
```

<a id="source-626561756f2f52616e646f6d2f52616e646f6d536f75726365457874656e73696f6e732e6373"></a>

### File: beauo/Random/RandomSourceExtensions.cs

Lines: 1-20

```text
﻿namespace Beauo.Random;

public static class RandomSourceExtensions
{
    public static void Shuffle<T>(this IRandomSource rng, IList<T> items)
    {
        for (int i = items.Count - 1; i > 0; i--)
        {
            int j = rng.NextInt(0, i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }

    public static T PickOne<T>(this IRandomSource rng, IReadOnlyList<T> items)
    {
        return items.Count == 0
            ? throw new InvalidOperationException("Cannot pick from an empty collection.")
            : items[rng.NextInt(0, items.Count)];
    }
}
```

<a id="source-626561756f2f52616e646f6d2f53656564656452616e646f6d2e6373"></a>

### File: beauo/Random/SeededRandom.cs

Lines: 1-20

```text
﻿using Beauo.Random;

namespace Core.Shared.Beauo.Random;

public sealed class SeededRandom : IRandomSource
{
    private readonly System.Random _random;

    public SeededRandom(int? seed = null)
    {
        Seed = seed ?? System.Random.Shared.Next();
        _random = new System.Random(Seed);
    }

    public int Seed { get; }

    public int NextInt(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);

    public double NextDouble() => _random.NextDouble();
}
```

<a id="source-626561756f2f53657269616c697a6174696f6e2f536d617274456e756d4a736f6e436f6e766572746572466163746f72792e6373"></a>

### File: beauo/Serialization/SmartEnumJsonConverterFactory.cs

Lines: 1-58

```text
﻿using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Beauo.Primitives;

namespace Beauo.Serialization;

public sealed class SmartEnumJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) => FindSmartEnumRoot(typeToConvert) is not null;

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        Type enumRoot = FindSmartEnumRoot(typeToConvert)!;
        Type converterType = typeof(SmartEnumJsonConverter<>).MakeGenericType(enumRoot);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }

    private static Type? FindSmartEnumRoot(Type type)
    {
        Type? current = type;
        while (current is not null && current != typeof(object))
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(SmartEnum<>))
            {
                return current.GetGenericArguments()[0];
            }

            current = current.BaseType;
        }

        return null;
    }

    private sealed class SmartEnumJsonConverter<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] TEnum>
        : JsonConverter<TEnum>
        where TEnum : SmartEnum<TEnum>
    {
        public override bool CanConvert(Type typeToConvert)
            => typeof(TEnum).IsAssignableFrom(typeToConvert);

        public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException($"Expected string code for {typeof(TEnum).Name}.");
            }

            string? code = reader.GetString();
            return SmartEnum<TEnum>.TryFromCode(code, out TEnum? value)
                ? value
                : throw new JsonException($"Unknown {typeof(TEnum).Name} code '{code}'.");
        }

        public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
            => writer.WriteStringValue(value.Code);
    }
}
```

<a id="source-626561756f2f53746174652f4953746174654e6f7469666965722e6373"></a>

### File: beauo/State/IStateNotifier.cs

Lines: 1-6

```text
﻿namespace Beauo.State;

public interface IStateNotifier
{
    event Action? Changed;
}
```

<a id="source-626561756f2f53746174652f49537461746550657273697374656e63652e6373"></a>

### File: beauo/State/IStatePersistence.cs

Lines: 1-15

```text
﻿namespace Beauo.State;

public sealed record PersistedStorePayload<TState>(
    TState State,
    IReadOnlyList<LogEntry> Log,
    IReadOnlyList<TState> UndoHistory);

public interface IStatePersistence<TState>
{
    Task SaveAsync(string key, PersistedStorePayload<TState> payload, CancellationToken ct = default);

    Task<PersistedStorePayload<TState>?> LoadAsync(string key, CancellationToken ct = default);

    Task ClearAsync(string key, CancellationToken ct = default);
}
```

<a id="source-626561756f2f53746174652f4c6f67456e7472792e6373"></a>

### File: beauo/State/LogEntry.cs

Lines: 1-7

```text
﻿namespace Beauo.State;

public sealed record LogEntry(
    DateTimeOffset Timestamp,
    string Action,
    string Summary,
    bool IsUndo = false);
```

<a id="source-626561756f2f53746174652f4f627365727661626c6553746f72652e6373"></a>

### File: beauo/State/ObservableStore.cs

Lines: 1-72

```text
﻿namespace Beauo.State;

public abstract class ObservableStore<TState>(TState initialState) : IStateNotifier
    where TState : notnull
{
    private readonly Stack<TState> _undo = new();
    private readonly List<LogEntry> _log = [];

    public TState State { get; private set; } = initialState;
    public IReadOnlyList<LogEntry> Log => _log.AsReadOnly();
    public bool CanUndo => _undo.Count > 0;

    public event Action? Changed;

    public bool Undo()
    {
        if (_undo.Count == 0)
        {
            return false;
        }

        State = _undo.Pop();
        _log.Add(new LogEntry(DateTimeOffset.UtcNow, "Undo", "Reverted last action.", IsUndo: true));
        Changed?.Invoke();
        return true;
    }

    public PersistedStorePayload<TState> ExportSnapshot()
        => new(State, [.. _log], _undo.Reverse().ToList());

    public void ImportSnapshot(PersistedStorePayload<TState> payload)
    {
        _undo.Clear();
        foreach (TState entry in payload.UndoHistory)
        {
            _undo.Push(entry);
        }

        _log.Clear();
        _log.AddRange(payload.Log);
        State = payload.State;
        Changed?.Invoke();
    }

    protected void Commit(Func<TState, TState> transition, string action, string summary)
    {
        TState previous = State;
        TState next = transition(previous);
        if (EqualityComparer<TState>.Default.Equals(previous, next))
        {
            return;
        }

        _undo.Push(previous);
        State = next;
        _log.Add(new LogEntry(DateTimeOffset.UtcNow, action, summary));
        Changed?.Invoke();
    }

    protected void Reset(TState next, string action, string summary, bool clearLog = true)
    {
        _undo.Clear();
        if (clearLog)
        {
            _log.Clear();
        }

        State = next;
        _log.Add(new LogEntry(DateTimeOffset.UtcNow, action, summary));
        Changed?.Invoke();
    }
}
```

<a id="source-626561756f2f53746174652f50656e64696e674974656d2e6373"></a>

### File: beauo/State/PendingItem.cs

Lines: 1-6

```text
﻿namespace Beauo.State;

public sealed record PendingItem<TKey, TItem>(
    Guid InstanceId,
    TKey SourceKey,
    TItem Item);
```

<a id="source-626561756f2f5374796c65732f626173652e73637373"></a>

### File: beauo/Styles/base.scss

Lines: 1-24

```text
@import url('https://fonts.cdnfonts.com/css/sf-pro-display');

:root {
    interpolate-size: allow-keywords;
}

html {
    font-size: clamp(16px, 2vw, 18px);
}

*,
*::before,
*::after {
    box-sizing: border-box;
    margin: 0;
    color: inherit;
}

body {
    background: rgba(var(--rgb-main-bg), 1);
    font-family: 'SF Pro Display', sans-serif;
    line-height: 1.5;
    color: rgba(var(--rgb-main-fg), 1);
}
```

<a id="source-626561756f2f5374796c65732f636f6c6f72732e73637373"></a>

### File: beauo/Styles/colors.scss

Lines: 1-36

```text
@use "sass:list";
@use "sass:map";

$colors: ( "black": (0, 0, 0), "white": (252, 254, 255), "dark": (31, 41, 55), "light": (243, 244, 246), "grey-light": (200, 200, 200), "grey": (107, 114, 128), "grey-dark": (31, 41, 55), "red-light": (220, 38, 38), "red": (184, 32, 45), "red-dark": (153, 27, 27), "orange-light": (253, 186, 116), "orange": (234, 88, 12), "orange-dark": (194, 65, 12), "yellow-light": (253, 230, 138), "yellow": (245, 158, 11), "yellow-dark": (161, 98, 7), "green-light": (188, 255, 213), "green": (22, 163, 74), "green-dark": (21, 128, 61), "cyan-light": (207, 250, 254), "cyan": (6, 182, 212), "cyan-dark": (14, 116, 144), "blue-light": (163, 198, 255), "blue": (59, 130, 246), "blue-dark": (29, 78, 216), "purple-light": (233, 213, 255), "purple": (147, 51, 234), "purple-dark": (107, 33, 168), "pink-light": (251, 207, 232), "pink": (236, 72, 153), "pink-dark": (157, 23, 77) );

$semantic-light: ( "main-bg": map.get($colors, "white"), "main-fg": map.get($colors, "dark"), "alt-bg": map.get($colors, "dark"), "alt-fg": map.get($colors, "white"), );

$semantic-dark: ( "main-bg": map.get($colors, "dark"), "main-fg": map.get($colors, "white"), "alt-bg": map.get($colors, "white"), "alt-fg": map.get($colors, "dark"), );

$all-colors: map.merge($colors, $semantic-light);

:root {
    @each $name, $rgb in $colors {
        --rgb-#{$name}: #{list.nth($rgb, 1)}, #{list.nth($rgb, 2)}, #{list.nth($rgb, 3)};
    }

    @each $name, $rgb in $semantic-light {
        --rgb-#{$name}: #{list.nth($rgb, 1)}, #{list.nth($rgb, 2)}, #{list.nth($rgb, 3)};
    }
}

[data-theme="dark"] {
    @each $name, $rgb in $semantic-dark {
        --rgb-#{$name}: #{list.nth($rgb, 1)}, #{list.nth($rgb, 2)}, #{list.nth($rgb, 3)};
    }
}

@each $name, $rgb in $all-colors {
    .bg-color-#{$name} {
        background-color: rgb(var(--rgb-#{$name}));
    }

    .fg-color-#{$name} {
        color: rgb(var(--rgb-#{$name}));
    }
}
```

<a id="source-626561756f2f5374796c65732f636f6d6d6f6e2e73637373"></a>

### File: beauo/Styles/common.scss

Lines: 1-99

```text
@use "sass:list";

:root {
    interpolate-size: allow-keywords;

    @each $name, $value in ( 2x: (2px, calc(0.1vw + 1.08px), 3px), 4x: (4px, calc(0.2vw + 2.16px), 6px), 8x: (8px, calc(0.25vw + 7.2px), 12px), 12x: (12px, calc(0.375vw + 10.8px), 18px), 16x: (16px, calc(0.5vw + 14.4px), 24px), 24x: (24px, calc(0.75vw + 21.6px), 36px), 32x: (32px, calc(1vw + 28.8px), 48px), 48x: (48px, calc(1.5vw + 43.2px), 72px), 64x: (64px, calc(2vw + 57.6px), 96px), 80x: (80px, calc(2.5vw + 72px), 120px), 96x: (96px, calc(3vw + 86.4px), 144px), 128x: (128px, calc(4vw + 115.2px), 192px) ) {
        --size-#{$name}: clamp(#{list.nth($value, 1)}, #{list.nth($value, 2)}, #{list.nth($value, 3)});
    }
}

$sizes: ( 2x: var(--size-2x), 4x: var(--size-4x), 8x: var(--size-8x), 12x: var(--size-12x), 16x: var(--size-16x), 24x: var(--size-24x), 32x: var(--size-32x), 48x: var(--size-48x), 64x: var(--size-64x), 80x: var(--size-80x), 96x: var(--size-96x), 128x: var(--size-128x) );

@mixin spacing($prefix, $property, $name, $value) {
    .#{$prefix}-#{$name} {
        #{$property}: $value;
    }
}

@mixin axis-spacing($prefix, $property, $axis, $name, $value) {
    .#{$prefix}#{$axis}-#{$name} {
        @if $axis == x {
            #{$property}-left: $value;
            #{$property}-right: $value;
        }
        @else {
            #{$property}-top: $value;
            #{$property}-bottom: $value;
        }
    }
}

@each $name, $value in $sizes {
    // Margin
    @include spacing(m, margin, $name, $value);

    .mt-#{$name} {
        margin-top: $value;
    }

    .mr-#{$name} {
        margin-right: $value;
    }

    .mb-#{$name} {
        margin-bottom: $value;
    }

    .ml-#{$name} {
        margin-left: $value;
    }

    @include axis-spacing(m, margin, x, $name, $value);
    @include axis-spacing(m, margin, y, $name, $value);

    // Padding
    @include spacing(p, padding, $name, $value);

    .pt-#{$name} {
        padding-top: $value;
    }

    .pr-#{$name} {
        padding-right: $value;
    }

    .pb-#{$name} {
        padding-bottom: $value;
    }

    .pl-#{$name} {
        padding-left: $value;
    }

    @include axis-spacing(p, padding, x, $name, $value);
    @include axis-spacing(p, padding, y, $name, $value);

    // Other sizing
    .height-#{$name} {
        height: $value;
    }

    .gap-#{$name} {
        gap: $value;
    }
}

// Alignment
@each $name, $value in (center: center, start: flex-start, end: flex-end, stretch: stretch) {
    .align-#{$name} {
        align-items: $value;
    }
}

// Justification
@each $name, $value in (center: center, start: flex-start, end: flex-end, around: space-around, between: space-between, evenly: space-evenly) {
    .justify-#{$name} {
        justify-content: $value;
    }
}
```

<a id="source-626561756f2f5374796c65732f6c6f61642e73637373"></a>

### File: beauo/Styles/load.scss

Lines: 1-3

```text
@import "base.css";
@import "colors.css";
@import "common.css";

```

<a id="source-626561756f2f54797065732f436f6e74656e74732f5368617065436f6e74656e742e6373"></a>

### File: beauo/Types/Contents/ShapeContent.cs

Lines: 1-5

```text
﻿using Beauo.Types.Style.Variables;

namespace Beauo.Types.Contents;

public record ShapeContent(BgColorVar Color, string Text);
```

<a id="source-626561756f2f54797065732f5374796c652f426173652f437373436c6173732e6373"></a>

### File: beauo/Types/Style/Base/CssClass.cs

Lines: 1-8

```text
﻿namespace Beauo.Types.Style.Base;

public abstract class CssClass(string className) : Enumeration(className)
{
    private readonly string _name = className;

    public override string ToString() => _name;
}
```

<a id="source-626561756f2f54797065732f5374796c652f426173652f437373436f6c6f722e6373"></a>

### File: beauo/Types/Style/Base/CssColor.cs

Lines: 1-6

```text
﻿namespace Beauo.Types.Style.Base;

public abstract class CssColor(string name) : CssVariable(name, "rgb")
{
    public string AsRgbValue(int a = 1) => $"rgba({AsValue}, {a})";
}
```

<a id="source-626561756f2f54797065732f5374796c652f426173652f43737350726f70657274792e6373"></a>

### File: beauo/Types/Style/Base/CssProperty.cs

Lines: 1-16

```text
﻿namespace Beauo.Types.Style.Base;

public sealed class CssProperty : Enumeration
{
    private readonly string _name;

    public override string ToString() => _name;

    public static readonly CssProperty GridTemplateColumns = new("grid-template-columns");
    public static readonly CssProperty Width = new("width");
    public static readonly CssProperty Height = new("height");
    public static readonly CssProperty BackgroundColor = new("background-color");
    public static readonly CssProperty Color = new("color");

    private CssProperty(string name) : base(name) => _name = name;
}
```

<a id="source-626561756f2f54797065732f5374796c652f426173652f4373735661726961626c652e6373"></a>

### File: beauo/Types/Style/Base/CssVariable.cs

Lines: 1-7

```text
﻿namespace Beauo.Types.Style.Base;

public abstract class CssVariable(string value, string prefix) : Enumeration(value)
{
    public string AsValue { get; } = $"var(--{prefix}-{value})";
    public virtual string AsClass { get; } = $"{prefix}-{value}";
}
```

<a id="source-626561756f2f54797065732f5374796c652f426173652f456e756d65726174696f6e2e6373"></a>

### File: beauo/Types/Style/Base/Enumeration.cs

Lines: 1-18

```text
using System.Reflection;

namespace Beauo.Types.Style.Base;

public abstract class Enumeration(string displayText)
{
    public string DisplayText { get; } = displayText;

    public override string ToString() => DisplayText;

    public static IEnumerable<T> GetAll<T>() where T : Enumeration
    {
        Type type = typeof(T);
        return [.. type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(f => type.IsAssignableFrom(f.FieldType))
            .Select(f => (T)f.GetValue(null)!)];
    }
}
```

<a id="source-626561756f2f54797065732f5374796c652f436c61737365732f416c69676e4974656d73436c6173732e6373"></a>

### File: beauo/Types/Style/Classes/AlignItemsClass.cs

Lines: 1-15

```text
﻿using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Classes;

public sealed class AlignItemsClass : CssClass
{
    public static readonly AlignItemsClass Center = new("align-center");
    public static readonly AlignItemsClass Start = new("align-start");
    public static readonly AlignItemsClass End = new("align-end");
    public static readonly AlignItemsClass Stretch = new("align-stretch");

    private AlignItemsClass(string classname) : base(classname)
    {
    }
}
```

<a id="source-626561756f2f54797065732f5374796c652f436c61737365732f476170436c6173732e6373"></a>

### File: beauo/Types/Style/Classes/GapClass.cs

Lines: 1-17

```text
﻿using Beauo.Types.Style.Base;
using Beauo.Types.Style.Variables;

namespace Beauo.Types.Style.Classes;

public sealed class GapClass : CssClass
{
    public static readonly GapClass Tiny = new(SizeVar.Size4);
    public static readonly GapClass Small = new(SizeVar.Size8);
    public static readonly GapClass Medium = new(SizeVar.Size12);
    public static readonly GapClass Large = new(SizeVar.Size24);
    public static readonly GapClass Huge = new(SizeVar.Size48);

    private GapClass(SizeVar size) : base($"gap-{size}")
    {
    }
}
```

<a id="source-626561756f2f54797065732f5374796c652f436c61737365732f4a757374696679436f6e74656e74436c6173732e6373"></a>

### File: beauo/Types/Style/Classes/JustifyContentClass.cs

Lines: 1-17

```text
﻿using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Classes;

public sealed class JustifyContentClass : CssClass
{
    public static readonly JustifyContentClass Center = new("justify-center");
    public static readonly JustifyContentClass Start = new("justify-start");
    public static readonly JustifyContentClass End = new("justify-end");
    public static readonly JustifyContentClass SpaceAround = new("justify-around");
    public static readonly JustifyContentClass SpaceBetween = new("justify-between");
    public static readonly JustifyContentClass SpaceEvenly = new("justify-evenly");

    private JustifyContentClass(string classname) : base(classname)
    {
    }
}
```

<a id="source-626561756f2f54797065732f5374796c652f436c61737365732f5368617065436c6173732e6373"></a>

### File: beauo/Types/Style/Classes/ShapeClass.cs

Lines: 1-12

```text
﻿using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Classes;

public sealed class ShapeClass : CssClass
{
    public static readonly ShapeClass Tag = new("tag");

    private ShapeClass(string classname) : base(classname)
    {
    }
}
```

<a id="source-626561756f2f54797065732f5374796c652f436c61737365732f54657874416c69676e436c6173732e6373"></a>

### File: beauo/Types/Style/Classes/TextAlignClass.cs

Lines: 1-20

```text
﻿using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Classes;

public sealed class TextAlignClass : CssClass
{
    public static readonly TextAlignClass Inherit = new("text-align-inherit");

    public static readonly TextAlignClass Left = new("text-left");
    public static readonly TextAlignClass Center = new("text-center");
    public static readonly TextAlignClass Right = new("text-right");
    public static readonly TextAlignClass Justify = new("text-justify");

    public static readonly TextAlignClass Start = new("text-start");
    public static readonly TextAlignClass End = new("text-end");

    private TextAlignClass(string classname) : base(classname)
    {
    }
}
```

<a id="source-626561756f2f54797065732f5374796c652f436c61737365732f5465787453697a65436c6173732e6373"></a>

### File: beauo/Types/Style/Classes/TextSizeClass.cs

Lines: 1-18

```text
﻿using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Classes;

public sealed class TextSizeClass : CssClass
{
    public static readonly TextSizeClass Inherit = new("text-size-inherit");
    public static readonly TextSizeClass Tiny = new("text-tiny");
    public static readonly TextSizeClass Small = new("text-small");
    public static readonly TextSizeClass Medium = new("text-medium");
    public static readonly TextSizeClass Large = new("text-large");
    public static readonly TextSizeClass Huge = new("text-huge");
    public static readonly TextSizeClass Billboard = new("text-billboard");

    private TextSizeClass(string classname) : base(classname)
    {
    }
}
```

<a id="source-626561756f2f54797065732f5374796c652f4373735374796c654275696c6465722e6373"></a>

### File: beauo/Types/Style/CssStyleBuilder.cs

Lines: 1-26

```text
﻿using Beauo.Types.Style.Base;

namespace Beauo.Types.Style;

public sealed class CssStyleBuilder
{
    private readonly List<string> _styles = [];

    public CssStyleBuilder AddStyle(CssProperty property, CssVariable? value)
        => Add(property, value?.AsValue);

    public CssStyleBuilder AddStyle(CssProperty property, string? value)
        => Add(property, value);

    private CssStyleBuilder Add(CssProperty property, string? value)
    {
        if (value is not null)
        {
            _styles.Add($"{property}: {value};");
        }

        return this;
    }

    public override string ToString() => string.Join(" ", _styles);
}
```

<a id="source-626561756f2f54797065732f5374796c652f5661726961626c65732f4267436f6c6f725661722e6373"></a>

### File: beauo/Types/Style/Variables/BgColorVar.cs

Lines: 1-58

```text
﻿using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Variables;

public sealed class BgColorVar : CssColor
{
    public static readonly BgColorVar Main = new("main-bg", FgColorVar.Main);
    public static readonly BgColorVar Contrast = new("main-fg", FgColorVar.Contrast);
    public static readonly BgColorVar AltMain = new("alt-bg", FgColorVar.AltMain);
    public static readonly BgColorVar AltContrast = new("alt-fg", FgColorVar.AltContrast);

    public static readonly BgColorVar Black = new("black", FgColorVar.White);
    public static readonly BgColorVar Dark = new("dark", FgColorVar.White);
    public static readonly BgColorVar Light = new("light", FgColorVar.Dark);
    public static readonly BgColorVar White = new("white", FgColorVar.Black);

    public static readonly BgColorVar Grey = new("grey", FgColorVar.White);
    public static readonly BgColorVar GreyLight = new("grey-light", FgColorVar.Dark);
    public static readonly BgColorVar GreyDark = new("grey-dark", FgColorVar.White);

    public static readonly BgColorVar Red = new("red", FgColorVar.White);
    public static readonly BgColorVar RedLight = new("red-light", FgColorVar.Dark);
    public static readonly BgColorVar RedDark = new("red-dark", FgColorVar.White);

    public static readonly BgColorVar Orange = new("orange", FgColorVar.White);
    public static readonly BgColorVar OrangeLight = new("orange-light", FgColorVar.Dark);
    public static readonly BgColorVar OrangeDark = new("orange-dark", FgColorVar.White);

    public static readonly BgColorVar Yellow = new("yellow", FgColorVar.White);
    public static readonly BgColorVar YellowLight = new("yellow-light", FgColorVar.Dark);
    public static readonly BgColorVar YellowDark = new("yellow-dark", FgColorVar.White);

    public static readonly BgColorVar Green = new("green", FgColorVar.White);
    public static readonly BgColorVar GreenLight = new("green-light", FgColorVar.Dark);
    public static readonly BgColorVar GreenDark = new("green-dark", FgColorVar.White);

    public static readonly BgColorVar Cyan = new("cyan", FgColorVar.White);
    public static readonly BgColorVar CyanLight = new("cyan-light", FgColorVar.Dark);
    public static readonly BgColorVar CyanDark = new("cyan-dark", FgColorVar.White);

    public static readonly BgColorVar Blue = new("blue", FgColorVar.White);
    public static readonly BgColorVar BlueLight = new("blue-light", FgColorVar.Dark);
    public static readonly BgColorVar BlueDark = new("blue-dark", FgColorVar.White);

    public static readonly BgColorVar Purple = new("purple", FgColorVar.White);
    public static readonly BgColorVar PurpleLight = new("purple-light", FgColorVar.Dark);
    public static readonly BgColorVar PurpleDark = new("purple-dark", FgColorVar.White);

    public static readonly BgColorVar Pink = new("pink", FgColorVar.White);
    public static readonly BgColorVar PinkLight = new("pink-light", FgColorVar.Dark);
    public static readonly BgColorVar PinkDark = new("pink-dark", FgColorVar.White);

    public override string AsClass => $"bg-color-{this}";

    public FgColorVar Accent { get; }

    private BgColorVar(string type, FgColorVar accent) : base(type) => Accent = accent;
}
```

<a id="source-626561756f2f54797065732f5374796c652f5661726961626c65732f4667436f6c6f725661722e6373"></a>

### File: beauo/Types/Style/Variables/FgColorVar.cs

Lines: 1-60

```text
﻿using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Variables;

public sealed class FgColorVar : CssColor
{
    public static readonly FgColorVar Main = new("main-fg");
    public static readonly FgColorVar Contrast = new("main-bg");
    public static readonly FgColorVar AltMain = new("alt-fg");
    public static readonly FgColorVar AltContrast = new("alt-bg");

    public static readonly FgColorVar Black = new("black");
    public static readonly FgColorVar Dark = new("dark");
    public static readonly FgColorVar Light = new("light");
    public static readonly FgColorVar White = new("white");

    public static readonly FgColorVar Grey = new("grey");
    public static readonly FgColorVar GreyLight = new("grey-light");
    public static readonly FgColorVar GreyDark = new("grey-dark");

    public static readonly FgColorVar Red = new("red");
    public static readonly FgColorVar RedLight = new("red-light");
    public static readonly FgColorVar RedDark = new("red-dark");

    public static readonly FgColorVar Orange = new("orange");
    public static readonly FgColorVar OrangeLight = new("orange-light");
    public static readonly FgColorVar OrangeDark = new("orange-dark");

    public static readonly FgColorVar Yellow = new("yellow");
    public static readonly FgColorVar YellowLight = new("yellow-light");
    public static readonly FgColorVar YellowDark = new("yellow-dark");

    public static readonly FgColorVar Green = new("green");
    public static readonly FgColorVar GreenLight = new("green-light");
    public static readonly FgColorVar GreenDark = new("green-dark");

    public static readonly FgColorVar Cyan = new("cyan");
    public static readonly FgColorVar CyanLight = new("cyan-light");
    public static readonly FgColorVar CyanDark = new("cyan-dark");

    public static readonly FgColorVar Blue = new("blue");
    public static readonly FgColorVar BlueLight = new("blue-light");
    public static readonly FgColorVar BlueDark = new("blue-dark");

    public static readonly FgColorVar Purple = new("purple");
    public static readonly FgColorVar PurpleLight = new("purple-light");
    public static readonly FgColorVar PurpleDark = new("purple-dark");

    public static readonly FgColorVar Pink = new("pink");
    public static readonly FgColorVar PinkLight = new("pink-light");
    public static readonly FgColorVar PinkDark = new("pink-dark");

    public override string AsClass => $"fg-color-{this}";

    public string AsRGBA(int a = 1) => $"rgba({AsValue}, {a})";

    private FgColorVar(string type) : base(type)
    {
    }
}
```

<a id="source-626561756f2f54797065732f5374796c652f5661726961626c65732f53697a655661722e6373"></a>

### File: beauo/Types/Style/Variables/SizeVar.cs

Lines: 1-23

```text
﻿using Beauo.Types.Style.Base;

namespace Beauo.Types.Style.Variables;

public sealed class SizeVar : CssVariable
{
    public static readonly SizeVar Size2 = new("2x");
    public static readonly SizeVar Size4 = new("4x");
    public static readonly SizeVar Size8 = new("8x");
    public static readonly SizeVar Size12 = new("12x");
    public static readonly SizeVar Size16 = new("16x");
    public static readonly SizeVar Size24 = new("24x");
    public static readonly SizeVar Size32 = new("32x");
    public static readonly SizeVar Size48 = new("48x");
    public static readonly SizeVar Size64 = new("64x");
    public static readonly SizeVar Size80 = new("80x");
    public static readonly SizeVar Size96 = new("96x");
    public static readonly SizeVar Size128 = new("128x");

    private SizeVar(string type) : base(type, "size")
    {
    }
}
```

<a id="source-626561756f2f5f496d706f7274732e72617a6f72"></a>

### File: beauo/_Imports.razor

Lines: 1-6

```text
﻿@using Microsoft.AspNetCore.Components.Web;
@using Beauo.Components.Internal;
@using Beauo.Types;
@using Beauo.Types.Style.Base;
@using Beauo.Types.Style.Classes;
@using Beauo.Types.Style.Variables;

```

<a id="source-626561756f2f626561756f2e637370726f6a"></a>

### File: beauo/beauo.csproj

Lines: 1-40

```text
﻿<Project Sdk="Microsoft.NET.Sdk.Razor">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <AssemblyName>beauo</AssemblyName>
    <PackageId>beauo</PackageId>
    <RootNamespace>Beauo</RootNamespace>
    <Version>1.0.0</Version>
    <Authors>JHunter101</Authors>
    <RepositoryUrl>https://github.com/JHunter101/beauo</RepositoryUrl>
    <PackageLicenseExpression>MIT</PackageLicenseExpression>
  </PropertyGroup>

  <PropertyGroup>
   <PackageIcon>icon.png</PackageIcon>
   <PackageReadmeFile>README.md</PackageReadmeFile>
  </PropertyGroup>
  <ItemGroup>
   <None Include="../icon.png" Pack="true" PackagePath="\" />
   <None Include="README.md" Pack="true" PackagePath="\" />
  </ItemGroup>
	
  <ItemGroup>
    <SupportedPlatform Include="browser" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Components.Web" Version="10.0.10" />
    <PackageReference Include="AspNetCore.SassCompiler" Version="1.101.0" PrivateAssets="all" />
  </ItemGroup>

	<Target Name="BundleAdditionalCss" BeforeTargets="BundleScopedCssFiles" AfterTargets="_CollectAllScopedCssAssets">
		<ItemGroup>
			<_DiscoverdScopedCssFiles Include="css/load.css" />
		</ItemGroup>
	</Target>

</Project>

```

<a id="source-70797261676966792e79616d6c"></a>

### File: pyragify.yaml

Lines: 1-72

```text
repo_path: .
output_dir: ./docs/pyragify
graph:
  enabled: false
skip_dirs:
  - bin
  - obj
  - TestResults
  - BenchmarkDotNet.Artifacts
  - publish
  - .vs
  - .idea
  - .vscode
  - node_modules
  - wwwroot/lib
  - lib
  - .git
  - .github
  - docs/pyragify
skip_patterns:
  - "*.feature.cs"
  - "*.feature.vb"
  - "*.user"
  - "*.suo"
  - "*.userosscache"
  - "*.sln.docstates"
  - "*.csproj.user"
  - "*.cache"
  - "*.nupkg"
  - "*.snupkg"
  - "*.dll"
  - "*.exe"
  - "*.pdb"
  - "*.deps.json"
  - "*.runtimeconfig.json"
  - "*.Designer.cs"
  - "*.g.cs"
  - "*.g.i.cs"
  - "*.min.js"
  - "*.min.css"
  - "*.css.map"
  - "*.js.map"
  - "*.wasm"
  - "*.br"
  - "*.gz"
  - "*.ico"
  - "*.png"
  - "*.jpg"
  - "*.jpeg"
  - "*.gif"
  - "*.svg"
  - "*.webp"
  - "*.woff"
  - "*.woff2"
  - "*.ttf"
  - "*.eot"
  - "packages.lock.json"
  - "package-lock.json"
  - "yarn.lock"
  - "pnpm-lock.yaml"
  - "libman.json"
  - "*.trx"
  - "TestExecution.json"
  - "LivingDoc.html"
  - "coverage.*.xml"
  - "coverage.*.json"
  - "*.cobertura.xml"
  - "*.log"
  - "*.local.json"
  - "appsettings.Development.json"
  - ".env"
  - ".env.*"

```

