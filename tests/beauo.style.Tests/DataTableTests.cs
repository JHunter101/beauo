using Beauo.Components.Data;

namespace beauo.style.Tests;

[TestClass]
public sealed class DataTableTests
{
    [TestMethod]
    public void ResetFiltersRestoresRowsWhenColumnFiltersHaveNoIntersection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Person[] people = [new("Ada", "Active"), new("Grace", "Away")];
        var component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.Searchable, true)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, "Header", "Name");
                builder.AddAttribute(2, "Field", (Func<Person, object?>)(person => person.Name));
                builder.CloseComponent();
                builder.OpenComponent<DataTableColumn<Person>>(3);
                builder.AddAttribute(4, "Header", "Status");
                builder.AddAttribute(5, "Field", (Func<Person, object?>)(person => person.Status));
                builder.CloseComponent();
            }));

        component.FindAll("th button[aria-haspopup]")[0].Click();
        component.Find("th input[type=search]").Input("Grace");
        component.Find("th .option-items input[type=checkbox]").Change(false);
        component.FindAll("th button[aria-haspopup]")[1].Click();
        component.FindAll("th input[type=search]")[1].Input("Active");
        component.FindAll("th .option-items input[type=checkbox]")[1].Change(false);

        StringAssert.Contains(component.Find("tbody").TextContent, "No matching rows");
        component.Find("tbody button").Click();
        CollectionAssert.AreEqual(new[] { "Ada", "Grace" },
            component.FindAll("tbody tr").Select(row => row.QuerySelector("td")!.TextContent.Trim()).ToArray());
    }

    [TestMethod]
    public void RowsAreStripedByDefault()
    {
        using var context = new BunitContext();
        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, new[] { new Person("Ada", "Active") }));

        Assert.AreEqual("true", component.Find(".data-table").GetAttribute("data-striped"));
        component.Render(parameters => parameters.Add(table => table.Striped, false));
        Assert.AreEqual("false", component.Find(".data-table").GetAttribute("data-striped"));
        component.Render(parameters => parameters.Add(table => table.Striped, true));
        Assert.AreEqual("true", component.Find(".data-table").GetAttribute("data-striped"));
    }

    [TestMethod]
    public void SearchableColumnHeadingsContainTheirSearchControls()
    {
        using var context = new BunitContext();
        Person[] people = [new("Ada", "Active")];

        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.Searchable, true)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.Field), (Person person) => person.Name);
                builder.AddAttribute(3, nameof(DataTableColumn<Person>.Sortable), true);
                builder.CloseComponent();
                builder.OpenComponent<DataTableColumn<Person>>(4);
                builder.AddAttribute(5, nameof(DataTableColumn<Person>.Header), "Status");
                builder.AddAttribute(6, nameof(DataTableColumn<Person>.Field), (Person person) => person.Status);
                builder.CloseComponent();
            }));

        var headings = component.FindAll("th .column-heading");
        Assert.AreEqual(2, headings.Count);
        Assert.AreEqual("Name", headings[0].QuerySelector(".sort-button")?.TextContent.Trim());
        Assert.AreEqual("Search rows: Name", headings[0].QuerySelector(".column-search button")?.GetAttribute("aria-label"));
        Assert.IsTrue(headings[1].TextContent.Contains("Status"));
        Assert.AreEqual("Search rows: Status", headings[1].QuerySelector(".column-search button")?.GetAttribute("aria-label"));
    }

    [TestMethod]
    public void RendersItemsAndCustomCellContent()
    {
        using var context = new BunitContext();
        Person[] people = new[]
        {
            new Person("Ada", "Active"),
            new Person("Grace", "Away")
        };

        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.SortSelector), (Person person) => person.Name);
                builder.CloseComponent();

                builder.OpenComponent<DataTableColumn<Person>>(3);
                builder.AddAttribute(4, nameof(DataTableColumn<Person>.Header), "Status");
                builder.AddAttribute(5, nameof(DataTableColumn<Person>.CellTemplate),
                    (RenderFragment<Person>)(person => cellBuilder => cellBuilder.AddContent(0, $"<{person.Status}>")));
                builder.CloseComponent();
            }));

        CollectionAssert.AreEqual(
            new[] { "Name", "Status" },
            component.FindAll("th").Select(header => header.TextContent.Trim()).ToArray());
        CollectionAssert.AreEqual(
            new[] { "Ada", "<Active>", "Grace", "<Away>" },
            component.FindAll("tbody td").Select(cell => cell.TextContent.Trim()).ToArray());
    }

    [TestMethod]
    public void FieldSelectorSupportsSortingAndDisplayWithoutSortSelector()
    {
        using var context = new BunitContext();
        Person[] people = new[]
        {
            new Person("Grace", "Away"),
            new Person("Ada", "Active")
        };

        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.Field), (Person person) => person.Name);
                builder.AddAttribute(3, nameof(DataTableColumn<Person>.Sortable), true);
                builder.CloseComponent();
            }));

        component.Find("th button").Click();

        CollectionAssert.AreEqual(
            new[] { "Ada", "Grace" },
            component.FindAll("tbody td").Select(cell => cell.TextContent.Trim()).ToArray());
    }

    [TestMethod]
    public void PropertyColumnInfersHeaderAndSortsValues()
    {
        using var context = new BunitContext();
        Person[] people = [new("Grace", "Away"), new("Ada", "Active")];
        DataTableSortState? sort = null;

        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.SortChanged, (DataTableSortState? value) => sort = value)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Property),
                    (System.Linq.Expressions.Expression<Func<Person, object?>>)(person => person.Name));
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.Sortable), true);
                builder.CloseComponent();
            }));

        Assert.AreEqual("Name", component.Find("th button").TextContent.Trim());
        component.Find("th button").Click();
        CollectionAssert.AreEqual(new[] { "Ada", "Grace" },
            component.FindAll("tbody td").Select(cell => cell.TextContent.Trim()).ToArray());
        Assert.AreEqual("Name", sort?.ColumnKey);
    }

    [TestMethod]
    public void DirectChildColumnSupportsValueTypePropertyAndExplicitHeader()
    {
        using var context = new BunitContext();
        Person[] people = [new("Grace", "Away"), new("Ada", "Active")];

        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Property),
                    (System.Linq.Expressions.Expression<Func<Person, object?>>)(person => person.Name.Length));
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.Header), "Length");
                builder.AddAttribute(3, nameof(DataTableColumn<Person>.Sortable), true);
                builder.CloseComponent();
            }));

        Assert.AreEqual("Length", component.Find("th button").TextContent.Trim());
        component.Find("th button").Click();
        CollectionAssert.AreEqual(new[] { "3", "5" },
            component.FindAll("tbody td").Select(cell => cell.TextContent.Trim()).ToArray());
    }

    [TestMethod]
    public void SortButtonRaisesControlledSortState()
    {
        using var context = new BunitContext();
        DataTableSortState? sort = null;
        Person[] people = new[] { new Person("Grace", "Away"), new Person("Ada", "Active") };

        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.SortChanged, (DataTableSortState? value) => sort = value)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.SortKey), "name");
                builder.AddAttribute(3, nameof(DataTableColumn<Person>.SortSelector), (Person person) => person.Name);
                builder.AddAttribute(4, nameof(DataTableColumn<Person>.Sortable), true);
                builder.CloseComponent();
            }));

        component.Find("th button").Click();

        Assert.IsNotNull(sort);
        Assert.AreEqual("name", sort.ColumnKey);
        Assert.AreEqual(DataTableSortDirection.Ascending, sort.Direction);
        Assert.AreEqual("ascending", component.Find("th").GetAttribute("aria-sort"));
    }

    [TestMethod]
    public void MultipleSelectionShowsMixedStateWhenSomeRowsAreSelected()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        BunitJSModuleInterop module = context.JSInterop.SetupModule("./_content/beauo.style/checkbox.js");
        module.Mode = JSRuntimeMode.Loose;
        IReadOnlyCollection<Person>? selected = null;
        Person[] people = [new("Ada", "Active"), new("Grace", "Away")];

        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.SelectionMode, DataTableSelectionMode.Multiple)
            .Add(table => table.SelectedItems, new[] { people[0] })
            .Add(table => table.SelectedItemsChanged, (IReadOnlyCollection<Person> value) => selected = value)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.CloseComponent();
            }));

        var selectAll = component.Find("thead input[type='checkbox']");
        Assert.AreEqual("mixed", selectAll.GetAttribute("aria-checked"));
        Assert.AreEqual(true, module.Invocations.Last(call => call.Identifier == "setIndeterminate").Arguments[1]);

        selectAll.Change(true);

        CollectionAssert.AreEqual(people, selected?.ToArray());
        Assert.IsTrue(selectAll.HasAttribute("checked"));
        Assert.IsNull(selectAll.GetAttribute("aria-checked"));
        Assert.AreEqual(false, module.Invocations.Last(call => call.Identifier == "setIndeterminate").Arguments[1]);
    }

    [TestMethod]
    public void MultipleSelectionAddsAndRemovesSelectedItems()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        BunitJSModuleInterop module = context.JSInterop.SetupModule("./_content/beauo.style/checkbox.js");
        module.Mode = JSRuntimeMode.Loose;
        IReadOnlyCollection<Person>? selected = null;
        Person[] people = new[] { new Person("Ada", "Active"), new Person("Grace", "Away") };

        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.SelectionMode, DataTableSelectionMode.Multiple)
            .Add(table => table.SelectedItems, System.Array.Empty<Person>())
            .Add(table => table.SelectedItemsChanged, (IReadOnlyCollection<Person> value) => selected = value)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.SortSelector), (Person person) => person.Name);
                builder.CloseComponent();
            }));

        component.FindAll("tbody input[type='checkbox']").First().Change(true);

        Assert.IsNotNull(selected);
        CollectionAssert.AreEqual(new[] { people[0] }, selected.ToArray());
    }

    [TestMethod]
    public void DefaultMessageIsRenderedWhenThereAreNoItems()
    {
        using var context = new BunitContext();
        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, System.Array.Empty<Person>())
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.CloseComponent();
            }));

        Assert.AreEqual("No data.", component.Find("tbody td").TextContent.Trim());
        Assert.AreEqual("1", component.Find("tbody td").GetAttribute("colspan"));
    }

    [TestMethod]
    public void SortIndicatorShowsCurrentDirectionAndResetsOtherColumns()
    {
        using var context = new BunitContext();
        Person[] people = [new("Grace", "Away"), new("Ada", "Active")];

        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.Field), (Person person) => person.Name);
                builder.AddAttribute(3, nameof(DataTableColumn<Person>.Sortable), true);
                builder.CloseComponent();
                builder.OpenComponent<DataTableColumn<Person>>(4);
                builder.AddAttribute(5, nameof(DataTableColumn<Person>.Header), "Status");
                builder.AddAttribute(6, nameof(DataTableColumn<Person>.Field), (Person person) => person.Status);
                builder.AddAttribute(7, nameof(DataTableColumn<Person>.Sortable), true);
                builder.CloseComponent();
            }));

        Assert.AreEqual(2, component.FindAll("th button").Count);
        Assert.AreEqual(2, component.FindAll("th button svg[aria-hidden=true]").Count);
        Assert.AreEqual("none", component.FindAll("[data-sort-indicator]")[0].GetAttribute("data-sort-indicator"));
        component.FindAll("th button")[0].Click();
        Assert.AreEqual("ascending", component.FindAll("[data-sort-indicator]")[0].GetAttribute("data-sort-indicator"));
        component.FindAll("th button")[0].Click();
        Assert.AreEqual("descending", component.FindAll("[data-sort-indicator]")[0].GetAttribute("data-sort-indicator"));
        component.FindAll("th button")[1].Click();
        Assert.AreEqual("none", component.FindAll("[data-sort-indicator]")[0].GetAttribute("data-sort-indicator"));
        Assert.AreEqual("ascending", component.FindAll("[data-sort-indicator]")[1].GetAttribute("data-sort-indicator"));
    }

    [TestMethod]
    public void SearchFiltersColumnsShowsResultsAndRestoresRowsWhenCleared()
    {
        using var context = new BunitContext();
        Person[] people = [new("Grace", "Away"), new("Ada", "Active"), new("Alan", "Active")];
        RenderFragment columns = builder =>
        {
            builder.OpenComponent<DataTableColumn<Person>>(0);
            builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
            builder.AddAttribute(2, nameof(DataTableColumn<Person>.Field), (Person person) => person.Name);
            builder.AddAttribute(3, nameof(DataTableColumn<Person>.Sortable), true);
            builder.CloseComponent();
            builder.OpenComponent<DataTableColumn<Person>>(4);
            builder.AddAttribute(5, nameof(DataTableColumn<Person>.Header), "Status");
            builder.AddAttribute(6, nameof(DataTableColumn<Person>.SortSelector), (Person person) => person.Status);
            builder.CloseComponent();
        };
        var component = context.Render(builder =>
        {
            builder.OpenComponent<DataTable<Person>>(0);
            builder.AddAttribute(1, "Items", people);
            builder.AddAttribute(2, "ChildContent", columns);
            builder.AddAttribute(3, "Searchable", true);
            builder.CloseComponent();
        });

        context.JSInterop.Mode = JSRuntimeMode.Loose;
        component.Find(".sort-button").Click();
        component.FindAll("th button[aria-haspopup]")[1].Click();
        component.Find("input[type=search]").Input("Away");
        component.Find("th .option-items input[type=checkbox]").Change(false);
        CollectionAssert.AreEqual(new[] { "Ada", "Alan" },
            component.FindAll("tbody tr").Select(row => row.QuerySelector("td")!.TextContent.Trim()).ToArray());
        StringAssert.Contains(component.Find("[role=status]").TextContent, "2");
        component.Find("input[type=search]").Input("Active");
        component.Find("th .option-items input[type=checkbox]").Change(false);
        Assert.AreEqual(3, component.FindAll("tbody tr").Count);
        component.Find("input[type=search]").Input("");
        component.Find("th .select-all input[type=checkbox]").Change(true);
        Assert.AreEqual(3, component.FindAll("tbody tr").Count);
    }

    [TestMethod]
    public void FilteredSelectAllPreservesHiddenSelection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.JSInterop.SetupModule("./_content/beauo.style/checkbox.js").Mode = JSRuntimeMode.Loose;
        Person[] people = [new("Ada", "Active"), new("Grace", "Away")];
        IReadOnlyCollection<Person>? selected = null;
        RenderFragment columns = builder =>
        {
            builder.OpenComponent<DataTableColumn<Person>>(0);
            builder.AddAttribute(1, nameof(DataTableColumn<Person>.Field), (Person person) => person.Name);
            builder.CloseComponent();
        };
        var component = context.Render(builder =>
        {
            builder.OpenComponent<DataTable<Person>>(0);
            builder.AddAttribute(1, "Items", people);
            builder.AddAttribute(2, "ChildContent", columns);
            builder.AddAttribute(3, "Searchable", true);
            builder.AddAttribute(4, "SelectionMode", DataTableSelectionMode.Multiple);
            builder.AddAttribute(5, "SelectedItems", new[] { people[1] });
            builder.AddAttribute(6, "SelectedItemsChanged", EventCallback.Factory.Create<IReadOnlyCollection<Person>>(this, value => selected = value));
            builder.CloseComponent();
        });

        component.Find("th button[aria-haspopup]").Click();
        component.Find("input[type=search]").Input("Grace");
        component.Find("th:not(.selection-column) .option-items input[type=checkbox]").Change(false);
        Assert.IsFalse(component.Find("thead .selection-column input[type=checkbox]").HasAttribute("checked"));
        component.Find("thead .selection-column input[type=checkbox]").Change(true);
        CollectionAssert.AreEquivalent(people, selected!.ToArray());
        component.Find("thead .selection-column input[type=checkbox]").Change(false);
        CollectionAssert.AreEquivalent(new[] { people[1] }, selected!.ToArray());
    }

    [TestMethod]
    public void SearchSelectorControlsSearchForCustomCells()
    {
        using var context = new BunitContext();
        Person[] people = [new("Ada", "Active"), new("Grace", "Away")];
        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.Searchable, true)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Field), (Person person) => person.Name);
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.SearchSelector),
                    (Func<Person, object?>)(person => person.Name == "Ada" ? "engineer" : null));
                builder.AddAttribute(3, nameof(DataTableColumn<Person>.CellTemplate),
                    (RenderFragment<Person>)(person => cell => cell.AddContent(0, person.Name)));
                builder.CloseComponent();
            }));

        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Assert.AreEqual("Search rows", component.Find("th button[aria-haspopup]").GetAttribute("aria-label"));
        component.Find("th button[aria-haspopup]").Click();
        component.Find("input[type=search]").Input("(Blank)");
        component.Find("th .option-items input[type=checkbox]").Change(false);
        Assert.AreEqual("Ada", component.Find("tbody td").TextContent.Trim());
        component.Find("input[type=search]").Input("ENGINEER");
        component.Find("th .option-items input[type=checkbox]").Change(false);
        Assert.AreEqual(2, component.FindAll("tbody tr").Count);
    }

    [TestMethod]
    public void ColumnSearchFiltersOnlyItsColumnAndCombinesActiveFilters()
    {
        using var context = new BunitContext();
        Person[] people = [new("Active", "Away"), new("Ada", "Active"), new("Alan", "Active")];
        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, "Header", "Name");
                builder.AddAttribute(2, "Field", (Func<Person, object?>)(person => person.Name));
                builder.AddAttribute(3, "Searchable", true);
                builder.CloseComponent();
                builder.OpenComponent<DataTableColumn<Person>>(4);
                builder.AddAttribute(5, "Header", "Status");
                builder.AddAttribute(6, "Field", (Func<Person, object?>)(person => person.Status));
                builder.AddAttribute(7, "Searchable", true);
                builder.CloseComponent();
            }));

        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Assert.AreEqual(2, component.FindAll("thead button[aria-haspopup]").Count);
        component.FindAll("thead button[aria-haspopup]")[0].Click();
        component.Find("thead input[type=search]").Input("Active");
        component.Find("thead .option-items input[type=checkbox]").Change(false);
        component.FindAll("thead button[aria-haspopup]")[1].Click();
        component.FindAll("thead input[type=search]")[1].Input("Away");
        component.FindAll("thead .option-items input[type=checkbox]")[1].Change(false);
        CollectionAssert.AreEqual(new[] { "Ada", "Alan" },
            component.FindAll("tbody tr").Select(row => row.QuerySelector("td")!.TextContent.Trim()).ToArray());
    }

    [TestMethod]
    public void ColumnSearchOverridesTableDefaultAndUsesDefaultLabel()
    {
        using var context = new BunitContext();
        Person[] people = [new("Ada", "Active"), new("Grace", "Away")];
        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.Searchable, true)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.Field), (Func<Person, object?>)(person => person.Name));
                builder.AddAttribute(3, nameof(DataTableColumn<Person>.Searchable), false);
                builder.CloseComponent();
                builder.OpenComponent<DataTableColumn<Person>>(4);
                builder.AddAttribute(5, nameof(DataTableColumn<Person>.Header), "Status");
                builder.AddAttribute(6, nameof(DataTableColumn<Person>.Field), (Func<Person, object?>)(person => person.Status));
                builder.CloseComponent();
            }));

        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Assert.AreEqual(1, component.FindAll("th button[aria-haspopup]").Count);
        Assert.AreEqual("Search rows: Status", component.Find("th button[aria-haspopup]").GetAttribute("aria-label"));
        component.Find("th button[aria-haspopup]").Click();
        component.Find("input[type=search]").Input("active");
        component.Find("th .option-items input[type=checkbox]").Change(false);
        Assert.AreEqual("Grace", component.Find("tbody tr td").TextContent.Trim());
    }

    [TestMethod]
    public void ChangingColumnSearchabilityUpdatesVisibleRows()
    {
        using var context = new BunitContext();
        bool searchable = true;
        Person[] people = [new("Ada", "Active"), new("Grace", "Away")];
        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.Field), (Func<Person, object?>)(person => person.Name));
                builder.AddAttribute(3, nameof(DataTableColumn<Person>.Searchable), searchable);
                builder.CloseComponent();
            }));

        context.JSInterop.Mode = JSRuntimeMode.Loose;
        component.Find("th button[aria-haspopup]").Click();
        component.Find("input[type=search]").Input("Grace");
        component.Find("th .option-items input[type=checkbox]").Change(false);
        Assert.AreEqual(1, component.FindAll("tbody tr").Count);
        searchable = false;
        component.Render();
        Assert.AreEqual(0, component.FindAll("th button[aria-haspopup]").Count);
        Assert.AreEqual(2, component.FindAll("tbody tr").Count);
    }

    [TestMethod]
    public void ColumnFilterSelectsDistinctValuesInsteadOfApplyingSearchText()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Person[] people = [new("Ada", "Active"), new("Alan", "Active"), new("Grace", "Away")];
        var component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Status");
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.Field), (Func<Person, object?>)(person => person.Status));
                builder.AddAttribute(3, nameof(DataTableColumn<Person>.Searchable), true);
                builder.CloseComponent();
            }));

        component.Find("th button[aria-haspopup]").Click();
        Assert.AreEqual(2, component.FindAll("th .option-items input[type=checkbox]").Count);
        component.Find("th input[type=search]").Input("Away");
        Assert.AreEqual(3, component.FindAll("tbody tr").Count);
        component.Find("th .option-items input[type=checkbox]").Change(false);
        Assert.AreEqual(2, component.FindAll("tbody tr").Count);
        component.Find("th .option-items input[type=checkbox]").Change(true);
        Assert.AreEqual(3, component.FindAll("tbody tr").Count);
    }

    [TestMethod]
    public void ColumnSelectAllOnlyRestoresMatchingValues()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Person[] people = [new("Ada", "Active"), new("Alan", "Away"), new("Grace", "Busy")];
        var component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Status");
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.Field), (Func<Person, object?>)(person => person.Status));
                builder.AddAttribute(3, nameof(DataTableColumn<Person>.Searchable), true);
                builder.CloseComponent();
            }));

        component.Find("th button[aria-haspopup]").Click();
        component.FindAll("th .option-items input[type=checkbox]")[0].Change(false);
        component.FindAll("th .option-items input[type=checkbox]")[1].Change(false);
        component.Find("th input[type=search]").Input("Active");
        component.Find("th .select-all input[type=checkbox]").Change(true);
        CollectionAssert.AreEquivalent(new[] { "Active", "Busy" },
            component.FindAll("tbody td").Select(cell => cell.TextContent.Trim()).ToArray());
    }

    [TestMethod]
    public void EmptyColumnSelectionLeavesOtherColumnFiltersActive()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Person[] people = [new("Ada", "Active"), new("Grace", "Away")];
        var component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.Searchable, true)
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.Field), (Func<Person, object?>)(person => person.Name));
                builder.CloseComponent();
                builder.OpenComponent<DataTableColumn<Person>>(3);
                builder.AddAttribute(4, nameof(DataTableColumn<Person>.Header), "Status");
                builder.AddAttribute(5, nameof(DataTableColumn<Person>.Field), (Func<Person, object?>)(person => person.Status));
                builder.CloseComponent();
            }));

        component.FindAll("th button[aria-haspopup]")[0].Click();
        component.Find("th .select-all input").Change(false);
        Assert.AreEqual(2, component.FindAll("tbody tr").Count);
        component.FindAll("th button[aria-haspopup]")[1].Click();
        component.FindAll("th .option-items input")[3].Change(false);
        Assert.AreEqual("Ada", component.Find("tbody tr td").TextContent.Trim());
    }

    [TestMethod]
    public void SearchFieldIsInsideClosedColumnDisclosure()
    {
        using var context = new BunitContext();
        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, new[] { new Person("Ada", "Active") })
            .Add(table => table.ChildContent, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.AddAttribute(2, nameof(DataTableColumn<Person>.Field), (Func<Person, object?>)(person => person.Name));
                builder.AddAttribute(3, nameof(DataTableColumn<Person>.Searchable), true);
                builder.CloseComponent();
            }));

        var disclosure = component.Find("th button[aria-haspopup]");
        Assert.AreEqual("false", disclosure.GetAttribute("aria-expanded"));
        Assert.AreEqual("Search rows: Name", disclosure.GetAttribute("aria-label"));
        Assert.AreEqual(0, component.FindAll("th input[type=search]").Count);
    }

    [TestMethod]
    public void SearchIsDisabledByDefault()
    {
        using var context = new BunitContext();
        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, new[] { new Person("Ada", "Active") }));

        Assert.AreEqual(0, component.FindAll("input[type=search]").Count);
    }

    private sealed record Person(string Name, string Status);
}