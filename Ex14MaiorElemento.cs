// ============================================================
// EXERCÍCIO 14 - MAIOR ELEMENTO
// ============================================================

/*
    ENUNCIADO:
    =========
    Leia 10 números e informe:
    ● Maior valor
    ● Posição em que ele aparece
    
    OBJETIVOS DE APRENDIZADO:
    - Arrays
    - Laço FOR para preenchimento
    - Encontrar máximo
    - Rastrear posição
*/
public class Ex14MaiorElemento
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 14 - Maior Elemento");
        Console.WriteLine("======================================\n");
    
        // Criar array para armazenar os 10 números
        int[] numeros = new int[10];

        Console.WriteLine("Digite 10 números:");
        
        // Preencher o array
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Número {i + 1}: ");
            numeros[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Encontrar o maior
        int maior = numeros[0]; // Começar com o primeiro
        int posicao = 0;

        for (int i = 1; i < 10; i++)
        {
            if (numeros[i] > maior)
            {
                maior = numeros[i];
                posicao = i;
            }
        }

        Console.WriteLine($"\n✅ Maior valor: {maior}");
        Console.WriteLine($"✅ Posição: {posicao + 1}º número");
    }
}