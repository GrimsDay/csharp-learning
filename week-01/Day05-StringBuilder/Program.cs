using System.Diagnostics;
using System.Text;

// ===== Обычная строка =====
Stopwatch timer = Stopwatch.StartNew();

string text = "";
for (int i = 0; i < 100000; i++)
{
    text += i;
}

timer.Stop();
Console.WriteLine($"string:        {timer.ElapsedMilliseconds} мс");

// ===== StringBuilder =====
timer.Restart();

StringBuilder builder = new StringBuilder();
for (int i = 0; i < 100000; i++)
{
    builder.Append(i);
}
string result = builder.ToString();

timer.Stop();
Console.WriteLine($"StringBuilder: {timer.ElapsedMilliseconds} мс");