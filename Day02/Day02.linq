<Query Kind="Statements" />

string key = "roygbv";
string program;
program = "rybryb";

// part 2
program = string.Join("", program.OrderByDescending(x => (key.IndexOf(x) + key.Length - 1) % key.Length));

int total = 0;
int curr = 0;
foreach (var next in program)
{
	curr += 1;
	int distance = key.IndexOf(next) + key.Length - curr;
	distance %= key.Length;
	distance += 1;
	curr = key.IndexOf(next);
	total += distance;
}
total.Dump();

program.GroupBy(x => x).Select(g => new { g.Key, Count = g.Count() }).OrderBy(x => key.IndexOf(x.Key)).Dump();
