<Query Kind="Statements" />

string[] lines = File.ReadAllLines("input.txt");
//lines = new[]{
//	"#####",
//	"#####",
//	"#####",
//	"#####",
//	"#####",
//	};
var trees =
	lines
	.SelectMany((line, row) => line.Select((ch, col) => (ch, row, col)))
	.Where(x => x.ch == '#')
	.Select(x => new { x.row, x.col })
	.ToHashSet();
var diags =
	trees
	.GroupBy(x => x.row - x.col);
int count = 0;
foreach (var diag in diags)
{
	var list = diag.ToList();
	for (int nw = 0; nw < list.Count; nw += 1)
	{
		for (int se = nw + 1; se < list.Count; se += 1)
		{
			if (trees.Contains(new { list[nw].row, list[se].col }) &&
				trees.Contains(new { list[se].row, list[nw].col }))
			{
				count += 1;
			}
		}
	}
}
count.Dump();


