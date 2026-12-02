namespace AdventOfCode.Helpers;

using System.IO;

public record struct ResourceStream(string FileName, Stream Stream) : IDisposable
{
    public static implicit operator (string FileName, Stream Stream)(ResourceStream value)
    {
        return (value.FileName, value.Stream);
    }

    public static implicit operator ResourceStream((string FileName, Stream Stream) value)
    {
        return new ResourceStream(value.FileName, value.Stream);
    }

    public void Dispose()
    {
        ((IDisposable)Stream).Dispose();
    }
}