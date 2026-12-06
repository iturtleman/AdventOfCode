namespace AdventOfCode2026.Puzzle5;

using System;
using System.Diagnostics;

/// <summary>
/// What a fancy microwave button does to the displayed value.
/// </summary>
public enum ButtonAction
{
    /// <summary>
    /// <c>[A]</c>: append A to the digits; 0 is replaced by A (0 → 3 → 33).
    /// </summary>
    Append,

    /// <summary>
    /// <c>[*A]</c>: multiply by A (123 → 1353 for *11).
    /// </summary>
    Multiply,

    /// <summary>
    /// <c>[/A]</c>: divide by A, rounded down (118 → 16 for /7).
    /// </summary>
    Divide,

    /// <summary>
    /// <c>[A->B]</c>: replace every A in the digits with B (101 → 808 for 1->8, 0 → 8 for 0->8).
    /// </summary>
    Replace,

    /// <summary>
    /// <c>[oct]</c>: replace the value with the digits of its octal representation (123 → 173).
    /// </summary>
    Octal,

    /// <summary>
    /// <c>[bksp]</c>: remove the rightmost digit; a single digit becomes 0 (26 → 2 → 0 → 0).
    /// </summary>
    Backspace,
}

/// <summary>
/// One button on the fancy microwave, parsed from its label (the text between the brackets).
/// </summary>
public record FancyMicrowaveButton
{
    /// <summary>
    /// What pressing the button does.
    /// </summary>
    public required ButtonAction Action { get; init; }

    /// <summary>
    /// The digits A for <see cref="ButtonAction.Append"/> and <see cref="ButtonAction.Replace"/>; empty otherwise.
    /// </summary>
    public string Digits { get; init; } = string.Empty;

    /// <summary>
    /// The digits B that <see cref="ButtonAction.Replace"/> puts in place of <see cref="Digits"/>; empty otherwise.
    /// </summary>
    public string Replacement { get; init; } = string.Empty;

    /// <summary>
    /// A for <see cref="ButtonAction.Multiply"/> and <see cref="ButtonAction.Divide"/>; 0 otherwise.
    /// </summary>
    public long Number { get; init; }

    /// <summary>
    /// Parse a label like <c>9</c>, <c>*9</c>, <c>/2</c>, <c>1->9</c>, <c>oct</c> or <c>bksp</c>.
    /// </summary>
    public static FancyMicrowaveButton Parse(string label)
    {
        return label switch
        {
            "oct" => new() { Action = ButtonAction.Octal },
            "bksp" => new() { Action = ButtonAction.Backspace },
            _ when label.StartsWith('/') => new() { Action = ButtonAction.Divide, Number = long.Parse(label[1..]) },
            _ when label.StartsWith('*') => new() { Action = ButtonAction.Multiply, Number = long.Parse(label[1..]) },
            _ when label.Split("->") is [var digits, var replacement] => new()
            {
                Action = ButtonAction.Replace,
                Digits = digits,
                Replacement = replacement,
            },
            _ => new() { Action = ButtonAction.Append, Digits = label },
        };
    }

    /// <summary>
    /// The displayed value after pressing this button. Arithmetic is checked, so a value too big for a
    /// <see cref="long"/> throws instead of wrapping.
    /// </summary>
    public long Press(long value)
    {
        return Action switch
        {
            ButtonAction.Append => long.Parse($"{value}{Digits}"),
            ButtonAction.Multiply => checked(value * Number),
            ButtonAction.Divide => value / Number,
            ButtonAction.Replace => long.Parse(value.ToString().Replace(Digits, Replacement)),
            ButtonAction.Octal => long.Parse(Convert.ToString(value, 8)),
            ButtonAction.Backspace => value / 10,
            _ => throw new UnreachableException($"unknown action {Action}"),
        };
    }

    /// <summary>
    /// Like <see cref="Press(long)"/>, but a press that would take the value above <paramref name="maxValue"/>
    /// does nothing instead.
    /// </summary>
    public long Press(long value, long maxValue)
    {
        var pressed = Press(value);
        return pressed <= maxValue
            ? pressed
            : value;
    }

    /// <summary>
    /// The button as the puzzle writes it, e.g. <c>[*9]</c>.
    /// </summary>
    public override string ToString()
    {
        return Action switch
        {
            ButtonAction.Append => $"[{Digits}]",
            ButtonAction.Multiply => $"[*{Number}]",
            ButtonAction.Divide => $"[/{Number}]",
            ButtonAction.Replace => $"[{Digits}->{Replacement}]",
            ButtonAction.Octal => "[oct]",
            ButtonAction.Backspace => "[bksp]",
            _ => throw new UnreachableException($"unknown action {Action}"),
        };
    }
}
