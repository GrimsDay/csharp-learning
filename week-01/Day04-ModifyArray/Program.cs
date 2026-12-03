int[] scores = { 10, 20, 30 };
PrintArray(scores);

DoubleAll(scores);
PrintArray(scores);

ReplaceWithZeros(scores);
PrintArray(scores);

static void PrintArray(int[] numbers)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        Console.Write($"{numbers[i]} ");
    }
    Console.WriteLine();
}

static void DoubleAll(int[] numbers)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        numbers[i] = numbers[i] * 2;
    }
}

static void ReplaceWithZeros(int[] numbers)
{
    numbers = new int[] { 0, 0, 0 };
}