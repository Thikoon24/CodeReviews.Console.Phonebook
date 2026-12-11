using Spectre.Console;

namespace PhoneBook.Helpers;

public static class TableExtension
{
    public static Table ToSpectreTable<T>(this IEnumerable<T> items)
    {
        var table = new Table();
        var props = typeof(T).GetProperties().Where(prop => !prop.Name.Contains("Id", StringComparison.OrdinalIgnoreCase)).ToArray();

        foreach (var prop in props)
            table.AddColumn(prop.Name);

        foreach (var item in items)
        {
            var values = props.Select(prop => Markup.Escape(prop.GetValue(item)?.ToString() ?? "")).ToArray();

            table.AddRow(values);
        }

        return table;
    }
}
