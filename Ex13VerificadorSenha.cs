// ============================================================
// EXERCÍCIO 13 - VERIFICADOR DE SENHA
// ============================================================

/*
    ENUNCIADO:
    =========
    Solicite uma senha.
    Informe se ela possui pelo menos 8 caracteres.
    
    OBJETIVOS DE APRENDIZADO:
    - Validação de strings
    - Propriedades da string
    - Condicionais simples
*/
public class Ex13VerificadorSenha
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 13 - Verificador de Senha");
        Console.WriteLine("======================================\n");
    
        Console.Write("Crie uma senha de pelo ao menos 8 dígitos: ");
        // Coalescência: ?? "" => Se for null, vira string vazia
        string senha = Console.ReadLine() ?? "";
        // Supressão: ! => Diz "confia em mim, não vai ser null"
        // string senha = Console.ReadLine()!;

        // Verificar se a senha tem pelo menos 8 caracteres
        if (senha.Length >= 8)
        {
            Console.WriteLine("\n✅ Senha válida! Possui 8 ou mais caracteres.");
        }
        else
        {
            Console.WriteLine($"\n❌ Senha inválida! Possui apenas {senha.Length} caracteres.\n");
            Console.WriteLine("   A senha deve ter pelo menos 8 caracteres.\n");
        }
    }
    
}