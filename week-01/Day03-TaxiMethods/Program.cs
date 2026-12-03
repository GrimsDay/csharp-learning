using System.Runtime.ConstrainedExecution;

int distance = ReadNumber(1, 500);                  // сюда попадёт километраж
int passengers = ReadNumber(1, 4);                  // сюда — пассажиры
decimal fare = CalculateFare(distance, passengers); // передаём то, что лежит в переменных
Console.WriteLine($"Сумма поездки - {fare:F2}");                    // вывести

static int ReadNumber(int min, int max)
{
    int number;
    Console.WriteLine($"Введите число от {min} до {max}");
    string? text = Console.ReadLine();
    while (!(int.TryParse(text, out number) && number >= min && number <= max))
    {
        Console.WriteLine("Вы ввели некорректное число. Пожлалуйста, повторите ввод");
        text = Console.ReadLine();
    }
    return number;
}
static decimal CalculateFare(int distance, int passengers)
{
    decimal final = 100;
    int tax = 30 * distance;
    if (passengers > 2)
    {
        final += 150;
    }
    return final += tax;
}