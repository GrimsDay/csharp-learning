Console.WriteLine("Введите стоимость товара в рублях");
string? priceText = Console.ReadLine();

if (decimal.TryParse(priceText, out decimal price) && (price > 0))
{
    Console.WriteLine("Введите кол-во товаров");
    string? countText = Console.ReadLine();
        if (int.TryParse(countText, out int count) && (count > 0))
    {
        decimal summ = price * count;
            if (summ > 5000)
        {
            summ *= 0.9m;
            Console.WriteLine($"Ваша сумма с учетом скидки -, {summ:F2}");
        }
            else
        {
            Console.WriteLine($"Сумма покупки 5000 ₽ или меньше, скидки не будет. Сумма к оплате - {summ:F2}");
        }
    }
        else
    {
        Console.WriteLine("Количество товаров может быть только целым положительным числом");
    }
}
else
{
    Console.WriteLine("Сумма товара может быть только положительным числом");
}