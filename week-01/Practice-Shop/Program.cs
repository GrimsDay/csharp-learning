int[] prices = { 120, 45, 300, 80 };
PrintPrices(prices);
int max = expensiveCount(prices, 100);
Console.WriteLine($"Цен, дороже заданного порога - {max}");
double avg = Average(prices);
Console.WriteLine($"Средняя цена из выборки - {avg:F2}");
LowerPrices(prices, 20);
PrintPrices(prices);

static void PrintPrices(int[] numbers)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        Console.Write($"{numbers[i]} ");
    }
    Console.WriteLine();
}

static int expensiveCount(int[] numbers, int max)
{
    int count = 0;
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] > max)
        {
            count += 1;
        }
    }
    return count;
}

static double Average(int[] numbers)
{
    int summ = 0;
    for (int i = 0; i < numbers.Length; i++)
    {
        summ += numbers[i];
    }
    return (double)summ / numbers.Length;
}

static void LowerPrices(int[] numbers, int min)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        numbers[i] -= min;
    }

}
