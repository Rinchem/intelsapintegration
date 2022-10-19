using Microsoft.Extensions.Configuration;

namespace IntelSap.Common;

public static class AliasMapping
{
    /// <summary>
    /// Sends a value into this function and checks whether it matches one of the listed mappings.
    /// Depending on returnNull flag, if match is not found then either null or the original value is returned.
    /// </summary>
    /// <returns>Mapped value, default value, or original value. Depending on configuration.</returns>
    public static string? CheckTable(string? name, IConfigurationSection aliasTable,
        bool returnDefaultUponFailure, string defaultValue = "")
    {
        // Ignore case sensitivity.
        var comparisonType = StringComparison.OrdinalIgnoreCase;

        // Load dictionary mappings.
        var aliasNameMapping = Load(aliasTable);

        // Iterate through dictionary entry and check if field matches any listed mappings.
        foreach (var (key, value) in aliasNameMapping)
        {
            if (string.Compare(name, key, comparisonType) == 0)
            {
                return value;
            }
        }

        return returnDefaultUponFailure ? defaultValue : name;
    }

    /// <summary>
    /// Loads Alias Table located in AppSettings as an IConfigurationSection.
    /// </summary>
    /// <param name="aliasTable"></param>
    /// <returns></returns>
    public static IDictionary<string, string> Load(IConfigurationSection aliasTable)
    {
        return aliasTable.GetChildren().ToDictionary(x => x.Key, x => x.Value);
    }
}