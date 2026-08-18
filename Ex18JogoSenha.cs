// ============================================================
// EXERCÍCIO 18 - JOGO DA SENHA
// ============================================================

/*
    ENUNCIADO:
    =========
    Gere um número aleatório entre 1 e 100.
    Informe ao usuário se o número digitado é maior ou menor
    que o número sorteado até que ele acerte.
    
    OBJETIVOS DE APRENDIZADO:
    - Números aleatórios (Random)
    - Loop com múltiplas condições
    - Feedback condicional (maior/menor)
    - Contador de tentativas
*/
public class Ex18JogoSenha
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 18 - Jogo de Senha");
        Console.WriteLine("======================================\n");
    
        // Gerar número aleatório entre 1 e 100
        Random random = new Random();
        int numeroSorteado = random.Next(1, 101);

        int palpite;
        int tentativas = 0;

        Console.WriteLine("🎮 Adivinhe o número entre 1 e 100!");

        // Loop até acertar
        while (true)
        {
            Console.Write("\nDigite seu palpite: ");
            palpite = Convert.ToInt32(Console.ReadLine());
            tentativas = tentativas + 1;

            if (palpite == numeroSorteado)
            {
                Console.WriteLine($"\n🎉 PARABÉNS! Você acertou em {tentativas} tentativas!\n");
                Console.WriteLine($"✅ O número era {numeroSorteado}!\n");
                break; // Sai do loop
            }
            else if (palpite < numeroSorteado)
            {
                Console.WriteLine("⬆️  O número é MAIOR que isso.");
            }
            else
            {
                Console.WriteLine("⬇️  O número é MENOR que isso.");
            }
        }
    }
}