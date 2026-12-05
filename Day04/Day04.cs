static int Len(string barcode)
{
    grow:
    for (char[] instructions = ['?'];
         instructions.Length < barcode.Length;
         instructions = [.. Enumerable.Repeat('?', instructions.Length + 1)])
    {
        for (int i = 0; i < barcode.Length; ++i)
        {
            char c = barcode[i];
            ref char slot = ref instructions[i % instructions.Length];
            if (c == '?')
                continue;
            else if (slot == '?')
                slot = c;
            else if (slot != c)
                continue grow;
        }
        return instructions.Length;
    }
    return barcode.Length;
}

Console.WriteLine(File.ReadLines("input.txt").Sum(Len));
Console.WriteLine(Len(File.ReadAllText("input.txt").ReplaceLineEndings("")));
