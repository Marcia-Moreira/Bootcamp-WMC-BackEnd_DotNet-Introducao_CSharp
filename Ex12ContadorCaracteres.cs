// ============================================================
// EXERCÍCIO 12 - CONTADOR DE CARACTERES
// ============================================================

/*
    ENUNCIADO:
    =========
    Leia um nome e informe quantos caracteres ele possui.
    
    EXEMPLO:
    Entrada: "Maria"
    Saída: "Maria possui 5 caracteres"
    
    OBJETIVOS DE APRENDIZADO:
    - Propriedade Length
    - Strings e caracteres
    - Diferença entre caracteres e bytes
*/
public class Ex12ContadorCaracteres
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 12 - Contador de Caracteres");
        Console.WriteLine("======================================\n");
    
        Console.Write("Digite seu nome: ");
        // Coalescência: ?? "" => Se for null, vira string vazia
        string nome = Console.ReadLine() ?? "";
        // Supressão: ! => Diz "confia em mim, não vai ser null"
        // string nome = Console.ReadLine()!;

        // Length é uma propriedade que conta os caracteres
        int quantidade = nome.Length;

        Console.WriteLine($"\n✅ O nome {nome} possui {quantidade} caracteres.\n");
    
    }
}