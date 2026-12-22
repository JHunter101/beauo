namespace Beauo.Components.Data;

public enum DataTableSelectionMode
{
    None,
    Single,
    Multiple
}

public enum DataTableSortDirection
{
    None,
    Ascending,
    Descending
}

public sealed record DataTableSortState(string ColumnKey, DataTableSortDirection Direction);