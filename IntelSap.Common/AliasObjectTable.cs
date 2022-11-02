using ChemStarCommon.Exceptions;
using Microsoft.Extensions.Configuration;

namespace IntelSap.Common;

public class AliasObjectTable<T>
{
    private readonly IDictionary<string, T> _mapping;

    /// <summary>
    ///     Use this constructor to build an AliasObjectTable from an IConfiguration section.
    ///     The appsetting property names will be used as keys and the complex alias objects
    ///     will be built by calling the passed in constructObject function with the relevant
    ///     section.
    /// </summary>
    /// <param name="mappingSection"></param>
    /// <param name="constructObject"></param>
    /// <exception cref="ChemStarTechnicalException"></exception>
    public AliasObjectTable(IConfigurationSection mappingSection, Func<IConfigurationSection, T> constructObject)
    {
        _mapping = mappingSection
            .GetChildren()
            .ToDictionary(
                x => x.Key.ToLower(),
                constructObject
            );
    }


    /// <summary>
    ///     This will return the alias object corresponding to the provided key if one exists.
    ///     Otherwise, this will return null.
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public List<string> GetKeys() => _mapping.Keys.ToList();

    /// <summary>
    ///     This will return the alias object corresponding to the provided key if one exists.
    ///     Otherwise, this will return null.
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public T? GetAliasObjectOrNull(string? key)
    {
        if (key == null) return default;
        var rawValueLower = key.ToLower();
        if (_mapping.ContainsKey(rawValueLower)) return _mapping[rawValueLower];
        return default;
    }

    /// <summary>
    ///     This will return the alias object corresponding to the provided key if one exists.
    ///     Otherwise, this will return the default object that is provided.
    /// </summary>
    /// <param name="rawValue"></param>
    /// <param name="defaultObject"></param>
    /// <returns></returns>
    public T GetAliasObjectOrDefaultObject(string? rawValue, T defaultObject) =>
        GetAliasObjectOrNull(rawValue) ?? defaultObject;

    /// <summary>
    ///     This will return the alias object corresponding to the provided key if one exists.
    ///     Otherwise, a ChemStarTechnicalException will be thrown indicating that the value couldn't be found.
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public T GetAliasObjectOrException(string? rawValue) =>
        GetAliasObjectOrNull(rawValue) ??
        throw new ChemStarTechnicalException($"No alias value was found for raw value {rawValue}");
}