Console.WriteLine(Max3(3, 9, 5));   // 9
Console.WriteLine(Max3(7, 2, 1));   // 7
Console.WriteLine(Max3(1, 2, 8));   // 8

static int Max3(int a, int b, int c)
{
    int firstMax = Max(a, b);
    return Max(firstMax, c);
}

static int Max(int x, int y)
{
    if (x > y)
    {
        return x;
    }
    else
    {
        return y;
    }
}