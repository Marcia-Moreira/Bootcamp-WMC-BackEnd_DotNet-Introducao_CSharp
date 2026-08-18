// ============================================================
// EXERCÍCIO 17 - ORDEM INVERSA
// ============================================================

/*
    ENUNCIADO:
    =========
    Leia 10 números e exiba-os na ordem inversa.
    
    EXEMPLO:
    Entrada: 1, 2, 3, 4, 5, 6, 7, 8, 9, 10
    Saída: 10, 9, 8, 7, 6, 5, 4, 3, 2, 1
    
    OBJETIVOS DE APRENDIZADO:
    - Laço FOR decrescente
    - Índices de array
    - Percorrer array ao contrário
*/
public class Ex17OrdemInversa
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 17 - Ordem Inversa");
        Console.WriteLine("======================================\n");
    
        int[] numeros = new int[10];

        Console.WriteLine("Digite 10 números:");
        
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Número {i + 1}: ");
            numeros[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("\n🔄 Ordem inversa:");
        
        // Loop de trás para frente
        for (int i = 9; i >= 0; i--)
        {
            Console.WriteLine(numeros[i]);
        }
    }
}