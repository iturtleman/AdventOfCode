namespace UI;

using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;

/// <summary>
/// A routable puzzle page discovered in the UI assembly.
/// </summary>
public sealed record PuzzlePage(int Year, int Day, string Route, Type Component)
{
    public string Name => $"Puzzle {Day}";
}

/// <summary>
/// Discovers puzzle pages by convention:
///   UI/Components/Pages/Year{YYYY}/Puzzle{DD}.razor  with  @page "/{YYYY}/puzzle-{D}"
/// The folder becomes the namespace (UI.Components.Pages.Year2025), which gives the year;
/// the class name gives the day; the route is read from the page's own @page directive.
/// To add a year: add an AdventOfCode{YYYY} project (UI.csproj picks it up automatically)
/// and drop pages into a new Year{YYYY} folder.
/// </summary>
public static partial class PuzzleCatalog
{
    [GeneratedRegex(@"\.Year(?<year>\d{4})$")]
    private static partial Regex YearNamespace();

    [GeneratedRegex(@"^Puzzle(?<day>\d+)$")]
    private static partial Regex PuzzleName();

    private static readonly Lazy<IReadOnlyList<PuzzlePage>> pages = new(Discover);

    public static IReadOnlyList<PuzzlePage> All => pages.Value;

    /// <summary>
    /// Puzzles grouped by year, newest year first, days ascending.
    /// </summary>
    public static IEnumerable<IGrouping<int, PuzzlePage>> ByYear() =>
        All.GroupBy(p => p.Year).OrderByDescending(g => g.Key);

    private static IReadOnlyList<PuzzlePage> Discover() =>
        typeof(PuzzleCatalog).Assembly
            .ExportedTypes
            .Where(t => t.IsSubclassOf(typeof(ComponentBase)))
            .Select(t => new
            {
                Type = t,
                Year = YearNamespace().Match(t.Namespace ?? string.Empty),
                Day = PuzzleName().Match(t.Name),
                Route = t.GetCustomAttributes<RouteAttribute>().FirstOrDefault()?.Template,
            })
            .Where(x => x.Year.Success && x.Day.Success && x.Route is not null)
            .Select(x => new PuzzlePage(
                int.Parse(x.Year.Groups["year"].Value),
                int.Parse(x.Day.Groups["day"].Value),
                x.Route!.TrimStart('/'),
                x.Type))
            .OrderByDescending(p => p.Year)
            .ThenBy(p => p.Day)
            .ToList();
}
