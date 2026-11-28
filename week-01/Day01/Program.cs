Console.WriteLine("Напиши сумму в рублях:");
string? text = Console.ReadLine();
if ( decimal.TryParse(text, out decimal money))
{
    Console.WriteLine($"Рублей: {money}");
    Console.WriteLine("Введите курс доллара:");
    string? rateText = Console.ReadLine();
    if (decimal.TryParse( rateText, out decimal rate) && (rate > 0))
    {
        decimal dollars  = money / rate;
        Console.WriteLine($"{money} ₽ = {dollars:F2} $");
  
    }
    else
    {
        Console.WriteLine("Курс должен быть положительным числом");
    }
}
else
{
    Console.WriteLine("Сумма должна быть числом");
}