int ball;
Console.WriteLine("Впишите кол-во полученных балло от 0 до 100:");
string? ballText = Console.ReadLine();
while (!(int.TryParse(ballText, out ball) && ball >= 0 && ball <= 100))
{
    Console.WriteLine("Введено некорректное значение. Пожалуста, повторите попытку:");
    ballText = Console.ReadLine();
}
string grade = ball switch
{
    >= 90 => "Отлично",
    >= 70 => "Хорошо",
    >= 50 => "Удовлетворительно",
    < 50 => "Не сдал"
};
Console.WriteLine(grade);