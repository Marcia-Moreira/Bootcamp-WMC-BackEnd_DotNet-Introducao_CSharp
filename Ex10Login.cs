// ============================================================
// EXERCÍCIO 10 - LOGIN SIMPLES
// ============================================================

/*
    ENUNCIADO:
    =========
    Solicite usuário e senha.
    Enquanto a senha estiver incorreta, peça novamente.
    
    OBJETIVOS DE APRENDIZADO:
    - Loop WHILE com condição de saída
    - Validação de credenciais
    - Interação com usuário
    - Controle de tentativas
*/
public class Ex10Login
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🔐 Exercício 10 - Login");
        Console.WriteLine("======================================\n");

        // Definir usuário e senha corretos
        string usuarioCorreto = "admin";
        string senhaCorreta = "12345";

        // Variáveis para controle
        bool senhaCorretaDigitada = false;

        // Loop até a senha estar correta
        while (senhaCorretaDigitada == false)
        {
            Console.Write("Usuário: ");
            // Coalescência: ?? "" => Se for null, vira string vazia
            string usuario = Console.ReadLine() ?? "";
            // Supressão: ! => Diz "confia em mim, não vai ser null"
            // string usuario = Console.ReadLine()!;
            
            Console.Write("Senha: ");
            string senha = Console.ReadLine()!;

            // Verificar se usuário e senha estão corretos
            if (usuario == usuarioCorreto && senha == senhaCorreta)
            {
                Console.WriteLine("\n✅ Login realizado com sucesso!\n");
                Console.WriteLine("🎉 Bem-vindo ao sistema!\n");
                senhaCorretaDigitada = true; // Sai do loop
            }
            else
            {
                Console.WriteLine("\n❌ Usuário ou senha incorretos!");
                Console.WriteLine("⚠️  Tente novamente.\n");
            }
        }
    }
}