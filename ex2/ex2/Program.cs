using System;
public class Pessoa
{
    public string Nome { get; set; }

    public Pessoa(string nome)
    {
        Nome = nome;
    }
}

public class Program
{
    public static void Main()
    {
        Pessoa pessoa1 = new Pessoa("Alice");
        Console.WriteLine($"Pessoa 1 (Inicial): {pessoa1.Nome}");

        Pessoa pessoa2 = pessoa1;
        Console.WriteLine($"Pessoa 2 (Cópia da referência): {pessoa2.Nome}");

        pessoa2.Nome = "Bia";

        Console.WriteLine($"Pessoa 2 (Após alteração): {pessoa2.Nome}");

        Console.WriteLine($"Pessoa 1 (Final): {pessoa1.Nome}");

    }
}
