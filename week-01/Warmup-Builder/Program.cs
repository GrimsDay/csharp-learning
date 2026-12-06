using System.Text;

Console.WriteLine(NumbersLine(5));   // 1 2 3 4 5
Console.WriteLine(NumbersLine(3));   // 1 2 3
Console.WriteLine(NumbersLine(0));   // пустая строка

static string NumbersLine(int count)
{
    StringBuilder builder = new StringBuilder();
    for (int i = 1; i <= count; i++)
    {
        builder.Append($"{i} ");
    }
    return builder.ToString();
}