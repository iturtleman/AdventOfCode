# Copilot instructions

Advent of Code solutions for several years in one .NET 8 solution with a Blazor Server UI. Full details: `AGENTS.md` (agent rules) and `README.md` (human guide).

## Adding a puzzle (Y = year, D = day, NN = zero-padded day)

Follow 2026 Puzzle 2 as the reference for each file. Classes and records named after a day use the two-digit day (`Puzzle09er`, `Puzzle09Result`, `Puzzle09Tests`), never `Puzzle9…`.

- Inputs: `AdventOfCode{Y}/Data/puzzle{NN}_1Exampleinput.txt` and `puzzle{NN}input.txt` (embedded resources). Never delete, move, rename or overwrite an existing input file; only create missing ones, or replace one's contents when the user says which file they go in. Ask the user if one looks wrong.
- Logic: `AdventOfCode{Y}/Puzzle{NN}/Puzzle{D}.cs`, namespace `AdventOfCode{Y}.Puzzle{D}`, static `Parse` / `Part1` / `Part2` returning a result record. No UI types.
- Page: `UI/Components/Pages/Year{Y}/Puzzle{NN}.razor`, `@page "/{Y}/puzzle-{D}"`, `<Puzzle Year="{Y}" Title="Puzzle {D}" InputFilePattern="puzzle{NN}" …>`. The nav only lists pages whose namespace ends `.Year{YYYY}`, whose class is `Puzzle{digits}`, and that have an `@page` route.
- Tests: `AdventOfCode{Y}Tests/Puzzle{NN}Tests.cs` (MSTest), driven through the page: `new Puzzle { Input = … }`, `new Puzzle{NN}().OnClickPart1(p).ToList()`, assert `p.Result1`. One DataRow per example plus the real input with the accepted answer. A new day starts with the real-input row commented out and its value empty: `//[DataRow("puzzle{NN}input", )]`.

## Conventions

- Pure functional style whenever possible: static functions whose result depends only on their parameters; no fields or class-level state; pass data as arguments and return new immutable values; prefer LINQ method syntax (`.Select`/`.Where`/`.SelectMany`) to mutable loops, never query syntax (`from … select`); each chained LINQ call on its own indented line; `.Where` before `.Select` when the filter doesn't need the projected value; expression-bodied (`=>`) methods only up to 5 lines, otherwise a `{ … }` block body (lambdas inside LINQ are fine); `?:` conditionals put the condition on its own line and start `?` and `:` on new indented lines; write `/// <summary>` doc comments on multiple lines (opening tag, text, closing tag each on their own line); records use `required` properties with `{ get; init; }` and object initializers, not positional constructor parameters; prefer positive boolean checks (`a == b`, `IsX(…)`) over negated ones, swapping branches as needed, and when a negation is needed write `!x`, not `x == false`. Mutable locals only inside one function for hot-loop performance.

- Every year uses the shared `Helpers` project (`AdventOfCode.Helpers`); add helpers there instead of copying them into a year.
- Match int/long types in `Assert.AreEqual`; use `Enum.Parse<T>(c.ToString())` not `(T)c`; use `MathExtensions.Mod` for wrap-around.
- Keep `Result1Str`/`Result2Str` short; put detail in `DebugInfo1`/`DebugInfo2`.
- Never add `Remove=` to a `.csproj`. If you find one that is not in the allow list in `AGENTS.md`, ask the user whether to remove or allow it.
- If DLLs are locked by Visual Studio or the running UI, build/test with `-o <temp dir>`.
