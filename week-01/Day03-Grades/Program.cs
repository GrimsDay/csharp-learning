int first = ReadNumber(0, 100);
int second = ReadNumber(0, 100);
int third = ReadNumber(0, 100);
double avg = Average(first, second, third);
string grade = GetGrade(avg);
Console.WriteLine($"Средний балл: {avg:F2} - {grade}");

static int ReadNumber(int min, int max)
{
    int number;
    Console.WriteLine($"Введите оценку за экзамен от {min} до {max}");
    string? numText = Console.ReadLine();
    while (!(int.TryParse(numText, out number) && number >= min && number <= max))
    {
        Console.WriteLine("Введено неверное значение. Повторите попытку ввода");
        numText = Console.ReadLine();
    }
    return number;
}

static double Average(double a, double b, double c)
{
    return (a + b + c) / 3;
}

static string GetGrade(double score)
{
    if (score >= 90)
    {
        return "Отлично";
    }
    else if (score >= 70)
    {
        return "Хорошо";
    }
    else if (score >= 50)
    {
        return "Удовлетворительно";
    }
    else
    {
        return "Не сдал";
    }
}   