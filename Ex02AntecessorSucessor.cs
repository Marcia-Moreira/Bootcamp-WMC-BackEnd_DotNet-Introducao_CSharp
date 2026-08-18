// ============================================================
// EXERCÍCIO 02 - ANTECESSOR E SUCESSOR
// ============================================================

/*
    ENUNCIADO:
    =========
    Leia um número inteiro e mostre:
    ● Antecessor
    ● Número informado
    ● Sucessor
    
    EXEMPLO:
    Entrada: 5
    Saída:
    Antecessor: 4
    Número: 5
    Sucessor: 6
    
    OBJETIVOS DE APRENDIZADO:
    - Operações matemáticas (soma e subtração)
    - Saída formatada
    - Múltiplas saídas no mesmo método
*/
public class Ex02AntecessorSucessor
{
    public static void Executar()
    {
        // ============================================
        // SEÇÃO 0: TÍTULO
        // ============================================
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 02 - Antecessor e Sucessor");
        Console.WriteLine("======================================\n");

        // ============================================
        // SEÇÃO 1: DECLARAÇÃO E INICIALIZAÇÃO DE VARIÁVEIS
        // ============================================
        int numeroInformado = 0;
        int numeroAntecessor = 0;
        int numeroSucessor = 0;

        // Entrada do número com validação
        // ============================================
        // SEÇÃO 2: ENTRADA
        // ============================================
        Console.Write("Digite um número inteiro: ");
        numeroInformado = Convert.ToInt32(Console.ReadLine());
        // int numeroInformado = Convert.ToInt32(Console.ReadLine());

        // ============================================
        // SEÇÃO 3: CÁLCULOS
        // ============================================

        // 1° - Cálculo do antecessor
        numeroAntecessor = numeroInformado - 1;

        // 2° - Cálculo do sucessor
        numeroSucessor = numeroInformado + 1;

        // ============================================
        // SEÇÃO 4: SAÍDA FORMATADA
        // ============================================
        // Exibição do resultado:
        Console.WriteLine($"\n⬅️  Antecessor: {numeroAntecessor}");
        Console.WriteLine($"\n📌  Número informado: {numeroInformado}");
        Console.WriteLine($"\n➡️  Sucessor: {numeroSucessor}");

        // Pequena pausa para leitura e Status
        Console.WriteLine("\nFim do programa! ✅\n");
        // Console.ReadLine();

    }
}

/*
    ANÁLISE CRÍTICA:
    ================
    
    POR QUE USAR VARIÁVEIS SEPARADAS?
    - Antecessor e sucessor são cálculos simples
    - Poderíamos fazer Console.WriteLine(numero - 1) diretamente
    - Mas variáveis separadas são mais legíveis e reutilizáveis
    - Facilita modificações futuras
    
    POR QUE NÃO USAR ++ E --?
    - ++numero: incrementa e retorna o valor (incremento)
    - --numero: decrementa e retorna o valor (decremento)
    - Mas isso alteraria a variável original
    - Preferimos manter o número original intacto
    
    POR QUE A SAÍDA É FORMATADA ASSIM?
    - Emojis (📌, ⬅️, ➡️) dão dicas visuais
    - Cada informação em uma linha separada
    - \n no início cria espaço antes do resultado
    - O usuário não precisa adivinhar qual é qual
*/