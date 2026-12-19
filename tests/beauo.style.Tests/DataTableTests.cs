using Beauo.Components.Data;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace beauo.style.Tests;

[TestClass]
public sealed class DataTableTests
{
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
            .Add(table => table.Columns, builder =>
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
            .Add(table => table.Columns, builder =>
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
    public void SortButtonRaisesControlledSortState()
    {
        using var context = new BunitContext();
        DataTableSortState? sort = null;
        Person[] people = new[] { new Person("Grace", "Away"), new Person("Ada", "Active") };

        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.SortChanged, (DataTableSortState? value) => sort = value)
            .Add(table => table.Columns, builder =>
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
    public void MultipleSelectionAddsAndRemovesSelectedItems()
    {
        using var context = new BunitContext();
        IReadOnlyCollection<Person>? selected = null;
        Person[] people = new[] { new Person("Ada", "Active"), new Person("Grace", "Away") };

        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, people)
            .Add(table => table.SelectionMode, DataTableSelectionMode.Multiple)
            .Add(table => table.SelectedItems, System.Array.Empty<Person>())
            .Add(table => table.SelectedItemsChanged, (IReadOnlyCollection<Person> value) => selected = value)
            .Add(table => table.Columns, builder =>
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
    public void EmptyContentIsRenderedWhenThereAreNoItems()
    {
        using var context = new BunitContext();
        IRenderedComponent<DataTable<Person>> component = context.Render<DataTable<Person>>(parameters => parameters
            .Add(table => table.Items, System.Array.Empty<Person>())
            .Add(table => table.Columns, builder =>
            {
                builder.OpenComponent<DataTableColumn<Person>>(0);
                builder.AddAttribute(1, nameof(DataTableColumn<Person>.Header), "Name");
                builder.CloseComponent();
            })
            .Add(table => table.EmptyContent, builder => builder.AddContent(0, "No people found.")));

        Assert.AreEqual("No people found.", component.Find("tbody td").TextContent.Trim());
        Assert.AreEqual("1", component.Find("tbody td").GetAttribute("colspan"));
    }

    private sealed record Person(string Name, string Status);
}