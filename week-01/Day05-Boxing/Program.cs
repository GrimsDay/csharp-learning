int number = 5;
object box = number;

number = 100;

Console.WriteLine(number);
Console.WriteLine(box);

int back = (int)box;
Console.WriteLine(back);
double wrong = (double)box;
Console.WriteLine(wrong);