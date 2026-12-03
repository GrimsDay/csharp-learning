int[] scores = { 90, 75, 60, 88, 95 };
Console.WriteLine(Sum(scores));                 // 408
Console.WriteLine($"{Average(scores):F2}");     // 81,60

int[] small = { 5, 5, 6 };
Console.WriteLine(Sum(small));                  // 16
Console.WriteLine($"{Average(small):F2}");      // 5,33

static int Sum(int[] numbers)
{
    int summ = 0;
    for (int i = 0; i < numbers.Length; i++)
    {
            summ += numbers[i];
    }
    return summ;
}

static double Average(int[] numbers)
{
    return (double)Sum(numbers) / numbers.Length;
}