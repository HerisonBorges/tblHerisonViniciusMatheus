using System;

class Program
{
    static void Main()
    {
        int num = 1;
        int num2 = num;
        num = 2;

        Console.WriteLine(num);
        Console.WriteLine(num2);
        Console.WriteLine(num);
    }
}
