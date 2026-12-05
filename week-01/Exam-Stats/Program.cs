int exams = ReadNumber(1, 10);
int[] scores = new int[exams];

for (int i = 0; i < scores.Length; i++)
{
    Console.WriteLine($"Введите результат за экзамен {i + 1}:");
    scores[i] = ReadNumber(0, 100);
}

PrintArray(scores);
int max = FindMax(scores);
Console.WriteLine($"Максимальный балл - {max}");
double avg = Average(scores);
Console.WriteLine($"Средний результат - {avg:F2}");

static void PrintArray(int[] numbers)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        Console.Write($"{numbers[i]} ");
    }
    Console.WriteLine();
}

static int ReadNumber(int min, int max)
{
    int number;
    Console.WriteLine($"Введите число от {min} до {max}");
    string? numberText = Console.ReadLine();
    while (!(int.TryParse(numberText, out number) && number <= max && number >= min))
    {
        Console.WriteLine("Введенный результат некорректен. Пожалуйста, повторите ввод:");
        numberText = Console.ReadLine();
    }
    return number;
}

static int FindMax(int[] numbers)
{
    int max = numbers[0];
    for (int i = 1; i < numbers.Length; i++)
    {
        if (max < numbers[i])
        {
            max = numbers[i];
        }
    }
    return max;
}


static double Average(int[] numbers)
{
    int summ = 0;
    double final;
    for (int i = 0; i < numbers.Length; i++)
    {
        summ += numbers[i];
    }
    return (double)summ / numbers.Length;
}
