namespace AdventOfCode2025;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Z3;

public class Puzzle10er
{
    public IReadOnlyList<Machine> Machines { get; }

    public Puzzle10er(string input)
    {
        var lines = input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        Machines = [.. ParseMachines(lines)];
    }

    private static IEnumerable<Machine> ParseMachines(string[] lines)
    {
        foreach (var line in lines)
        {
            var splitty = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var retval = new Machine(splitty);
            yield return retval;
        }
    }

    public static IEnumerable<TurnedOnResult> TurnThemOn(IEnumerable<Machine> machines, bool part2 = false)
    {
        return machines
            .Select(a => TurnOn(a, part2));
    }

    /// <summary>
    /// Fewest button presses that turn the machine on.
    /// Part 1: lights must match <see cref="Machine.TargetIndicator"/>.
    /// Part 2: joltage counters must match <see cref="Machine.TargetJoltages"/>.
    /// <see cref="TurnOnSteps.StepsSoFar"/> lists every press (a button pressed 3 times appears 3 times),
    /// so its Count is the answer, and <see cref="TurnOnSteps.Machine"/> shows the state those presses reach.
    /// </summary>
    public static TurnedOnResult TurnOn(Machine machine, bool part2 = false)
    {
        return part2 ? TurnOnJoltage(machine) : TurnOnLights(machine);
    }

    /// <summary>
    /// Part 1: pressing a button twice cancels out (XOR), so each button is pressed 0 or 1 times.
    /// Try every subset of buttons and keep the smallest whose XOR equals the target.
    /// </summary>
    private static TurnedOnResult TurnOnLights(Machine machine)
    {
        var buttonMasks = machine.Buttons
            .Select(b => b.Activations.Aggregate(0L, (m, i) => m | (1L << i)))
            .ToArray();

        var bestSubset = -1;
        var bestCount = int.MaxValue;
        for (var subset = 0; subset < 1 << buttonMasks.Length; subset++)
        {
            var count = BitOperations.PopCount((uint)subset);
            if (count >= bestCount) continue; // can't beat what we already have

            var lights = 0L;
            for (var i = 0; i < buttonMasks.Length; i++)
            {
                if ((subset & (1 << i)) != 0)
                {
                    lights ^= buttonMasks[i];
                }
            }

            if (lights == machine.TargetIndicator)
            {
                bestSubset = subset;
                bestCount = count;
            }
        }

        if (bestSubset < 0)
        {
            throw new InvalidOperationException($"No combination of buttons turns on {machine}");
        }

        // bit i of bestSubset set → button i pressed once
        var pressesPerButton = machine.Buttons.Select((_, i) => (bestSubset >> i) & 1).ToArray();
        return ToResult(machine, pressesPerButton);
    }

    /// <summary>
    /// Part 2: presses add up, so this is an integer linear program — find non-negative press counts
    /// per button so each counter's presses sum to its target, minimising total presses. Z3 solves it.
    /// </summary>
    private static TurnedOnResult TurnOnJoltage(Machine machine)
    {
        var pressesPerButton = SolveJoltage(machine, out _);
        return ToResult(machine, pressesPerButton);
    }

    /// <summary>
    /// Expand per-button press counts into the list of presses, and record the lights/joltages they produce.
    /// </summary>
    private static TurnedOnResult ToResult(Machine machine, int[] pressesPerButton)
    {
        var steps = machine.Buttons
            .SelectMany((button, i) => Enumerable.Repeat(button, pressesPerButton[i]))
            .ToList();

        var lights = steps.Aggregate(0L, (acc, button) => button.Aggregate(acc, (m, i) => m ^ (1L << i)));
        var joltages = machine.TargetJoltages
            .Select((_, j) => (long)steps.Count(button => button.Contains(j)))
            .ToList();

        return new TurnedOnResult
        {
            BestSolution = new TurnOnSteps
            {
                StepsSoFar = steps,
                Machine = machine with { Inidcators = lights, CurrentJoltages = joltages },
            },
        };
    }

    /// <summary>
    /// Minimum presses per button (indexed like <see cref="Machine.Buttons"/>) for the joltage targets.
    /// </summary>
    private static int[] SolveJoltage(Machine machine, out string model)
    {
        using var ctx = new Context();
        var opt = ctx.MkOptimize();
        var buttons = machine.Buttons
            .Select((b, i) => ctx.MkIntConst($"button_{i}_{b}")) // index keeps names unique if two buttons match
            .ToList();

        foreach (var buttonCtx in buttons)
        {
            /* initialize button constraints to >= 0? */
            opt.Add(ctx.MkGe(buttonCtx, ctx.MkInt(0)));
        }

        foreach (var equalExpression in machine.TargetJoltages.Select((joltage, j) =>
        {
            /* get buttons that the machine has */
            var terms = machine.Buttons
                .Select((button, b) => (button, b))
                .Where(bb => bb.button.Contains(j))/* filter to only indices we care about */
                .Select(bb => buttons[bb.b])
                .ToList();

            /* add buttons value (by 1?) */
            var sumExpr = ctx.MkAdd([.. terms]);

            /* joltage target */
            var tarExpr = ctx.MkInt(joltage);

            /* add buttons until == joltage target */
            return ctx.MkEq(sumExpr, tarExpr);
        }))
        {
            /* express target goals */
            opt.Add(equalExpression);
        }

        /* find min ??? starting with our init values at 0 current joltage */
        opt.MkMinimize(ctx.MkAdd(buttons.Cast<ArithExpr>().ToArray()));

        var status = opt.Check();
        if (status != Status.SATISFIABLE)
        {
            throw new Exception($"Z3 could not find solution [status: {status}].");
        }

        model = opt.ToString()!;
        return [.. buttons.Select(b => ((IntNum)opt.Model.Evaluate(b)).Int)];
    }

    public static IEnumerable<TurnedOnResult2> TurnOn2(Machine machine)
    {
        var pressesPerButton = SolveJoltage(machine, out var model);

        yield return new TurnedOnResult2
        {
            Context = model,
            Evaluation = 0,
        };

        foreach (var evalRes in pressesPerButton)
        {
            yield return new TurnedOnResult2
            {
                Context = model,
                Evaluation = evalRes,
            };
        }
    }

    private static IReadOnlyList<long> ClickJoltage(TurnOnSteps curr, Button b)
    {
        return [..curr.Machine.CurrentJoltages
            .Select((a, i) => b.Activations.Contains((int)i) ? a + 1 : a)];
    }

    private static long Click(TurnOnSteps curr, Button b)
    {
        var retval = curr.Machine.Inidcators;
        var mask = 0;
        foreach (var indx in b.Activations)
        {
            mask |= 1 << indx;
        }
        return retval ^ mask;
    }
}
public record TurnedOnResult2
{
    public required string Context { get; init; }
    public int Evaluation { get; init; }
}
public record TurnedOnResult
{
    public required TurnOnSteps BestSolution { get; init; }
}
public record TurnOnSteps
{
    public required List<Button> StepsSoFar { get; init; }
    public required Machine Machine { get; init; }

    public override string ToString()
    {
        return $"{StepsSoFar.Count} -- {this.Machine} {string.Join(" ", StepsSoFar)}";
    }
}
public record Machine
{
    public Machine(string[] splitty)
    {
        foreach (var indicator in splitty[0].Trim(['[', ']']).Select((c, i) => (c, i)))
        {
            if (indicator.c == '#')
                this.TargetIndicator |= (1L << indicator.i);
        }
        Buttons = [..splitty[1..^1].Select(chunk =>
        {
            var b = new Button
            {
                Activations = [..chunk
                    .Trim(['(', ')'])
                    .Split([',',])
                    .Select(int.Parse)],
            };
            return b;
        })];
        TargetJoltages = [..splitty[^1]
            .Trim(['{', '}'])
            .Split([',',])
            .Select(long.Parse)];

        CurrentJoltages = [.. TargetJoltages.Select(a => 0)];
    }

    public long TargetIndicator { get; private set; }
    public long Inidcators { get; init; } = 0;
    public List<Button> Buttons { get; init; }
    public IReadOnlyList<long> TargetJoltages { get; init; }
    public bool IsTurnedOn => TargetIndicator == Inidcators;

    public IReadOnlyList<long> CurrentJoltages { get; init; } = [];
    public bool IsTurnedOnShockingly => !TargetJoltages.Zip(CurrentJoltages,
        (first, second) => first != second)
        .Any(a => a);
    public bool CannotJoltUpMore => TargetJoltages.Zip(CurrentJoltages, (first, second) => first < second).Any(a => a);

    public override string ToString()
    {
        return $"[{Reformat(TargetIndicator)}|{Reformat(Inidcators)}] {{{JsonSerializer.Serialize(TargetJoltages)}|{JsonSerializer.Serialize(CurrentJoltages)}}}";
    }

    private string Reformat(long indicator)
    {
        var sb = new StringBuilder();
        for (var i = 0; i < sizeof(int) * 2; ++i)
        {
            sb.Append((indicator & (1L << i)) != 0 ? '#' : '.');
        }
        return sb.ToString();
    }
}

public record Button : ISet<int>
{
    public required HashSet<int> Activations { get; init; }

    public int Count => ((ICollection<int>)Activations).Count;

    public bool IsReadOnly => ((ICollection<int>)Activations).IsReadOnly;

    public bool Add(int item)
    {
        return ((ISet<int>)Activations).Add(item);
    }

    public void Clear()
    {
        ((ICollection<int>)Activations).Clear();
    }

    public bool Contains(int item)
    {
        return ((ICollection<int>)Activations).Contains(item);
    }

    public void CopyTo(int[] array, int arrayIndex)
    {
        ((ICollection<int>)Activations).CopyTo(array, arrayIndex);
    }

    public void ExceptWith(IEnumerable<int> other)
    {
        ((ISet<int>)Activations).ExceptWith(other);
    }

    public IEnumerator<int> GetEnumerator()
    {
        return ((IEnumerable<int>)Activations).GetEnumerator();
    }

    public void IntersectWith(IEnumerable<int> other)
    {
        ((ISet<int>)Activations).IntersectWith(other);
    }

    public bool IsProperSubsetOf(IEnumerable<int> other)
    {
        return ((ISet<int>)Activations).IsProperSubsetOf(other);
    }

    public bool IsProperSupersetOf(IEnumerable<int> other)
    {
        return ((ISet<int>)Activations).IsProperSupersetOf(other);
    }

    public bool IsSubsetOf(IEnumerable<int> other)
    {
        return ((ISet<int>)Activations).IsSubsetOf(other);
    }

    public bool IsSupersetOf(IEnumerable<int> other)
    {
        return ((ISet<int>)Activations).IsSupersetOf(other);
    }

    public bool Overlaps(IEnumerable<int> other)
    {
        return ((ISet<int>)Activations).Overlaps(other);
    }

    public bool Remove(int item)
    {
        return ((ICollection<int>)Activations).Remove(item);
    }

    public bool SetEquals(IEnumerable<int> other)
    {
        return ((ISet<int>)Activations).SetEquals(other);
    }

    public void SymmetricExceptWith(IEnumerable<int> other)
    {
        ((ISet<int>)Activations).SymmetricExceptWith(other);
    }

    public override string ToString()
    {
        return $"({string.Join(',', Activations)})";
    }

    public void UnionWith(IEnumerable<int> other)
    {
        ((ISet<int>)Activations).UnionWith(other);
    }

    void ICollection<int>.Add(int item)
    {
        ((ICollection<int>)Activations).Add(item);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)Activations).GetEnumerator();
    }
}