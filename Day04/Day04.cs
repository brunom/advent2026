static int Len(string barcode)
{
    len_loop: for (int len = 1; len <= barcode.Length; ++len)
    {
        var instructions = Enumerable.Repeat('?', len).ToList();
        for (int i = 0; i < barcode.Length; ++i)
        {
            if (barcode[i] == '?')
                continue;
            else if (instructions[i % len] == '?')
                instructions[i % len] = barcode[i];
            else if(instructions[i % len] != barcode[i])
                continue len_loop;
        }
        return len;
    }
    return barcode.Length;
}

Console.WriteLine(File.ReadLines("input.txt").Sum(Len));
Console.WriteLine(Len(File.ReadAllText("input.txt").ReplaceLineEndings("")));
