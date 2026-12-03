Console.WriteLine(MathHelper.Max(3, 9));        // 9
Console.WriteLine(MathHelper.Max(3, 9, 5));     // 9
Console.WriteLine(MathHelper.Max(2.5, 1.7));    // 2,5

static class MathHelper
{
    public static int Max(int a, int b)
    {
        if (a > b) { return a; }
        else { return b; }
    }

    public static int Max(int a, int b, int c)
    {
        int firstMax = Max(a, b);
        return Max(firstMax, c);
    }

    public static double Max(double a, double b)
    {
        if (a > b) { return a; }
        else { return b; }
    }
}