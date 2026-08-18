// ============================================================
// EXERCÍCIO 04 - CONVERSOR DE MOEDAS
// ============================================================

/*
    ENUNCIADO:
    =========
    Leia um valor em reais e a cotação do dólar.
    Mostre quanto esse valor representa em dólares.
    
    FÓRMULA:
    Valor em Dólar = Valor em Real / Cotação do Dólar
    
    OBJETIVOS DE APRENDIZADO:
    - Conversão de moedas (multiplicação/divisão)
    - Trabalho com números decimais
    - Validação de entrada (evitar divisão por zero)
*/
public class Ex04ConversorMoedas
{
    public static void Executar()
    {
        // Título do exercício
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 04 - Conversor de Moedas");
        Console.WriteLine("======================================\n");
    
        // Declaração de variáveis
        decimal valorEmReais;
        decimal cotacaoDolar;
        decimal valorEmDolares;

        // Entrada de dados
        Console.Write("Digite o valor em Reais: R$ ");
        valorEmReais = Convert.ToDecimal(Console.ReadLine());

        Console.Write("Digite a cotação do Dólar: USD ");
        cotacaoDolar = Convert.ToDecimal(Console.ReadLine());
        
        // Tratamento de Erro:Validação da cotação do dólar <= 0
        if (cotacaoDolar <= 0)
            {
                Console.WriteLine("\n ⚠️ Erro: A cotação do dólar deve ser maior que zero. Por favor, insira um valor válido.");
                return; // Encerra a execução do método se a cotação for inválida
            }
        
        // Cálculo do valor em dólares
        valorEmDolares = valorEmReais / cotacaoDolar;

        // Saída de dados
        Console.WriteLine($"\n✅ R$ {valorEmReais:F2} = US$ {valorEmDolares:F2}");
        Console.WriteLine($"📊 Cotação: R$ 1,00 = US$ {1/cotacaoDolar:F4}");
            
        // 2° - Explicação adicional
        Console.WriteLine("\n💡 Dica: Quanto maior a cotação, menos dólares convertido você recebe.\n");

        // Resposta Literal:
        Console.WriteLine($"💬 Resposta: R$ {valorEmReais:F2} reias, representa US$ {valorEmDolares:F2} dólare(s) com a cotação de R$ {cotacaoDolar:F2}.\n");
    }
}

/*
    Testar Terminal - dotnet run (Vai rodar o menu no Programa.cs)

    ANÁLISE CRÍTICA:
    ================
    
    POR QUE VALIDAR A COTAÇÃO?
    - Divisão por zero causa erro (DivideByZeroException)
    - Programa quebra se não validarmos
    - Validação é uma boa prática de programação
    - Demonstra tratamento de casos especiais
    
    POR QUE USAR return APÓS O ERRO?
    - Interrompe a execução do método imediatamente
    - Não executa o resto do código
    - Volta para o menu principal
    - Melhor que usar if/else aninhado
    
    POR QUE MOSTRAR 4 CASAS DECIMAIS NA COTAÇÃO?
    - Cotações geralmente têm 4 casas (5.2345)
    - Mais preciso para conversões
    - :F4 formata com 4 casas decimais
    
    ALTERNATIVAS:
    - Poderíamos usar decimal para valores monetários
    - decimal tem mais precisão para dinheiro
    - Mas double é suficiente para este exercício
    - Em projetos reais, use decimal para moedas
*/