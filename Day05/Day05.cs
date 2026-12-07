using System.Text.RegularExpressions;

int press(int value, string button)
{
    if (Regex.Match(button, "->"))
    {
        return 42;
    }
}
var input = File.ReadAllText("input.txt");
input = "[9] [*9] [/2] [1->9] [oct] [bksp]";

var buttons = input.Split();
