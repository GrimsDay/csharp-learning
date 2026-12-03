int[] scores = { 90, 75, 60, 88, 95};
int summ = 0;
for (int i = 0; i < scores.Length; i++)
{
    Console.WriteLine($"Экзамен {i + 1}: {scores[i]}");
    summ += scores[i];
    
}
double avg = (double)summ / scores.Length;
Console.WriteLine($"Средний балл за экзамены - {avg:F2}");