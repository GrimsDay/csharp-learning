int ball;
Console.WriteLine("Введите количество баллов:");
string? ballText = Console.ReadLine();
while (!(int.TryParse(ballText, out ball) && ball >= 0 && ball <= 100))
{
   Console.WriteLine("неверно, введите ещё раз"); 
   ballText = Console.ReadLine();
}
if (ball >= 90)
{
    Console.WriteLine("Отлично");
}
else if (ball >=70)
{
    Console.WriteLine("Хорошо");
}
else if (ball >= 50)
{
    Console.WriteLine("Удовлетворительно");
}
else
{
    Console.WriteLine("Не сдал");
}