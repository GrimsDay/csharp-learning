int result = Divide(17, 5, out int remainder);
Console.WriteLine($"17 / 5 = {result}, остаток {remainder}");

static int Divide(int a, int b, out int remainder)
{
    remainder = a % b;    // вычисление 1: остаток → кладём в out-параметр
    return a / b;         // вычисление 2: целая часть → отдаём через return
}