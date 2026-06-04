public sealed class CollectedFile
{
    public CollectedFile(int value, int size)
    {
        Value = value;
        Size = size;
    }

    public int Value { get; }

    public int Size { get; }
}
