int? a = ParseOrNull("42");
int? b = ParseOrNull("абв");

Console.WriteLine(a ?? -1);   // 42
Console.WriteLine(b ?? -1);   // -1, потому что b — null

static int? ParseOrNull(string text)
{
    if (int.TryParse(text, out int number))
    {
        return number;    // получилось — отдаём число
    }
    else
    {
        return null;      // не получилось — отдаём «ничего»
    }
}