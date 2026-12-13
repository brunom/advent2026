var lines = File.ReadAllLines("input.txt");
string seed = lines[0]["Seed: ".Length..];
int start = int.Parse(lines[1]["Password start: ".Length..]);
int length = int.Parse(lines[2]["Password length: ".Length..]);

// seed = "abcde";
// start = 60;
// length = 8;

char[] arr = new char[start + length];
seed.CopyTo(arr);

int cursor = seed.Length;
step_for: for (int step = 1; ; ++step)
{
    for (int i = 0; i < step; ++i)
    {
        if (cursor == arr.Length)
            break step_for;
        arr[cursor++] = arr[step + step - 2 - i];
    }
}
Console.WriteLine(arr, start - 1, length);
"".ToString();