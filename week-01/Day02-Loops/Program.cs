int num;
Console.WriteLine("Введите число для умножения:");
string? numText = Console.ReadLine();
while (!(int.TryParse(numText, out num) && num >= 1 && num <= 10))
{
    Console.WriteLine("Введенное вами число не является корректным. Пожалуйста, введите еще раз:");
    numText = Console.ReadLine();
}
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{num} x {i} = {num * i}");
}