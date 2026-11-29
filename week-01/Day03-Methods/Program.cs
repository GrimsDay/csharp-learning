PrintTable(2);
PrintSeparator("=", 20);
PrintTable(5);
PrintSeparator("*", 5);
PrintTable(9);

static void PrintTable(int number)
{
    for (int i = 1; i <= 10; i++)
    {
        Console.WriteLine($"{number} x {i} = {number * i}");
    }
}

static void PrintSeparator(string line, int count)
{
    for (int i = 0; i < count; i++)
    {   
        
        Console.Write(line);
        
    }
    Console.WriteLine();
}