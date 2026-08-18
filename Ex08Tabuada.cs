// ============================================================
// EXERCÍCIO 08 - TABUADA
// ============================================================

/*
    ENUNCIADO:
    =========
    Solicite um número e exiba sua tabuada de 1 a 10.
    
    EXEMPLO:
    Entrada: 5
    Saída:
    5 × 1 = 5
    5 × 2 = 10
    ...
    5 × 10 = 50
    
    OBJETIVOS DE APRENDIZADO:
    - Multiplicação
    - Formatação de tabela
    - Alinhamento de colunas
*/
using System.Reflection;

public class Ex08Tabuada
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 08 - Tabuada");
        Console.WriteLine("======================================\n");
    
        Console.Write("Digite um número para ver sua tabuada: ");
        int numero = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"\nTabuada do {numero}:");
        Console.WriteLine("============================");

        // Loop de 1 a 10 posições da tabuada:
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{numero} x {i, 2} = {numero * i,3}");
        }
        Console.WriteLine("============================");
    
    }
}