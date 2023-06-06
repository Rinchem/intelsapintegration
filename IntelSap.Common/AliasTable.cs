using ChemStarCommon.Exceptions;
using Microsoft.Extensions.Configuration;

namespace IntelSap.Common;

public class AliasTable
{
    private readonly IDictionary<string, string> _mapping;

    public AliasTable(IConfigurationSection mappingSection)
    {
        _mapping = mappingSection
            .GetChildren()
            .ToDictionary(
                x => x.Key.ToLower(),
                x => x.Value
            );
    }


    public string? GetAliasValueOrNull(string? rawValue)
    {
        if (rawValue == null) return null;
        var rawValueLower = rawValue.ToLower();
        if (_mapping.ContainsKey(rawValueLower)) return _mapping[rawValueLower];
        return null;
    }

    public string GetAliasValueOrDefault(string? rawValue, string defaultValue = "") =>
        GetAliasValueOrNull(rawValue) ?? defaultValue;

    public string? GetAliasValueOrRawValue(string? rawValue) => GetAliasValueOrNull(rawValue) ?? rawValue;

    public string? GetAliasValueOrException(string? rawValue) =>
        GetAliasValueOrNull(rawValue) ??
        throw new ChemStarTechnicalException($"No alias value was found for raw value {rawValue}");
}