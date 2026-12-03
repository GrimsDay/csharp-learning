int[] scores = { 90, 75, 60, 88, 95 };
PrintArray(scores);                  // 90 75 60 88 95
Console.WriteLine(FindMax(scores));  // 95

int[] temps = { -5, -12, -3, -8 };
PrintArray(temps);                   // -5 -12 -3 -8
Console.WriteLine(FindMax(temps));   // -3

static void PrintArray(int[] numbers)
{
    for(int i = 0; i < numbers.Length; i++)
    {
        Console.Write($"{numbers[i]} ");
    }
    Console.WriteLine();
}

static int FindMax(int[] numbers)
{
    int answer = numbers[0];
    for(int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] > answer)
        answer = numbers[i];
    }
    return answer;

}