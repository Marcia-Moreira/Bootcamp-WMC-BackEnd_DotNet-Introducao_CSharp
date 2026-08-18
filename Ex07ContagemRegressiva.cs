// ============================================================
// EXERCÍCIO 07 - CONTAGEM REGRESSIVA
// ============================================================

/*
    ENUNCIADO:
    =========
    Mostre os números de 50 até 1.
    
    OBJETIVOS DE APRENDIZADO:
    - Loop FOR decrescente
    - Operador de decremento (--)
    - Contagem regressiva
*/

public class Ex07ContagemRegressiva
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 07 - Contagem Regressiva");
        Console.WriteLine("======================================\n");
    
        Console.WriteLine("Contagem regressiva de 50 até 1:");
        Console.WriteLine("---------------------------------------");

        for (int i = 50; i >= 1; i--)
        {
            Console.Write($"{i:D2} ");

            if (i % 10 == 0 && i != 50)
            {
                // Pra pular linha de 10 em 10
                Console.WriteLine("");
            }
        }
        Console.WriteLine("\n---------------------------------------\n");
        Console.WriteLine("🎆 Feliz Ano Novo! 🎇\n");
    
    }
}