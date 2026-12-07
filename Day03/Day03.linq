<Query Kind="Statements" />

string[] lines = File.ReadAllLines("input.txt");
//lines = new[]{
//	".#...",
//	"....#",
//	".....",
//	"#....",
//	"...#.",
//};
//lines = new[]{
//	"#######",
//	"#######",
//	"#######",
//	"#######",
//	"#######",
//	"#######",
//	"#######",
//};


var trees =
	lines
	.SelectMany((line, row) => line.Select((ch, col) => (ch, row, col)))
	.Where(x => x.ch == '#')
	.Select(x => new { x.row, x.col })
	.ToHashSet();

{
	var diags =
		trees
		.GroupBy(x => x.row - x.col);

	int count1 = 0;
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
					count1 += 1;
				}
			}
		}
	}
	count1.Dump();
}

{
	int count2 = 0;
	foreach(var treeA in trees)
	{
		foreach (var treeB in trees)
		{
			if (treeA == treeB)
				continue;

			var treeC = new
			{
				row = treeA.row + (treeA.col - treeB.col),
				col = treeA.col - (treeA.row - treeB.row),
			};
			var treeD = new
			{
				row = treeB.row + (treeA.col - treeB.col),
				col = treeB.col - (treeA.row - treeB.row),
			};
			if (trees.Contains(treeC) &&
				trees.Contains(treeD))
			{
				count2 += 1;
			}
		}
	}
	(count2 / 4).Dump();
}
