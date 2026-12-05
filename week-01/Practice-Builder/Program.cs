using System.Text;

Console.WriteLine(MakeLine("-", 10));
Console.WriteLine(MakeLine("*", 5));
Console.WriteLine(MakeLine("=", 0));

static string MakeLine(string symbol, int length)
{
    StringBuilder builder = new StringBuilder();

    for (int i = 0; i < length; i++)
    {
        builder.Append(symbol);
    }
    string text = builder.ToString();

    return text;
}