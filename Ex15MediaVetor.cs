// ============================================================
// EXERCÍCIO 15 - MÉDIA DE UM VETOR
// ============================================================

/*
    ENUNCIADO:
    =========
    Leia 8 notas e calcule a média.
    
    EXEMPLO:
    Notas: 7, 8, 9, 6, 10, 5, 8, 7
    Média: (7+8+9+6+10+5+8+7) / 8 = 7.5
    
    OBJETIVOS DE APRENDIZADO:
    - Arrays de double
    - Soma de elementos
    - Cálculo de média
    - Formatação de resultados
*/
public class Ex15MediaVetor
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 15 - Média de um Vetor");
        Console.WriteLine("======================================\n");
    
        // Array para armazenar as 8 notas
        double[] notas = new double[8];
        double soma = 0;

        Console.WriteLine("Digite as 8 notas:");
        
        for (int i = 0; i < 8; i++)
        {
            Console.Write($"Nota {i + 1}: ");
            notas[i] = Convert.ToDouble(Console.ReadLine());
            soma = soma + notas[i];
        }

        // Calcular a média
        double media = soma / 8;

        Console.WriteLine($"\n✅ Média das notas: {media:F2}\n");

    }
}