int goal = ReadNumber(100, 10000);
int depositCount = CountDeposits(goal, out int total);
Console.WriteLine($"Цель достигнута за {depositCount} взноса");
Console.WriteLine($"Накоплено: {total}");

static int ReadNumber(int min, int max)
{
    int number;
    Console.WriteLine($"Введите сумму от {min} до {max}:");
    string? numberText = Console.ReadLine();
    while (!(int.TryParse(numberText, out number) && number >= min && number <= max))
    {
        Console.WriteLine("Введено некорректное число. Введите его заново:");
        numberText = Console.ReadLine();
    }
    return number;
}

static int CountDeposits(int goal, out int total)
{
    int count = 0;
    total = 0;
    while (total < goal)
    {
        int deposit = ReadNumber(1, 1000);
        total += deposit;
        count += 1;
    }
    return count;
}