// ============================================================
// PROJETO: Exercícios de Introdução ao C# - CAPÍTULO 04
// DESCRIÇÃO: Menu principal que lista todos os 19 exercícios
// AUTOR: Marcia Moreira
// DATA: 11/08/2026
// ============================================================

// PS C:\Bootcamp-WMC-BackEnd_DotNet-Introducao_CSharp>
// Como Executar no VSCode: Abra um Terminal PowerShell e digite: dotnet run
// Se der erro de looping, feche todo o VSCode e abra novamente, depois rode o comando acima.

/*
    ENUNCIADO DO PROJETO:
    ====================
    Criar um menu interativo no console que permita ao usuário
    escolher qual exercício executar. Cada exercício deve estar
    em um arquivo separado com uma classe específica.
    
    REQUISITOS:
    - Menu com 19 opções + sair
    - Cada opção chama um método Executar() de uma classe
    - Loop infinito até escolher a opção 00
    - Tratamento para opções inválidas
*/

using System;

// 1° - DEFINIR A CLASSE PRINCIPAL DO PROGRAMA
// POR QUÊ? Todo programa C# precisa de um ponto de entrada (Main)
// O nome da classe pode ser qualquer um, mas Program é padrão
class Program
{
    // 2° - MÉTODO MAIN - PONTO DE ENTRADA
    // POR QUÊ? É o primeiro método executado quando o programa inicia
    // static: pode ser chamado sem instanciar a classe
    // void: não retorna nenhum valor
    // string[] args: recebe argumentos da linha de comando (opcional)
    static void Main(string[] args)
    {
        // ================= Loop principal do menu ==================
        
        // 3° - VARIÁVEL DE CONTROLE DO LOOP
        // POR QUÊ? Controla se o programa deve continuar ou encerrar
        // bool: tipo que aceita apenas true ou false
        // Inicia como true porque o programa já começa rodando
        bool continuar = true; // Controla o Loop principal

        // 4° - LOOP PRINCIPAL (WHILE-Enquanto...)
        // POR QUÊ? Mantém o menu ativo até o usuário decidir sair
        // Enquanto "continuar" for true, o menu segue aparecendo
        while (continuar) // Enquanto "continuar" for true, o menu permanece ativo
        {
            // Console.Clear();
            // Para limpar a tela a cada iteração

            // ============================================
            // SEÇÃO 1: EXIBIR O MENU
            // ============================================

            // 5° - ESCREVER NO CONSOLE
            // WriteLine: escreve uma linha e quebra (vai pra próxima)
            // Write: escreve sem quebrar a linha
            Console.WriteLine("==============================");
            Console.WriteLine("   MENU de EXERCÍCIOS C#   ");
            Console.WriteLine("==============================");
            Console.WriteLine();
            Console.WriteLine("1 - Soma de dois números");
            Console.WriteLine("2 - Antecessor e sucessor");
            Console.WriteLine("3 - Área do retângulo");
            Console.WriteLine("4 - Conversor de moedas");
            Console.WriteLine("5 - Calculadora simples");
            Console.WriteLine("6 - Contagem crescente");
            Console.WriteLine("7 - Contagem regressiva");
            Console.WriteLine("8 - Tabuada");
            Console.WriteLine("9 - Soma dos números pares");
            Console.WriteLine("10 - Login simples");
            Console.WriteLine("11 - Soma até digitar zero");
            Console.WriteLine("12 - Contador de caracteres");
            Console.WriteLine("13 - Verificador de senha");
            Console.WriteLine("14 - Maior elemento");
            Console.WriteLine("15 - Média de um vetor");
            Console.WriteLine("16 - Contagem de pares");
            Console.WriteLine("17 - Ordem inversa");
            Console.WriteLine("18 - Jogo da senha");
            Console.WriteLine("19 - Caixa eletrônico");
            Console.WriteLine("0 - Sair");
            Console.WriteLine();

            // 6° - LER A OPÇÃO DO USUÁRIO
            // Console.ReadLine(): lê uma linha do teclado
            // string?: indica que pode ser null (apenas para evitar warning)
            Console.Write("Escolha um exercício: ");  // Imprime no Terminal:
            // (Usar string? para indicar que a variável pode ser nula (evita warnings).)
            string? opcao = Console.ReadLine(); // Lê a opção digitada pelo usuário

            // ============================================
            // SEÇÃO 2: PROCESSAR A OPÇÃO ESCOLHIDA
            // ============================================

            // 7° - ESTRUTURA SWITCH
            // POR QUÊ? Melhor que vários if/else quando temos muitas opções
            // Cada case representa uma opção válida
            // default: executado quando nenhum case corresponde
            switch (opcao)
            {
                // 8° - CASO 01: EXECUTA O EXERCÍCIO 1
                // Chama o método estático Executar() da classe Ex01Soma
                // break: sai do switch (não executa os cases seguintes)
                case "1": // Se digitou "1"
                    Ex01Soma.Executar(); // Chama o método estático "Executar"
                    break; // Sai do switch

                case "2":
                    Ex02AntecessorSucessor.Executar();
                    break;

                case "3":
                    Ex03Retangulo.Executar();
                    break;

                case "4":
                    Ex04ConversorMoedas.Executar();
                    break;

                case "5":
                    Ex05Calculadora.Executar();
                    break;

                case "6":
                    Ex06ContagemCrescente.Executar();
                    break;

                case "7":
                    Ex07ContagemRegressiva.Executar();
                    break;

                case "8":
                    Ex08Tabuada.Executar();
                    break;

                case "9":
                    Ex09SomaPares.Executar();
                    break;

                case "10":
                    Ex10Login.Executar();
                    break;

                case "11":
                    Ex11SomaAteZero.Executar();
                    break;

                case "12":
                    Ex12ContadorCaracteres.Executar();
                    break;

                case "13":
                    Ex13VerificadorSenha.Executar();
                    break;

                case "14":
                    Ex14MaiorElemento.Executar();
                    break;

                case "15":
                    Ex15MediaVetor.Executar();
                    break;

                case "16":
                    Ex16ContagemPares.Executar();
                    break;

                case "17":
                    Ex17OrdemInversa.Executar();
                    break;

                case "18":
                    Ex18JogoSenha.Executar();
                    break;

                case "19":
                    Ex19CaixaEletronico.Executar();
                    break;

                // 9° - CASO 00: SAIR DO PROGRAMA
                // Muda a variável continuar para false
                // Isso faz o loop while terminar
                case "0": // Se optou por sair do programa
                    continuar = false;  // Muda a variável de "controle" para FALSE, encerrando o loop principal
                    break; // Para sair do switch

                // 10° - DEFAULT: OPÇÃO INVÁLIDA
                // Executado quando o usuário digita algo não listado
                default: // Se usuário digitou qualquer coisa que não está listada de menu acima
                    Console.WriteLine("\n⚠️  Opção inválida! Tente novamente."); //Mensagem de erro
                    // Console.WriteLine("Pressione ENTER para continuar...");
                    // Console.ReadLine();
                    break; // Sai do switch
            }
            // ================= Fim do switch ==========================

            // ============================================
            // SEÇÃO 3: PAUSA ANTES DE VOLTAR AO MENU
            // ============================================

            // 11° - VERIFICA SE DEVE CONTINUAR
            // POR QUÊ? Não queremos pausar se o programa for encerrar
            // Se continuar for true, mostra a mensagem de pausa
            if (continuar) // Se NÃO escolheu sair (Continuar ainda em true)
            {
                // Console.WriteLine("\n----------------------------------------"); // Linha em branco para separar o resultado do menu
                Console.WriteLine("Pressione ENTER para voltar ao menu...");
                Console.ReadLine(); // aguardando o usuário pressionar ENTER
                Console.WriteLine("-------------------------------------------\n");
            }
        }
        // ================= Fim do loop principal =====================
        
        // ============================================
        // SEÇÃO 4: FIM DO PROGRAMA
        // ============================================

        // 12° - MENSAGEM DE ENCERRAMENTO
        // Clear: limpa o console (funciona melhor no final)
        // POR QUÊ? Deixa a tela limpa para a mensagem final
        Console.WriteLine("\n======================================");
        Console.WriteLine("PROGRAMA ENCERRADO! 🎯");
        Console.WriteLine("======================================\n");
        Console.WriteLine("\nPressione ENTER para sair...");
        // Console.ReadLine();
        Console.Clear();
        // Para limpar a tela a cada iteração

    }
}

/*
    ANÁLISE CRÍTICA DAS ESCOLHAS TÉCNICAS:
    =====================================
    
    POR QUE USAR SWITCH E NÃO IF/ELSE?
    - Switch é mais legível para múltiplas opções (19 cases)
    - Performance: switch é otimizado pelo compilador
    - Se fosse if/else, teríamos 19 blocos aninhados (péssimo!)
    
    POR QUE USAR WHILE EM VEZ DE DO-WHILE?
    - While: verifica a condição ANTES de executar
    - O menu deve mostrar pelo menos uma vez, então while é adequado
    - Poderia ser do-while também, mas while é mais explícito
    
    POR QUE USAR Console.Clear() SÓ NO FINAL?
    - Não usar no início evita o erro de IOException no VS Code
    - Mantém o histórico visível para o usuário
    - Melhor experiência de aprendizado
    
    POR QUE CADA EXERCÍCIO É UMA CLASSE SEPARADA?
    - Organização: cada arquivo tem uma responsabilidade única
    - Reutilização: pode ser usado em outros projetos
    - Manutenção: alterar um exercício não afeta os outros
    - Escalabilidade: fácil adicionar novos exercícios
    
    POR QUE OS MÉTODOS SÃO STATIC?
    - Static: pertence à classe, não a um objeto
    - Não precisamos criar uma instância (new) para usar
    - Mais simples e direto para exercícios isolados
*/