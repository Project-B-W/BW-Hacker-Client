public sealed class CollectedFile
{
    public CollectedFile(string fileName, string risk, int value, int size)
    {
        FileName = fileName;
        Risk = risk;
        Value = value;
        Size = size;
    }

    public string FileName { get; }

    public string Risk { get; }

    public int Value { get; }

    public int Size { get; }
}
