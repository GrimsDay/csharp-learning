int[] prices = { 120, 45, 300, 80 };

Greet("Андрей");
int doubled = Double(7);
Console.WriteLine(doubled);
PrintArray(prices);
int total = Sum(prices);
Console.WriteLine($"Сумма: {total}");
int cheapest = FindMin(prices);
Console.WriteLine($"Самая низкая цена: {cheapest}");

static void Greet(string name)
{
    Console.WriteLine($"Привет, {name}!");
}

static int Double(int number)
{
    return number * 2;
}

static void PrintArray(int[] numbers)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        Console.Write($"{numbers[i]} ");
    }
    Console.WriteLine();
}

static int Sum(int[] numbers)
{
    int summ = 0;
    for (int i = 0; i < numbers.Length; i++)
    {
        summ += numbers[i];
    }
    return summ;
}

static int FindMin(int[] numbers)
{
    int min = numbers[0];
    for (int i = 1; i < numbers.Length; i++)
    {
        if (numbers[i] < min)
        {
            min = numbers[i];
        }
    }
    return min;
}