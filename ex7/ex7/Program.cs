/*Tipo de valor quando tem são atribuidas a outras variáveis, passam uma cópia do valor.
            Exemplo:
                int num1 = 10;
int num2 = num1; // num2 recebe uma cópia do valor de num1
num2 = 20; // Alterar num2 não afeta num1
Console.WriteLine(num1); // Saída: 10
Console.WriteLine(num2); // Saída: 20
//Tipo de referência quando são atribuídas a outras variáveis, passam uma referência ao valor. Quando a segunda variável é alterada, a primeira também é afetada.
            Exemplo:
                int[] arr1 = { 1, 2, 3 };
int[] arr2 = arr1; // arr2 recebe uma referência ao array arr1
arr2[0] = 10; // Alterar arr2 afeta arr1
Console.WriteLine(arr1[0]); // Saída: 10
*/