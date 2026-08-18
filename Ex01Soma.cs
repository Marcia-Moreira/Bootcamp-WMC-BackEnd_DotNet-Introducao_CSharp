// ============================================================
// EXERCÍCIO 01 - SOMA DE DOIS NÚMEROS
// ============================================================

/*
    ENUNCIADO:
    =========
    Solicite dois números inteiros e exiba a soma.
    
    ENTRADA:
    10
    15
    
    SAÍDA:
    A soma é 25.
    
    OBJETIVOS DE APRENDIZADO:
    - Declaração de variáveis
    - Conversão de string para int
    - Operação matemática básica
    - Saída formatada com interpolação
*/

// 1° - DEFINIR A CLASSE DO EXERCÍCIO
// POR QUÊ? Cada exercício deve ser independente
// public: pode ser acessada de outras classes (como o Program do Menu)
// class: define um novo tipo de dado
public class Ex01Soma
{
    // 2° - MÉTODO EXECUTAR
    // POR QUÊ? Padrão definido no menu principal
    // static: pode ser chamado sem instanciar a classe
    // public: acessível pelo Program.cs
    // Método estático "Executar" que será chamado pelo menu principal
    public static void Executar()
    {
        // Limpa a tela do console
        // Console.Clear();

         // ============================================
        // SEÇÃO 1: TÍTULO DO EXERCÍCIO
        // ============================================
        
        // 3° - EXIBIR CABEÇALHO
        // POR QUÊ? Feedback/Status visual para o usuário
        // \n: quebra de linha (escape character)
        // Exibe o título do exercício em questão
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 01 - Soma de dois números");
        Console.WriteLine("======================================\n");
    
        // ============================================
        // SEÇÃO 2: DECLARAÇÃO DE VARIÁVEIS
        // ============================================
        
        // 4° - DECLARAR VARIÁVEIS
        // POR QUÊ? Precisamos armazenar os números digitados
        // int: tipo inteiro (números sem casas decimais)
        // As variáveis são declaradas mas não inicializadas ainda
        int primeiroNumero, segundoNumero;

        // ============================================
        // SEÇÃO 3: ENTRADA DE DADOS
        // ============================================
        
        // 5° - LER PRIMEIRO NÚMERO
        // Console.Write: exibe mensagem sem quebrar linha
        // Console.ReadLine(): lê o que o usuário digitou
        // Convert.ToInt32(): converte string para int
        // POR QUÊ? Console.ReadLine retorna string, precisamos de int
        Console.Write("Digite o primeiro número: ");
        // primeiroNumero = Convert.ToInt32(Console.ReadLine());
        string? input1 = Console.ReadLine();
        
        // Convertendo string para int (com tratamento básico de erro)
        while (!int.TryParse(input1, out primeiroNumero))
        {
            Console.Write("Valor inválido! Digite um número inteiro: ");
            input1 = Console.ReadLine();
        }
        
        // 6° - LER SEGUNDO NÚMERO
        Console.Write("\nDigite o segundo número: ");
        // segundoNumero = Convert.ToInt32(Console.ReadLine());
        string? input2 = Console.ReadLine();
        
        while (!int.TryParse(input2, out segundoNumero))
        {
            Console.Write("Valor inválido! Digite um número inteiro: ");
            input2 = Console.ReadLine();
        }
        
        // ============================================
        // SEÇÃO 4: PROCESSAMENTO
        // ============================================
        
        // 7° - CALCULAR A SOMA
        // POR QUÊ? É o objetivo principal do exercício
        // int: o resultado também é um inteiro
        int soma = primeiroNumero + segundoNumero;
        
        // ============================================
        // SEÇÃO 5: SAÍDA DE DADOS
        // ============================================
        
        // 8° - EXIBIR O RESULTADO
        // $: interpolação de strings (C# 6+)
        // {primeiroNumero}: insere o valor da variável na string
        // POR QUÊ? Mais legível que concatenação com +
        Console.WriteLine($"\nResultado: {primeiroNumero} + {segundoNumero} = {soma}");
        
        // Pequena pausa para leitura e Status
        Console.WriteLine("\nFim do programa! ✅\n");
        // Console.ReadLine();

    }
}

/*
    ANÁLISE CRÍTICA DAS ESCOLHAS TÉCNICAS:
    =====================================
    
    POR QUE USAR int E NÃO double?
    - O enunciado pede "números inteiros"
    - int é mais adequado para números sem casas decimais
    - Memória: int ocupa 4 bytes, double ocupa 8 bytes
    - Performance: int é mais rápido em operações matemáticas
    
    POR QUE USAR Convert.ToInt32() E NÃO int.Parse()?
    - Ambos fazem a mesma coisa
    - Convert.ToInt32() aceita null (retorna 0)
    - int.Parse() lança exceção se for null (Escolhi USAR int.TryParse() para validação)
    - Para este caso, qualquer um serve
    
    POR QUE NÃO USAR VALIDAÇÃO (try-catch)?
    - O exercício é introdutório (Capítulo 04)
    - Validação será abordada em capítulos futuros
    - Mantém o código simples e focado no objetivo
    
    POR QUE USAR INTERPOLAÇÃO ($) E NÃO CONCATENAÇÃO?
    - $"{variavel}" é mais legível que "texto" + variavel
    - Menos propenso a erros de concatenação
    - Padrão moderno recomendado pela Microsoft
    - Performance: compila para o mesmo código IL
    
    ALTERNATIVAS QUE PODERÍAMOS USAR:
    - var: inferência de tipo (var numero1 = 0)
    - Console.WriteLine("A soma é " + soma); // concatenação
    - Console.WriteLine("A soma é {0}", soma); // placeholders
    - Todos funcionam, mas a interpolação é a mais moderna
*/

// ============================================================

// ============================================================
// EXERCÍCIO 01 - SOMA DE DOIS NÚMEROS
// ============================================================
//
// ENUNCIADO:
// Solicite dois números inteiros e exiba a soma.
//
// ------------------------------------------------------------
// ANTES DE CODAR:
//
// 1. O que preciso receber?
//    → Dois números.
//
// 2. Qual o tipo dos números?
//    → Inteiros → int.
//
// 3. Preciso guardar esses números?
//    → Sim → variáveis.
//
// 4. Como o usuário informa os valores?
//    → Entrada pelo Console.
//
// 5. O que preciso fazer com os valores?
//    → Somar.
//
// 6. Como mostro o resultado?
//    → Console.WriteLine.
//
// ------------------------------------------------------------
// RECURSOS C# QUE PROVAVELMENTE PRECISAREI:
//
// int
// variável
// Console.ReadLine()
// conversão para int
// operador +
// Console.WriteLine()
//
// ------------------------------------------------------------
// AGORA TENTE ESCREVER O CÓDIGO.
// ============================================================

// RESULTADO OBTIDO/ESPERADO:

// Entrada:
// 10
// 15

// Saída:
// A soma é 25.