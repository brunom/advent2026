var lines = File.ReadAllLines("input.txt");
string seed = lines[0]["Seed: ".Length..];
long start = long.Parse(lines[1]["Password start: ".Length..]);
long length = long.Parse(lines[2]["Password length: ".Length..]);

// seed = "abcde";
// start = 60;
// length = 8;

{
    char[] arr = new char[start + length];
    seed.CopyTo(arr);

    long cursor = seed.Length;
step_for: for (long step = 1; ; ++step)
    {
        for (long i = 0; i < step; ++i)
        {
            if (cursor == arr.Length)
                break step_for;
            arr[cursor++] = arr[step + step - 2 - i];
        }
    }
    Console.WriteLine(arr, (int)start - 1, (int)length);
}

start += 100000000000000;

for (long pos = start - 1; pos < start - 1 + length; ++pos)
{
    long ori = pos;
new_ori: while (seed.Length <= ori)
    {
        long cursor = seed.Length;
        for (long step = 1; ; ++step)
        {
            if (cursor + step < ori)
            {
                cursor += step;
            }
            else
            {
                for (long i = 0; i < step; ++i)
                {
                    if (cursor == ori)
                    {
                        ori = step + step - 2 - i;
                        continue new_ori;
                    }
                    ++cursor;
                }
            }
        }
    }
    Console.Write(seed[(int)ori]);
}
Console.WriteLine();
