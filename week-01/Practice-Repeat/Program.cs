using System.Text;

Console.WriteLine(Repeat("ab", 3));     // ababab
Console.WriteLine(Repeat("=-", 5));     // =-=-=-=-=-
Console.WriteLine(Repeat("x", 0));      // пустая строка

static string Repeat(string text, int count)
{
    StringBuilder builder = new StringBuilder();
    for (int i = 0; i < count; i++)
    {
        builder.Append(text);
    }
    return builder.ToString();
}