// ============================================================
// EXERCÍCIO 09 - SOMA DOS NÚMEROS PARES
// ============================================================

/*
    ENUNCIADO:
    =========
    Calcule a soma de todos os números pares entre 1 e 100.
    
    EXEMPLO:
    2 + 4 + 6 + ... + 100 = 2550
    
    OBJETIVOS DE APRENDIZADO:
    - Operador de módulo (%)
    - Condicional IF dentro do loop
    - Acumulador (soma)
    - Números pares
*/
public class Ex09SomaPares
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("➕ Exercício 09 - Soma dos Números Pares");
        Console.WriteLine("======================================\n");

        // Acumulador: variável acumuladora
        int soma = 0;

        // Loop com condição verificar se é par
        Console.WriteLine("📊 Somando os números pares de 1 a 100:");
        Console.WriteLine("------------------------------");

        for (int i = 1; i <=100; i++)
        {
            if (i % 2 == 0) // Pra ser par o módulo tem que ser zero
            {
                soma += i; // Acumula soma = soma + i

                if (i < 100)
                {
                    Console.Write($"{i} + ");
                }
                else
                {
                    // Se for depois do 100 não terá o +
                    Console.Write($"{i}");
                }
            }
            // Para organizar de 20 em 20 por linha: módulo
            if (i % 20 == 0)
            {
                Console.WriteLine(); // Para pular para próxima linha
            }
        }
        
        
        Console.WriteLine($" = {soma}");
        // Resultado:
        
        Console.WriteLine("----------------------------------------------------");
        Console.WriteLine($"\n✅ Soma de todos os pares de 1 a 100: {soma}");

        Console.WriteLine("");
        Console.WriteLine("");


   }
}


// Console.WriteLine("");