int score = 10;
AddBonus(ref score);
Console.WriteLine(score);      // 15

static void AddBonus(ref int points)
{
    points = points + 5;
}