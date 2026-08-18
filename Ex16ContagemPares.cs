// ============================================================
// EXERCÍCIO 16 - CONTAGEM DE PARES
// ============================================================

/*
    ENUNCIADO:
    =========
    Leia 20 números e informe quantos são pares.
    
    OBJETIVOS DE APRENDIZADO:
    - Contador
    - Módulo (%)
    - Laço FOR com condicional
*/
public class Ex16ContagemPares
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 16 - Contagem de Números Pares");
        Console.WriteLine("======================================\n");
    
        int contadorPares = 0;

        Console.WriteLine("Digite 20 números:");

        for (int i = 0; i < 20; i++)
        {
            Console.Write($"Número {i + 1}: ");
            int numero = Convert.ToInt32(Console.ReadLine());

            // Verificar se é par
            if (numero % 2 == 0)
            {
                contadorPares = contadorPares + 1;
            }
        }

        Console.WriteLine($"\n✅ Total de números pares: {contadorPares}\n");

    }
}