using System.Security.Cryptography;

Console.WriteLine(IsAdult(25));   // True
Console.WriteLine(IsAdult(18));   // True
Console.WriteLine(IsAdult(17));   // False

static bool IsAdult(int age)
{
    return age >= 18;
    
}