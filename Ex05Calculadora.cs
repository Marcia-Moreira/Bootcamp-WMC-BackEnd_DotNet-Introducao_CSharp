// ============================================================
// EXERCÍCIO 05 - CALCULADORA SIMPLES
// ============================================================

/*
    ENUNCIADO:
    =========
    Solicite dois números e mostre:
    ● Soma
    ● Subtração
    ● Multiplicação
    ● Divisão
    
    OBJETIVOS DE APRENDIZADO:
    - Múltiplas operações matemáticas
    - Tratamento de divisão por zero
    - Menu dentro do exercício
    - Switch para múltiplas opções
*/
public class Ex05Calculadora
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 05 - Calculadora");
        Console.WriteLine("======================================\n");

        // Entrada do Primeiro Número
        Console.Write("Digite o primeiro número: ");
        double numero1 = Convert.ToDouble(Console.ReadLine());

        // Entrada do Segundo Número
        Console.Write("Digite o segundo número: ");
        double numero2 = Convert.ToDouble(Console.ReadLine());

        // Menu das Operações:
        Console.WriteLine("\nEscolha a operação: ");
        Console.WriteLine("1 - Adição (+)");
        Console.WriteLine("2 - Subtração (-)");
        Console.WriteLine("3 - Multiplicação (x)");
        Console.WriteLine("4- Divisão (÷)");

        Console.WriteLine("\nOpção: ");
        int opcao = Convert.ToInt32(Console.ReadLine());


        // Processar as Operações:
        double resultado = 0;

        string operacao = "";

        switch (opcao)
        {
            case 1:
                resultado = numero1 + numero2;
                operacao = "+";
                break;

            case 2:
                resultado = numero1 - numero2;
                operacao = "-";
                break;
            case 3:
                resultado = numero1 * numero2;
                operacao = "*";
                break;
            case 4:
                // Tratamento para divisão por zero:
                if (numero2 == 0)
                {
                    Console.WriteLine("\n❌ Erro: Não é possível dividir por zero!");
                    return; // Para sair do método
                }
                resultado = numero1 / numero2;
                operacao = "÷";
                break;

            default:
                // Para qualquer número diferente dos tratados acima:
                Console.WriteLine("\n⚠️ Opção Inválida!");
                return; 
        }

        // Para mostrar as operações por extenso:
        string nomeOperacao = opcao switch
        {
            1 => "Soma",
            2 => "Subtração",
            3 => "Multiplicação",
            4 => "Divisão",
            _ => "Desconhecida"
        };
        Console.WriteLine($"Operação Escolhida: {nomeOperacao}"); 

        // Imprime no Console:
        Console.WriteLine($"\n✅ {numero1} {operacao} {numero2} = {resultado:F2}\n");

    }
}

/*
    Testar Terminal - dotnet run (Vai rodar o menu no Programa.cs)

    ANÁLISE CRÍTICA:
    ================
    
    POR QUE USAR double PARA OS NÚMEROS?
    - O usuário pode digitar números com casas decimais
    - Divisão pode resultar em decimal (10/3 = 3.333)
    - int perderia precisão na divisão
    
    POR QUE VERIFICAR DIVISÃO POR ZERO?
    - Divisão por zero não é permitida em matemática
    - O programa lançaria uma exceção sem validação
    - É uma boa prática sempre validar antes de dividir
    
    POR QUE USAR SWITCH EXPRESSION NO FINAL?
    - switch expression é mais conciso que switch tradicional
    - Disponível a partir do C# 8.0
    - _ (underscore) é o caso padrão (default)
    - Retorna um valor diretamente
    
    POR QUE USAR return EM VEZ DE break?
    - return: sai do método completamente
    - break: sai apenas do switch
    - Quando há erro, não queremos mostrar resultado
    - return evita execução do código restante
    
    ALTERNATIVAS:
    - Usar if/else em vez de switch (menos legível)
    - Usar enum para operações (mais avançado)
    - Usar delegate para funções (programação funcional)
*/