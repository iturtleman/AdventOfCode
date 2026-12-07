namespace AdventOfCode.Helpers;

using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Xml.Linq;

/// <summary>
/// extensions for <see cref="Assembly"/>
/// </summary>
public static class AssemblyExtensions
{
    /// <summary>
    /// returns a JObject from an embeddd file
    /// </summary>
    /// <param name="assembly">source</param>
    /// <param name="file">relative path to file e.g. testdata configs config.json</param>
    /// <typeparam name="T">type</typeparam>
    /// <returns>JObject</returns>
    public static T GetManifestResourceJson<T>(this Assembly assembly, params string[] file)
        => assembly.GetManifestResourceJsonNode<T>(file);

    /// <summary>
    /// returns a <see cref="JsonNode"/> from an embeddd file
    /// </summary>
    /// <param name="assembly">source</param>
    /// <typeparam name="T">type</typeparam>
    /// <param name="file">relative path to file e.g. testdata configs config.json</param>
    /// <returns>JObject</returns>
    public static T GetManifestResourceJsonNode<T>(this Assembly assembly, params string[] file)
        => GetManifestResourceBaseJsonNode<T>(assembly, default, file);

    /// <summary>
    /// returns a <see cref="JsonNode"/> from an embeddd file
    /// </summary>
    /// <param name="assembly">source</param>
    /// <param name="nodeOptions"><see cref="JsonNodeOptions"/></param>
    /// <param name="documentOptions"><see cref="JsonDocumentOptions"/></param>
    /// <param name="file">relative path to file e.g. testdata configs config.json</param>
    /// <typeparam name="T">type</typeparam>
    /// <returns>JObject</returns>
    public static JsonNode GetManifestResourceJsonNode(this Assembly assembly, JsonSerializerOptions? otps = null, params string[] file)
        => GetManifestResourceBaseJsonNode<JsonNode>(assembly, otps, file);

    /// <summary>
    /// returns a <see cref="JsonNode"/> from an embeddd file
    /// </summary>
    /// <param name="assembly">source</param>
    /// <typeparam name="T">type</typeparam>
    /// <param name="file">relative path to file e.g. testdata configs config.json</param>
    /// <returns>JObject</returns>
    public static IReadOnlyDictionary<string, JsonNode> GetManifestResourceJsonNodes(this Assembly assembly, params string[] file)
        => GetManifestResourceBaseJsonNodes(assembly, default, default, file);

    /// <summary>
    /// returns a <see cref="JsonNode"/> from an embeddd file
    /// </summary>
    /// <param name="assembly">source</param>
    /// <param name="nodeOptions"><see cref="JsonNodeOptions"/></param>
    /// <param name="documentOptions"><see cref="JsonDocumentOptions"/></param>
    /// <param name="file">relative path to file e.g. testdata configs config.json</param>
    /// <typeparam name="T">type</typeparam>
    /// <returns>JObject</returns>
    public static IReadOnlyDictionary<string, JsonNode> GetManifestResourceJsonNodes(this Assembly assembly, JsonNodeOptions? nodeOptions = null, JsonDocumentOptions documentOptions = default, params string[] file)
        => GetManifestResourceBaseJsonNodes(assembly, nodeOptions, documentOptions, file);

    /// <summary>
    /// Get the resource as a string cause we use this all over.
    /// </summary>
    /// <param name="assembly">source</param>
    /// <param name="file">relative path to file e.g. testdata configs config.json</param>
    /// <returns>string for ye ol file</returns>
    public static async Task<string> GetManifestResourceStringAsync(this Assembly assembly, params string[] file)
    {
        var fileName = string.Join('.', file.SelectMany(a => a.Split('/', StringSplitOptions.RemoveEmptyEntries)));
        var allNames = assembly.GetManifestResourceNames();
        var name = allNames
            .Where(name => name.EndsWith(fileName, StringComparison.InvariantCulture))
            .OrderBy(name => name.Length)
            .FirstOrDefault() ??
            allNames
            .Where(name => name.Contains(fileName, StringComparison.InvariantCulture))
            .OrderBy(name => name.Length)
            .FirstOrDefault() ??
            allNames
            .Where(name => name.Contains(file.Single(), StringComparison.InvariantCulture))
            .OrderBy(name => name.Length)
            .FirstOrDefault();
        var exceptionToThrow = new InvalidOperationException($"could not find `{fileName}`. Names Found [{string.Join(",", allNames)}]");
        using var stream = name is not null ? assembly.GetManifestResourceStream(name) ?? throw exceptionToThrow : throw exceptionToThrow;
        using var streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return await streamReader.ReadToEndAsync(CancellationToken.None);
    }

    /// <summary>
    /// Get the resource as a stream cause we use this all over.
    /// </summary>
    /// <param name="assembly">source</param>
    /// <param name="filePostFix">relative path to file e.g. testdata configs config.json</param>
    /// <returns>stream for ye ol file, make sure to dispose it</returns>
    public static Stream GetManifestResourceStream(this Assembly assembly, string[] filePostFix)
    {
        var stream = GetManifestResourceStreams(assembly, filePostFix).FirstOrDefault();
        return stream.Stream ?? throw new InvalidOperationException($"could not find `{string.Join('.', filePostFix.SelectMany(a => a.Split('/', StringSplitOptions.RemoveEmptyEntries)))}`. Names Found [{string.Join(",", assembly.GetManifestResourceNames())}]");
    }

    /// <summary>
    /// gots to immediately resolve this for safety
    /// </summary>
    private static IEnumerable<ResourceStream> GetManifestResourceStreams(Assembly assembly, string[] filePostFix)
    {
        var filePattern = string.Join('.', filePostFix.SelectMany(a => a.Split('/', StringSplitOptions.RemoveEmptyEntries)));
        var allNames = assembly.GetManifestResourceNames();
        var streams = allNames
            .Where(name => name.EndsWith(filePattern, StringComparison.InvariantCulture))
            .OrderBy(name => name.Length)
            .Select(name =>
            {
                var exceptionToThrow = new InvalidOperationException($"could not find `{name}`. Names Found [{allNames}]");
                return new ResourceStream(name, name is not null ? assembly.GetManifestResourceStream(name) ?? throw exceptionToThrow : throw exceptionToThrow);
            });
        return streams;
    }

    private static T GetManifestResourceBaseJsonNode<T>(this Assembly assembly, JsonSerializerOptions? opts = null, params string[] file)
    {
        using var stream = GetManifestResourceStream(assembly, file);
        var nodeOpts = opts ?? new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = false,
        };
        return JsonSerializer.Deserialize<T>(stream, nodeOpts)!;
    }

    private static IReadOnlyDictionary<string, JsonNode> GetManifestResourceBaseJsonNodes(this Assembly assembly, JsonNodeOptions? nodeOptions = null, JsonDocumentOptions documentOptions = default, params string[] filePattern)
    {
        var streams = GetManifestResourceStreams(assembly, filePattern).ToList();
        return streams.Select(streamRes =>
        {
            using (streamRes.Stream)
            {
                return new { streamRes.FileName, json = JsonNode.Parse(streamRes.Stream, nodeOptions, documentOptions)! };
            }
        }).ToDictionary(a => a.FileName, a => a.json, StringComparer.InvariantCultureIgnoreCase);
    }
}