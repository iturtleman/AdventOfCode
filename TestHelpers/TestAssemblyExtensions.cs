using System.Diagnostics;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;

namespace AdventOfCode.TestHelpers;

public static class TestAssemblyExtensions
{
    /// <summary>
    /// returns a JObject from an embeddd file
    /// </summary>
    /// <param name="assembly">source</param>
    /// <param name="file">relative path to file e.g. testdata configs config.json</param>
    /// <typeparam name="T">type</typeparam>
    /// <returns>JObject</returns>
    public static T GetManifestResourceJson<T>(this Assembly assembly, params string[] file)
        => assembly.GetManifestResourceBase<T>(null, file);

    /// <summary>
    /// returns a JObject from an embeddd file
    /// </summary>
    /// <param name="assembly">source</param>
    /// <param name="jsonSerializerSettings">optional settings</param>
    /// <param name="file">relative path to file e.g. testdata configs config.json</param>
    /// <typeparam name="T">type</typeparam>
    /// <returns>JObject</returns>
    public static T GetManifestResourceJson<T>(this Assembly assembly, JsonSerializerSettings jsonSerializerSettings, params string[] file)
        => GetManifestResourceBase<T>(assembly, jsonSerializerSettings, file);

    private static T GetManifestResourceBase<T>(this Assembly assembly, JsonSerializerSettings? jsonSerializerSettings, params string[] file)
    {
        try
        {
            using var stream = GetStream(assembly, file);
            using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            using var jsonTextReader = new JsonTextReader(streamReader);
            var serializer = JsonSerializer.Create(jsonSerializerSettings);
            var raw = serializer.Deserialize(jsonTextReader, typeof(T));
            return (T)(raw ?? throw new InvalidOperationException("could not deserialize"));
        }
        catch (Exception ex)
        {
            Trace.WriteLine(JsonConvert.SerializeObject(new
            {
                file,
                allResources = assembly.GetManifestResourceNames(),
                jsonSerializerSettings,
                ex,
            }, Formatting.Indented));
            throw;
        }
    }

    /// <summary>
    /// Read the file
    /// </summary>
    public static Stream GetStream(this Assembly assembly, params string[] file)
    {
        var fileName = string.Join('.', file);
        var name = assembly
            .GetManifestResourceNames()
            .Where(name => name.EndsWith(fileName, StringComparison.Ordinal))
            .OrderBy(name => name.Length)
            .First();
        return assembly.GetManifestResourceStream(name) ?? throw new InvalidOperationException($"could not find [{name}]");
    }
}
