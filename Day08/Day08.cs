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
    while (seed.Length <= ori)
    {
        long cursor = seed.Length;
        for (long step = 1; ; ++step)
        {
            if (cursor + step <= ori)
            {
                cursor += step;
            }
            else
            {
                ori = step + step - 2 - (ori - cursor);
                break;
            }
        }
    }
    Console.Write(seed[(int)ori]);
}
Console.WriteLine();

Write(start - 1, start - 1 + length - 1);
Console.WriteLine();

// Writes positions from..to inclusive, in that order (from > to: backwards).
// Step 0 is the seed; the steps covering the interval are consecutive.
void Write(long from, long to)
{
    long dir = from <= to ? 1 : -1;
    for (long step = StepOf(from); ; step += dir)
    {
        long first = StepFirst(step);
        long last = StepLast(step);
        // The part of from..to that this step wrote.
        long pieceFrom = Math.Clamp(from, first, last);
        long pieceTo = Math.Clamp(to, first, last);
        if (step == 0)
        {
            for (long i = pieceFrom; i != pieceTo + dir; i += dir)
                Console.Write(seed[(int)i]);
        }
        else
        {
            // Mirroring both ends reverses the direction by itself.
            Write(Mirror(step, first, pieceFrom),
                  Mirror(step, first, pieceTo));
        }
        if (pieceTo == to)
            break;
    }
}

// A step writes StepFirst(step)..StepLast(step); step 0 is the seed.
long StepFirst(long step) =>
    step == 0 ? 0 : seed.Length + step * (step - 1) / 2;

long StepLast(long step) => seed.Length + step * (step + 1) / 2 - 1;

// A step copies position p from step+step-2-(p-first),
// where first = StepFirst(step).
static long Mirror(long step, long first, long p) =>
    step + step - 2 - (p - first);

// Inverse of StepFirst: the step that wrote position p.
// Largest step with step*(step-1)/2 <= q, q = p - L:
// step^2 - step - 2q <= 0  =>  step <= (1 + sqrt(1 + 8q)) / 2.
long StepOf(long p) =>
    p < seed.Length ? 0 : (1 + Isqrt(1 + 8 * (p - seed.Length))) / 2;

// Exact floor(sqrt(n)): double estimate, then integer correction.
static long Isqrt(long n)
{
    long r = (long)Math.Sqrt(n);
    while (r * r > n)
        --r;
    while ((r + 1) * (r + 1) <= n)
        ++r;
    return r;
}
