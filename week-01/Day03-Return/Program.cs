int day = ReadNumber(1, 7);
Console.WriteLine($"Вы выбрали день {day}");

static int ReadNumber(int min, int max)
{
    int number;
    Console.WriteLine($"Введите число от {min} до {max}");
    string? text = Console.ReadLine();

    while (!(int.TryParse(text, out number) && number >= min && number <= max))
    {
        Console.WriteLine("Введенное число не соответствует критериям. Пожалуйста, повторите ввод:");
        text = Console.ReadLine();
        
    }
    return number;
}