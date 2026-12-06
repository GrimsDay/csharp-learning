int number = 10;
int[] numbers = { 10 };
string text = "привет";

ChangeNumber(number);
ChangeArray(numbers);
ChangeText(text);

Console.WriteLine(number);
Console.WriteLine(numbers[0]);
Console.WriteLine(text);

static void ChangeNumber(int n)
{
    n = 99;
}

static void ChangeArray(int[] arr)
{
    arr[0] = 99;
}

static void ChangeText(string s)
{
    s = "пока";
}