using System.Runtime.InteropServices;

var lines = File.ReadLines("input.txt");
// lines = [
//     "A is at 10606,13707",
//     "B is +17,-161 from A",
//     "C is -91,+60 from D",
//     "E is at 10379,13888",
//     "G is +0,-0 from H",
//     "SHOVEL is between F and C",
//     "F is at 9960,13817",
//     "D is between E and B",
// ];

Dictionary<string, Location> byName = [];
Location Get(string name) =>
    CollectionsMarshal.GetValueRefOrAddDefault(byName, name, out _) ??= new() { Name = name };

foreach (var line in lines)
{
    var split = line.Split(' ');
    var location = Get(split[0]);
    if (split.Length == 4)
    {
        var xy = split[3].Split(',');
        location.Instruction = Instruction.At;
        location.X = int.Parse(xy[0]);
        location.Y = int.Parse(xy[1]);
    }
    else if (split.Length == 5)
    {
        var xy = split[2].Split(',');
        location.Instruction = Instruction.From;
        location.X = int.Parse(xy[0]);
        location.Y = int.Parse(xy[1]);
        location.A = Get(split[4]);
    }
    else if (split.Length == 6)
    {
        location.Instruction = Instruction.Between;
        location.A = Get(split[3]);
        location.B = Get(split[5]);
    }
    else throw new Exception();
}

var shovel = Get("SHOVEL");
shovel.Follow();
Console.WriteLine(shovel);

var x = Get("X");
x.Follow();
Console.WriteLine(x);

enum Instruction { None, At, From, Between }

sealed class Location
{
    public required string Name { get; init; }

    public Instruction Instruction { get; set; }

    // At: the coordinates; From: the delta
    public int X { get; set; }
    public int Y { get; set; }

    // From: the starting location (A); Between: both locations
    public Location? A { get; set; }
    public Location? B { get; set; }

    public override string ToString() => Instruction switch
    {
        Instruction.None => Name,
        Instruction.At => $"{Name} is at {X},{Y}",
        Instruction.From => $"{Name} is {X:+0;-0;0},{Y:+0;-0;0} from {A!.Name}",
        Instruction.Between => $"{Name} is between {A!.Name} and {B!.Name}",
        _ => throw new InvalidOperationException(),
    };

    public void Follow()
    {
        switch (Instruction)
        {
            case Instruction.None:
            default:
                throw new Exception();
            case Instruction.At:
                break;
            case Instruction.From:
                A!.Follow();
                X += A!.X;
                Y += A!.Y;
                Instruction = Instruction.At;
                A = null;
                break;
            case Instruction.Between:
                A!.Follow();
                B!.Follow();
                X = (A!.X + B!.X) / 2;
                Y = (A!.Y + B!.Y) / 2;
                Instruction = Instruction.At;
                A = null;
                B = null;
                break;
        }
    }
}
