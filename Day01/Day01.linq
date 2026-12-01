<Query Kind="Statements" />

var table = new Dictionary<int, int>();
foreach (var line in File.ReadLines("input.txt"))
{
	int id = int.Parse(line);
	table.TryGetValue(id, out int count);
	count += 1;
	table[id] = count;
}
//table.Dump();
//table.OrderBy(x => x.Value).Dump();
table.OrderByDescending(x => x.Value).Take(3).Aggregate(1, (x, y) => x * y.Key).Dump();
table.OrderBy(x => x.Value).Take(3).Aggregate(1, (x, y) => x * y.Key).Dump();
