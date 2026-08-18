// ============================================================
// EXERCÍCIO 11 - SOMA ATÉ DIGITAR ZERO
// ============================================================

/*
    ENUNCIADO:
    =========
    Leia números inteiros.
    Quando o usuário digitar zero, encerre o programa
    mostrando a soma dos valores digitados.
    
    OBJETIVOS DE APRENDIZADO:
    - Loop DO-WHILE
    - Condição de parada
    - Acumulação com validação
*/
public class Ex11SomaAteZero
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 11 - Soma até digitar Zero");
        Console.WriteLine("======================================\n");
    
        int soma = 0;
        int numero;

        Console.WriteLine("Digite números para somar (digite 0 para parar):\n");

        // Loop infinito até digitar 0
        while (true)
        {
            Console.Write("Número: ");
            numero = Convert.ToInt32(Console.ReadLine());

            if (numero == 0)
            {
                break; // Sai do loop
            }

            soma = soma + numero;
        }
        Console.WriteLine($"\n✅ Soma total: {soma}");
    }
}