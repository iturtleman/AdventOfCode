# Agent guide

Advent of Code solutions for several years in one .NET 8 solution (`AdventOfCode.sln`) with a Blazor Server UI. `README.md` has the full human guide; this file is the rules and facts an agent needs.

## Layout

- `AdventOfCode{YYYY}/` — logic per year. `Puzzle{NN}/` folders (zero-padded day). Inputs in `Data/`, embedded via `<EmbeddedResource Include="Data/**/*" />`.
- `AdventOfCode{YYYY}Tests/` — MSTest, project `AdventOfCode{YYYY}.Tests.csproj`. References `UI` and `TestHelpers`; embeds `../AdventOfCode{YYYY}/Data/**/*`.
- `Helpers/` — shared, namespace `AdventOfCode.Helpers` (`Grid`, `Position`, `Range`, `MathExtensions.Mod`, …). Used by every year; add new shared helpers here rather than copying them into a year project.
- `TestHelpers/` — `Assembly.GetStream(name)` (suffix match on resource name), JSON comparison helpers. Global using `AdventOfCode.TestHelpers` in every test project.
- `UI/` — pages in `UI/Components/Pages/Year{YYYY}/Puzzle{NN}.razor`. `UI.csproj` auto-references every `../**/*.csproj` except `UI`, `*Tests`, `TestHelpers` and anything under `AIScratchpad/`.
- `AIScratchpad/` — git-ignored, for AI assistants' throwaway C# prototypes and experiments (prototype in C#, not other languages). Not part of the solution or the UI build.

## Adding a puzzle (Y = year, D = day, NN = zero-padded day)

Copy the 2026 Puzzle 2 pattern; it is the reference for all four pieces. Every class and record named after a day uses the two-digit day: `Puzzle09er`, `Puzzle09Result`, `Puzzle09Tests`, `Puzzle09Circuit`, never `Puzzle9…`.

1. Inputs: `AdventOfCode{Y}/Data/puzzle{NN}_1Exampleinput.txt` (more: `_2Exampleinput`), `puzzle{NN}input.txt`. Check whether they already exist before creating them — inputs may be added ahead of the code — and leave existing ones untouched (see Rules).
2. Logic: `AdventOfCode{Y}/Puzzle{NN}/Puzzle{D}.cs`, namespace `AdventOfCode{Y}.Puzzle{D}`, static class `Puzzle{NN}er`. Static `Parse` / `Part1` / `Part2`, no UI types, returning a result record (answer + debug context, JSON `ToString()`). Reference: `AdventOfCode2026/Puzzle02/Puzzle2.cs`.
3. Page: `UI/Components/Pages/Year{Y}/Puzzle{NN}.razor` with `@page "/{Y}/puzzle-{D}"` and `<Puzzle Year="{Y}" Title="Puzzle {D}" InputFilePattern="puzzle{NN}" OnClickcPart1=… OnClickcPart2=…>`. Handlers are `IEnumerable<object>` iterators that set `p.Result1`, `p.Result1Str`, `p.DebugInfo1` (part 2: `…2`) and `yield return`. Reference: `UI/Components/Pages/Year2026/Puzzle02.razor`.
   - Nav discovery (`UI/PuzzleCatalog.cs`) requires namespace ending `.Year{YYYY}`, class name matching `^Puzzle\d+$`, and an `@page` route. A page missing any of these silently won't appear.
4. Tests: `AdventOfCode{Y}Tests/Puzzle{NN}Tests.cs`. Drive through the page (`new Puzzle { Input = … }`, `new Puzzle{NN}().OnClickPart1(p).ToList()`, assert `p.Result1`) so the asserted value is what the UI shows. DataRows: each example, then the real input. When initializing a day, include the real-input row commented out with an empty expected value (`//[DataRow("puzzle{NN}input", )]`) in both Part1 and Part2; uncomment it once the user gives the accepted answer. Reference: `AdventOfCode2026Tests/Puzzle02Tests.cs`.

Older puzzles (2024, 2025) don't all follow this naming (e.g. `GuardMapper`). Match the existing file when editing one; use the convention above for new ones.

## Adding a year

Copy `AdventOfCode2026.csproj` and `AdventOfCode2026.Tests.csproj` (+ `GlobalUsings.cs`), fix the test project's `EmbeddedResource` path, `dotnet sln add` both, create `UI/Components/Pages/Year{Y}/`. No other registration.

## Build and test

- `dotnet build AdventOfCode.sln`; `dotnet run --project UI`.
- `dotnet test AdventOfCode{Y}Tests --filter "FullyQualifiedName~Puzzle{NN}Tests"` — run the narrowest scope that proves the change.
- The user often has Visual Studio and/or the UI running, which locks `bin/` DLLs. Build and test into a temp folder: `dotnet build <proj> -o <temp dir>` / `dotnet test <proj> -o <temp dir>`.
- Always bound runs of puzzle tests: `--blame-hang-timeout 2m`, or `[Timeout]` on each test method (MSTest 3.3 rejects it on a class). A hung test host keeps DLLs locked and blocks the user's build.

## Rules

- **Pure functional style whenever possible.** Write solvers as static functions whose result depends only on their parameters. Don't keep state in fields or class-level variables. Pass everything a function needs as an argument, and return new values (immutable records, `IReadOnly*` collections) instead of mutating shared ones. Prefer LINQ method syntax (`.Select`, `.Where`, `.SelectMany`) to mutable loops; don't use query syntax (`from … select`). Lambdas inside LINQ calls are fine. Put each chained LINQ call on its own indented line (`foreach (var next in maze.Neighbours(tile)` / `    .Where(next => !seen.Contains(next)))`); a single call with nothing chained can stay on one line. Filter with `.Where` before `.Select` where the filter doesn't need the projected value, so the projection runs on fewer items. Use an expression body (`=>`) for a method only when it is 5 lines or fewer; longer methods get a block body (`{ … }` with `return`). Write `?:` conditionals with the condition on its own line and `?` and `:` each starting an indented new line (`a == b` / `    ? "yes"` / `    : "no";`); indent nested conditionals one level further under their `:`. Write `/// <summary>` doc comments on multiple lines (`/// <summary>`, then the text, then `/// </summary>`), never on one line. Write records with `required` properties using `{ get; init; }` and build them with object initializers (`new R { A = … }`), not positional constructor parameters (`record R(int A)`). Prefer positive boolean checks to negative ones: test `a == b` / `IsCorner(…)` and swap the branches, rather than `a != b` / `!IsCorner(…)`. When a negation is needed (e.g. in a `.Where`), write `!x`, not `x == false`. Mutable locals are acceptable inside a single function when a hot loop needs them for speed, but they must not escape that function. Older puzzles don't all follow this; apply it to new code and to code you change.

- **Never delete, move, rename or overwrite input files** (`AdventOfCode{YYYY}/Data/*`), even ones that look like placeholders or copies of another year's input, and never restore them from git. Only create an input file that doesn't exist yet. The one exception: replace a file's contents when the user gives the contents and says which file they go in. If an input is missing, empty, or looks wrong, stop and tell the user (say what `git status` shows for it) instead of fixing it.
- **Never kill processes** to free locked files — they may be the user's Visual Studio or UI. Use a separate `-o` output folder instead, and tell the user what's holding the lock.
- **Respect instructions not to run specific tests** (e.g. a slow puzzle). Add a test filter to dotnet test that skips the test in the next iteration. Notify the user and prompt to clear the filter for future runs every 3 times dotnet test is run or after 1 hr.
- **Real-input expected values** in tests must be the user's accepted answers. If you only have a computed value, say so and ask the user to confirm it; never copy an example value as a placeholder.
- **Don't change an answer's code path the user wrote** (e.g. which method a test calls) without being asked; fix the code underneath instead.
- **Never add `Remove=` to a `.csproj`** (`<EmbeddedResource Remove=…>`, `<Compile Remove=…>`, …). It hides a file from one project while the file stays on disk and in others. Visual Studio adds these when a file is excluded from a project, so check with `grep -rnE "\bRemove\s*=" --include=*.csproj .` whenever you change a `.csproj`, add or remove project files, or are about to commit. If you find one that isn't in the allow list below, don't delete it or work around it: show the user the file and line, and ask whether to remove it or allow it. Add to the allow list only when the user says so.
  - Allow list (file: exact item):
    - `UI/UI.csproj`: `<ProjectReference Remove ="../**/UI.csproj" />`
    - `UI/UI.csproj`: `<ProjectReference Remove ="../**/*Tests.csproj" />`
    - `UI/UI.csproj`: `<ProjectReference Remove ="../**/TestHelpers.csproj" />`
    - `UI/UI.csproj`: `<ProjectReference Remove ="../AIScratchpad/**/*.csproj" />`
- **Commit only when asked.** Branches are per puzzle, e.g. `2025-puzzle10`.
- Keep `Result*Str` short (sent to the browser each render); put bulk detail in `DebugInfo*`, and only produce expensive debug output when `p.DebugVisble` is true.

## Gotchas

- `Assert.AreEqual(object, object)`: `16` (int) ≠ `16L` (long). Match the expected type to the result type.
- `(MyEnum)'r'` casts the character code; use `Enum.Parse<MyEnum>(c.ToString())`.
- `%` keeps the sign; use `MathExtensions.Mod` for wrap-around.
- `Puzzle.DelayTime` defaults to 1 s per yielded step; set it small for puzzles that yield a lot.
- Performance: prefer the right model before micro-optimising — visited sets for searches, flat arrays over `Dictionary<Position, …>` grids in hot loops, no per-attempt grid copies or `ToString()`, closed-form/bitmask enumeration or an ILP solver (Microsoft.Z3 is referenced) where a search explodes.
