namespace AdventOfCode2026;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.Z3;

public class Puzzle12er
{
    public const char PresentSpotShape = '#';
    public Puzzle12er(string input)
    {
        var chunks = input.Split(["\r\n\r\n", "\n\n"], StringSplitOptions.RemoveEmptyEntries);

        Shapes = chunks[..^1]
            .Select(blob => blob.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
            .Select(chunk => new GiftShape
            {
                Id = chunk[0].ParseInt(),
                Shape = new Grid<char>(chunk[1..].SelectMany((line, y) => line.Select((c, x) => new GridData<char>
                {
                    Position = new Position<int>(x, y),
                    Value = c,
                }))),
            })
            .ToDictionary(a => a.Id, a => a);

        Grids = chunks[^1].Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(line =>
            {
                var chunks = line.Split(": ");
                var dims = chunks[0].ParseInts();
                var gridData = Enumerable.Range(0, dims[0])
                    .SelectMany(x => Enumerable.Range(0, dims[1])
                        .Select(y => new GridData<char>
                        {
                            Position = new Position<int>(x, y),
                            Value = '.'
                        })
                    )
                    .ToArray();

                return new GiftRegion { Grid = new Grid<char>(gridData), Quantities = chunks[1].ParseInts(), };
            });
    }

    public Dictionary<int, GiftShape> Shapes { get; }
    public IEnumerable<GiftRegion> Grids { get; }

    public IEnumerable<string> GetRegionsThatCanFitPresents()
    {
        foreach (var grid in Grids)
        {
            var shapesWeWant = Shapes.Values
                .SelectMany((shape, i) => Enumerable.Repeat(shape, grid.Quantities[i]))
                .ToList();

            /* all obvi fit */
            var ifAllFullCount = shapesWeWant.Sum(a => a.Shape.Count);
            var minSpaceNeededToFitAll = shapesWeWant.Sum(a => a.Shape.Where(a => a.Value.Equals(PresentSpotShape)).Count());
            if (grid.Grid.Count >= ifAllFullCount)
            {
                yield return $"{grid}";
                continue;
            }
            /* obvi doesn't fit */
            else if (grid.Grid.Count <= minSpaceNeededToFitAll)
            {
                continue;
            }

            // try and see if it fits
            Console.WriteLine($"tryin {grid} with \n{string.Join("\n\n", Shapes.Values)}");
        }
    }
}

public record GiftRegion
{
    public required Grid<char> Grid { get; init; }
    public required int[] Quantities { get; init; }

    public override string ToString()
    {
        return Grid.ToString();
    }
}

public record GiftShape
{
    public required int Id { get; init; }
    public required Grid<char> Shape { get; init; }

    public override string ToString()
    {
        return Shape.ToString();
    }
}