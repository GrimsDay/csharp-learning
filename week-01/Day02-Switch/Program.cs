int day;
Console.WriteLine("Введите число от 1 до 7:");
string? dayText = Console.ReadLine();
while (!(int.TryParse(dayText, out day) && day >= 1 && day <= 7))
{
    Console.WriteLine("Введено некорректное значение. Пожалуйста, введите повторно");
    dayText = Console.ReadLine();
}
switch (day)
{
    case 1:
        Console.WriteLine("Понедельник");
        break;
    case 2:
        Console.WriteLine("Вторник");
        break;
    case 3:
        Console.WriteLine("Среда");
        break;
    case 4:
        Console.WriteLine("Четверг");
        break;
    case 5:
        Console.WriteLine("Пятница");
        break;
    case 6:
        Console.WriteLine("Суббота");
        break;
    case 7:
        Console.WriteLine("Воскресенье");
        break;
    default:
        Console.WriteLine("Нет такого дня");
        break;
}