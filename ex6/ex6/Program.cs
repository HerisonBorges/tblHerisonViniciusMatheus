public class Programa
{
    static void Main()
    {
        int[] numeros1 = { 1, 2, 3 };
        int[] numeros2 = (int[])numeros1.Clone();
        // 'clone ()', este metodo cria uma copia superficial do array, que é o suficiente para criar uma copia totalmente independente 
        numeros2[0] = 100;
        Console.WriteLine(numeros1[0]);
        Console.WriteLine(numeros2[0]);


        //pq o array numeros2 ta apontando pro array numeros1, o numeros2[0] muda tambem o numeros1[0] para 100

    }
}