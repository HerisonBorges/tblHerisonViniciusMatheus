using System;

class Program
{
    static void Main()
    {
        string s1 = "Olá";
        string s2 = "Olá";
        string s3 = new string("Olá");
        Console.WriteLine(s1 == s2);
        Console.WriteLine(s1 == s3);
        Console.WriteLine(object.ReferenceEquals(s1, s2));
        Console.WriteLine(object.ReferenceEquals(s1, s3));


        // a comparação == para strings é sobrecarregada para comparar o conteúdo das strings, e não suas referências na memória.

        // object.ReferenceEquals(s1, s3) pode ser false porque s3 é uma nova instância criada na memória, diferente do objeto referenciado por s1, mesmo que tenham o mesmo conteúdo.
    }
}
