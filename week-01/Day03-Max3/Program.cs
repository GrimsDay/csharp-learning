Console.WriteLine(Max3(3, 9, 5));   // 9
Console.WriteLine(Max3(7, 2, 1));   // 7
Console.WriteLine(Max3(1, 2, 8));   // 8

static int Max3(int a, int b, int c)
{
    int firstMax = Max(a, b);
    
       // шаг 1: большее из первых двух
 if (firstMax > Max)
    {
        return firstMax;
    }
    else
    {
        return Max;
    }   // шаг 2: сравнить firstMax с c — тоже через Max
    // шаг 3: вернуть результат
}
static int Max(int min, int max)
    {
        int number;
        if (min > max)
        {
            return min; 
        }
        else
        {
            return max;
        }
    }