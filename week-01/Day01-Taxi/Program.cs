Console.WriteLine("Введите расстрояние поездки:");
string? distanceText = Console.ReadLine();

if (decimal.TryParse(distanceText, out decimal distance) && (distance > 0))
{
    Console.WriteLine("Введите количество пассажиров для поедки:");
    string? countText = Console.ReadLine();
    if (int.TryParse(countText, out int count) && (count >0) && (count < 5))
    {
        decimal start = 100;
        decimal distanceCounter = 30 * distance;
        decimal summ = start + distanceCounter;
        if (count > 2)
        {
            summ += 150;
            Console.WriteLine($"Итоговая сумма вашей поездки -, {summ:F2}");
        }
        else
        {
            Console.WriteLine($"Итоговая сумма вашей поездки -, {summ:F2}");
        }
    }
    else
    {
        Console.WriteLine("Количество пассажиров введенное вами, не соответствует условиям поездки.");
    }
}
else
{
    Console.WriteLine("Расстояние поездки может быть больше нуля");
}