// ============================================================
// EXERCÍCIO 06 - CONTAGEM CRESCENTE
// ============================================================

/*
    ENUNCIADO:
    =========
    Mostre os números de 1 até 100.
    
    OBJETIVOS DE APRENDIZADO:
    - Estrutura de repetição FOR
    - Controle de fluxo
    - Exibição sequencial
    - Formatação de saída
*/
public class Ex06ContagemCrescente
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 06 - Contagem Crescente");
        Console.WriteLine("======================================\n");
    
        Console.WriteLine("Contagem crescente de 1 até 100:");
        Console.WriteLine("---------------------------------------");

        // FOR => Sabemos quantas vezes repetir
        // FOR => precisa de inicialização + condição + incremento
        // int i => inicialização valendo 1 executada 1x no início
        // i <= 100 => condição de execução, enquanto for verdadeira o bloco será executado
        // i++ => incremento, a cada repetição o valor de i será incrementado em + 1
        for (int i = 1; i <= 100; i++ )
        {
            // Para formatar todos os números com 3 digitos
            Console.Write($"{i:D3} ");

            // Para organizar de 10 em 10 por linha: módulo
            if (i % 10 == 0)
            {
                Console.WriteLine(); // Para pular para próxima linha
            }
        }
        Console.WriteLine("\n---------------------------------------");
        Console.WriteLine("Fim da contagem!\n");

    }
}

/*

    Testar Terminal - dotnet run (Vai rodar o menu no Programa.cs)

    ANÁLISE CRÍTICA:
    ================
    
    POR QUE USAR FOR E NÃO WHILE?
    - FOR: quando sabemos o número exato de repetições (100)
    - WHILE: quando não sabemos quantas vezes vai repetir
    - FOR é mais compacto e legível para contagens fixas
    - FOR mantém a variável de controle no escopo do loop
    
    POR QUE USAR :D3 NA FORMATAÇÃO?
    - D: Decimal (número inteiro)
    - 3: largura mínima de 3 dígitos
    - 1 vira 001, 10 vira 010, 100 fica 100
    - Torna a saída mais organizada e legível
    
    POR QUE QUEBRAR LINHA A CADA 10?
    - Se imprimir tudo em uma linha, fica enorme
    - Quebras facilitam a visualização
    - i % 10 == 0: verifica se é múltiplo de 10
    - % é o operador de resto da divisão (módulo)
    
    O QUE ACONTECE SE USAR i++ vs ++i?
    - i++: pós-incremento (usa o valor, depois incrementa)
    - ++i: pré-incremento (incrementa, depois usa)
    - No for, ambos funcionam da mesma forma
    - Por convenção, usamos i++ no for
    
    ALTERNATIVAS:
    - for (int i = 1; i <= 100; i += 1) - incremento explícito
    - for (int i = 1; i < 101; i++) - condição alternativa
    - Ambas funcionam, mas i <= 100 é mais legível
*/