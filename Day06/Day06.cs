using System.Runtime.InteropServices;

var lines = File.ReadLines("input.txt");
// lines =
// [
//     "7-8",
//     "6-9,8",
//     "1-4,6",
//     "5-7,6,2",
//     "9-2,4",
//     "3-1",
//     "8-3",
// ];

// only used while parsing, to turn ids into instances
Dictionary<string, Light> byId = [];
Light Get(string id) =>
    CollectionsMarshal.GetValueRefOrAddDefault(byId, id, out _) ??= new() { Id = id };

foreach (var line in lines)
{
    var split = line.Split('-');
    var light = Get(split[0]);
    foreach (var id in split[1].Split(','))
    {
        var other = Get(id);
        light.Neighbors.Add(other);
        other.Neighbors.Add(light);
    }
}

// lights sorted by grade, ties broken by id
SortedDictionary<(int grade, string id), Light> inverse = [];
foreach (var light in byId.Values)
{
    inverse.Add(light.Key, light);
}

while (true)
{
    var border = inverse.Values.TakeWhile(x => x.Neighbors.Count <= 3).ToList();
    if (border.Count == 1)
    {
        Console.WriteLine(border[0].Id);
        break;
    }
    foreach (var light in border)
    {
        foreach (var other in light.Neighbors)
        {
            inverse.Remove(other.Key);
            other.Neighbors.Remove(light);
            inverse.Add(other.Key, other);
        }
        inverse.Remove(light.Key);
    }
}

sealed class Light
{
    public required string Id { get; init; }
    public HashSet<Light> Neighbors { get; } = [];

    // sort key in inverse: by grade, ties broken by id
    public (int grade, string id) Key => (Neighbors.Count, Id);
}
