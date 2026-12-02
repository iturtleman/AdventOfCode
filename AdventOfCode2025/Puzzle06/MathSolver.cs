namespace AdventOfCode2026;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

public class MathSolver
{
    public static IEnumerable<long> GetTotalSumOfMathPart1(string input)
    {
        var lines = input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        var length = lines.Length;
        var maths = lines.Last().Split([' '], StringSplitOptions.RemoveEmptyEntries).Select(l => l[0]).ToArray();
        var problems = Transpose(lines[0..^1]
            .Select(a => a.Split([' '], StringSplitOptions.RemoveEmptyEntries)
                .Select(long.Parse)
                .ToArray())
            .ToArray());

        return DoTheMath1(maths, problems);
    }

    private static IEnumerable<long> DoTheMath1(char[] maths, long[][] problems)
    {
        for (var col = 0; col < problems.Length; col++)
        {
            var mathToDo = maths[col];
            var itemsToMath = problems[col];
            switch (mathToDo)
            {
                case '*':
                    yield return itemsToMath.Aggregate(1L, (accum, curr) => accum * curr);
                    break;

                case '+':
                    yield return itemsToMath.Aggregate(0L, (accum, curr) => accum + curr);
                    break;

                case '-':
                    yield return itemsToMath.Aggregate(0L, (accum, curr) => accum - curr);
                    break;

                case '/':
                    yield return itemsToMath.Aggregate(1L, (accum, curr) => accum / curr);
                    break;

                default:
                    throw new Exception($"Symbol {mathToDo} not set up");
            }
        }
    }
    public static IEnumerable<long> GetTotalSumOfMathPart2(string input)
    {
        var lines = input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        var charArr = lines.ToArray();
        var mathLine = lines.Last();
        var maths = lines.Last().Split([' '], StringSplitOptions.RemoveEmptyEntries).Select(l => l[0]).ToArray();
        var numChunks = new List<long[]>();

        for (var i = 0; i < charArr[0].Length && i >= 0;)
        {
            var symbolPos = mathLine.IndexOfAny(['+', '*'], i + 1);
            var toTranspose = ((symbolPos) < 0
                ? charArr[..^1].Select(s => s[i..^0].ToCharArray())
                : charArr[..^1].Select(s => s[i..(symbolPos - 1)].ToCharArray())
                ).ToArray();
            var transposed = Transpose(toTranspose);
            var nums = transposed.Select(c => new string(c).Trim()).Where(a => !string.IsNullOrWhiteSpace(a)).Select(long.Parse).ToArray();
            numChunks.Add(nums);
            i = symbolPos;
        }
        foreach (var z in numChunks.Zip(maths, (nums, math) =>
        {
            if (math == '*')
                return nums.Aggregate(1L, (accum, n) => accum * n);
            if (math == '+')
                return nums.Aggregate(0L, (accum, n) => accum + n);
            throw new Exception($"`{math}` not supported");
        }))
        {
            yield return z;
        }
    }


    public static T[][] Transpose<T>(in T[][] source)
        where T : struct
    {
        if (source == null || source.Length == 0)
            return [];

        int rowCount = source.Length;
        int colCount = source.Max(row => row?.Length ?? 0);

        T[][] result = new T[colCount][];
        for (int col = 0; col < colCount; col++)
        {
            result[col] = new T[rowCount];
            for (int row = 0; row < rowCount; row++)
            {
                result[col][row] = ((source[row]?.Length ?? 0) > col) ? source[row][col] : default;
            }
        }
        return result;
    }
}