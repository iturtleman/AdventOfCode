# Advent of Code

Solutions for several years of Advent of Code in one .NET 8 solution, with a Blazor Server UI that lists every puzzle by year and runs either part against the example or real input.

## Quick start

```powershell
dotnet build AdventOfCode.sln
dotnet run --project UI            # http://localhost:5081 (https://localhost:7008 with the https profile)
dotnet test AdventOfCode2026Tests  # one year's tests
```

## Layout

| Folder | What it holds |
|---|---|
| `AdventOfCode{YYYY}/` | Solution code for a year. One `Puzzle{NN}/` folder per day (zero-padded), inputs in `Data/`. |
| `AdventOfCode{YYYY}Tests/` | MSTest tests for that year (project name `AdventOfCode{YYYY}.Tests`). |
| `Helpers/` | Shared helpers in namespace `AdventOfCode.Helpers`: `Grid`, `Position`, `Range`, `MathExtensions.Mod`, string/enumerable extensions. Tests in `HelpersTests/`. |
| `TestHelpers/` | Test-only helpers: `Assembly.GetStream("puzzle01input.txt")` to read an embedded input, JSON comparison helpers. |
| `UI/` | Blazor Server app. Pages live in `UI/Components/Pages/Year{YYYY}/`. |

Every year uses the shared `Helpers` project. Add new shared helpers there rather than copying them into a year project.

### How the pieces find each other

- **Inputs** are embedded resources. Each year project has `<EmbeddedResource Include="Data/**/*" />`, named `AdventOfCode{YYYY}/Data/…` so the dropdown shows the year; each test project embeds the same files with `<EmbeddedResource Include="../AdventOfCode{YYYY}/Data/**/*" />`. The UI loads them from the `AdventOfCode{YYYY}` assembly and fills the input dropdown with every resource whose name starts with the page's `InputFilePattern` (e.g. `puzzle02`).
- **Year projects** are picked up by the UI automatically: `UI.csproj` references every `../**/*.csproj` except `UI`, `*Tests` and `TestHelpers`.
- **The nav menu** is built by `UI/PuzzleCatalog.cs` from three conventions — all three are required for a page to appear:
  - the page's namespace ends in `.Year{YYYY}` (it comes from the folder `Pages/Year{YYYY}/`),
  - the class (file) name is `Puzzle{digits}`,
  - the page has an `@page` route.

## Adding a puzzle

Below, `Y` is the year, `D` the day and `NN` the day zero-padded (day 3 → `03`). 2026 Puzzle 2 is a good model for every file.

1. **Inputs** — add to `AdventOfCode{Y}/Data/`:
   - `puzzle{NN}_1Exampleinput.txt` (further examples: `puzzle{NN}_2Exampleinput.txt`, …)
   - `puzzle{NN}input.txt` (your real input)

2. **Logic** — `AdventOfCode{Y}/Puzzle{NN}/Puzzle{D}.cs`, namespace `AdventOfCode{Y}.Puzzle{D}`, static class `Puzzle{NN}er`. Keep it UI-free: a static `Parse`, `Part1` and `Part2`, each returning a small result record holding the answer plus whatever context helps when debugging (override `ToString()` to emit JSON). See [`AdventOfCode2026/Puzzle02/Puzzle2.cs`](AdventOfCode2026/Puzzle02/Puzzle2.cs).

3. **Page** — `UI/Components/Pages/Year{Y}/Puzzle{NN}.razor`:

   ```razor
   @page "/{Y}/puzzle-{D}"
   @using AdventOfCode{Y}.Puzzle{D}
   @using UI.Components.Layout

   <Puzzle Year="{Y}" Title="Puzzle {D}"
           InputFilePattern="puzzle{NN}"
           OnClickcPart1="OnClickPart1"
           OnClickcPart2="OnClickPart2" />

   @code
   {
       public IEnumerable<string> OnClickPart1(Puzzle p)
       {
           if (p.Input is not null)
           {
               var result = Puzzle{NN}er.Part1(Puzzle{NN}er.Parse(p.Input));
               p.DebugInfo1 = result;
               p.Result1 = result.Answer;
               yield return p.Result1Str = $"{result.Answer}";
           }
       }
       // OnClickPart2: same, using DebugInfo2 / Result2 / Result2Str
   }
   ```

   The handlers are iterators: the `Puzzle` component times them and re-renders after each `yield return`, so a long solve can yield progress. See [`UI/Components/Pages/Year2026/Puzzle02.razor`](UI/Components/Pages/Year2026/Puzzle02.razor).

4. **Tests** — `AdventOfCode{Y}Tests/Puzzle{NN}Tests.cs`. Drive the tests through the page so the value you assert is exactly what the UI shows:

   ```csharp
   [TestMethod]
   [DataRow("puzzle{NN}_1Exampleinput", 16L)]
   [DataRow("puzzle{NN}input", 3625L)]          // your accepted answer
   public async Task Part1(string input, long expected)
   {
       var p = new Puzzle { Input = await ReadInput(input) };
       new Puzzle{NN}().OnClickPart1(p).ToList();
       Assert.AreEqual(expected, p.Result1, p.DebugInfo1?.ToString());
   }
   ```

   When you first set up a day, leave the real-input row commented out with an empty value, `//[DataRow("puzzle{NN}input", )]`, and fill it in once your answer is accepted.

   `ReadInput` reads the embedded file with `GetType().Assembly.GetStream($"{input}.txt")`. See [`AdventOfCode2026Tests/Puzzle02Tests.cs`](AdventOfCode2026Tests/Puzzle02Tests.cs).

### `Puzzle` component options

| Parameter | Default | Use |
|---|---|---|
| `DelayTime` | 1 s | Pause after each yielded step. Set it small (e.g. `TimeSpan.FromSeconds(.001)`) for puzzles that yield many steps. |
| `StepsToRunAtATime` | 100 | Steps run between re-renders. |
| `MaxRunTime` | 30 s (2 min with debugger) | Stops a run that takes too long. |
| `TypeHandlers` | empty | Custom formatting for yielded objects, by type. |
| child content | — | Extra markup under the results, e.g. a grid visualisation. |

`p.DebugVisble` reflects the page's debug toggle; only produce expensive debug output when it is set.

## Adding a year

1. Copy `AdventOfCode2026/AdventOfCode2026.csproj` to `AdventOfCode{Y}/AdventOfCode{Y}.csproj` and create `Data/`.
2. Copy `AdventOfCode2026Tests/AdventOfCode2026.Tests.csproj` (and `GlobalUsings.cs`) to `AdventOfCode{Y}Tests/`, changing the `EmbeddedResource` path to `../AdventOfCode{Y}/Data/**/*`.
3. Add both projects to `AdventOfCode.sln` (`dotnet sln add …`).
4. Create `UI/Components/Pages/Year{Y}/` and add pages. Nothing else needs registering.

## Building and testing

- Run one test class: `dotnet test AdventOfCode2025Tests --filter "FullyQualifiedName~Puzzle06Tests"`.
- **"File is being used by another process"**: Visual Studio or a running UI is holding the DLLs. Build or test into a separate folder instead: `dotnet test AdventOfCode2025Tests -o %TEMP%\aoc-test`.
- **Slow puzzles**: put `[Timeout(30 * 1000)]` on the test or pass `--blame-hang-timeout 2m`, so a stuck run doesn't hang and keep the DLLs locked.

## Code style

**Use pure functional code whenever possible.**
- Write solvers as static functions whose result depends only on their parameters.
- Don't keep state in fields or class-level variables. Pass what a function needs as arguments, and return new values (immutable records, `IReadOnly*` collections) rather than changing shared ones.
- Prefer LINQ to mutable loops when it reads clearly.
- Use LINQ method syntax (`.Select`, `.Where`, `.SelectMany`), not query syntax (`from … select`).
- Put each chained LINQ call on its own indented line. A single call with nothing chained can stay on one line:

  ```csharp
  foreach (var next in maze.Neighbours(tile)
      .Where(next => !seen.Contains(next)))
  ```

- Filter with `.Where` before `.Select` when the filter doesn't need the projected value, so the projection runs on fewer items.
- Use an expression body (`=>`) for a method only when it's 5 lines or fewer. Longer methods get a block body (`{ … }` with `return`). Lambdas inside LINQ calls are fine. [`AdventOfCode2026/Puzzle03/Puzzle3.cs`](AdventOfCode2026/Puzzle03/Puzzle3.cs) is an example.
- Write `?:` conditionals with the condition on its own line and `?` and `:` each starting a new, indented line. Indent a nested conditional one level further under its `:`:

  ```csharp
  return a == b
      ? "yes"
      : "no";
  ```

- Write `/// <summary>` doc comments on multiple lines, never on one line:

  ```csharp
  /// <summary>
  /// Every '#' in reading order (top row first, left to right).
  /// </summary>
  ```

- Write records with `required` properties using `{ get; init; }`, not positional constructor parameters. Build them with an object initializer:

  ```csharp
  public record Puzzle04Result
  {
      public required IReadOnlyList<string> Instructions { get; init; }
  }

  return new Puzzle04Result { Instructions = shortest };
  ```

- Prefer positive boolean checks to negative ones. Test `X.Equals(other.X)` and swap the branches, rather than `!X.Equals(other.X)`. When a negation is needed (e.g. in a `.Where`), write `!x`, not `x == false`.
- A mutable local inside one function is fine when a hot loop needs it for speed, as long as it doesn't leave that function.

Older puzzles predate this rule. Apply it to new code and to code you change.

## Gotchas

- **Real-input expected values must be your accepted answers.** Don't copy the example's value into the real-input row as a placeholder; it just hides whether the code works.
- **`int` vs `long` in asserts**: `Assert.AreEqual(object, object)` treats `16` and `16L` as different. Make the expected value the same type as the result (`16L`, or a `long` parameter).
- **Enums from characters**: `(Color)'r'` casts the character code (114), not the name. Use `Enum.Parse<Color>(c.ToString())`.
- **Wrap-around**: C# `%` keeps the sign of the left side (`-1 % 6 == -1`). Use `MathExtensions.Mod` for a result in `0..m-1`.
- **Keep `Result1Str` / `Result2Str` short.** They're sent to the browser on every render; put large detail in `DebugInfo1` / `DebugInfo2`.
- **Pick the algorithm before optimising.** Searches with no record of states already visited, or a full copy of the grid per attempt, are the usual reasons a puzzle runs for minutes (see 2024 Puzzle 6 and 2025 Puzzle 10 history).
