// ============================================================
// EXERCÍCIO 19 - CAIXA ELETRÔNICO
// ============================================================

/*
    ENUNCIADO:
    =========
    Solicite um valor para saque.
    Informe quantas notas serão entregues considerando:
    ● R$100
    ● R$50
    ● R$20
    ● R$10
    ● R$5
    ● R$2
    
    OBJETIVOS DE APRENDIZADO:
    - Algoritmo de troco
    - Divisão inteira e resto
    - Operadores / e %
    - Lógica de descontos
*/
public class Ex19CaixaEletronico
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 19 - Caixa Eletrônico");
        Console.WriteLine("======================================\n");
    
        Console.Write("Digite o valor do saque (R$): ");
        int valor = Convert.ToInt32(Console.ReadLine());

        // Guardar o valor original para mostrar no final
        int valorOriginal = valor;

        // Calcular quantidade de cada nota
        int notas100 = valor / 100;
        valor = valor % 100;

        int notas50 = valor / 50;
        valor = valor % 50;

        int notas20 = valor / 20;
        valor = valor % 20;

        int notas10 = valor / 10;
        valor = valor % 10;

        int notas5 = valor / 5;
        valor = valor % 5;

        int notas2 = valor / 2;
        valor = valor % 2;

        // Exibir resultado
        Console.WriteLine($"\n📊 Saque de R$ {valorOriginal:F2}");
        Console.WriteLine("=================================");
        Console.WriteLine("💰 Notas entregues:");

        if (notas100 > 0)
            Console.WriteLine($"   {notas100} nota(s) de R$ 100,00");
        
        if (notas50 > 0)
            Console.WriteLine($"   {notas50} nota(s) de R$ 50,00");
        
        if (notas20 > 0)
            Console.WriteLine($"   {notas20} nota(s) de R$ 20,00");
        
        if (notas10 > 0)
            Console.WriteLine($"   {notas10} nota(s) de R$ 10,00");
        
        if (notas5 > 0)
            Console.WriteLine($"   {notas5} nota(s) de R$ 5,00");
        
        if (notas2 > 0)
            Console.WriteLine($"   {notas2} nota(s) de R$ 2,00");

        // Verificar se sobrou algum valor (não deveria)
        if (valor > 0)
        {
            Console.WriteLine($"\n⚠️  Atenção: Sobrou R$ {valor},00 não sacado.\n");
            Console.WriteLine("   Esse valor não pode ser sacado com as notas disponíveis.\n");
        }
        else
        {
            Console.WriteLine("\n✅ Saque realizado com sucesso!\n");
        }
    }
}