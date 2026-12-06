int outside = 1;

if (outside > 0)
{
    int insideIf = 2;
    Console.WriteLine(outside);       // A
}
    Console.WriteLine(insideIf);       // B

Show(5, outside);

static void Show(int param, int outside)
{
    int local = 3;
    Console.WriteLine(param);         // C
    Console.WriteLine(local);         // D
    Console.WriteLine(outside);    // E
}

Console.WriteLine(local);          // F