public class Ex03Retangulo
{
    public static void Executar()
    {
        Console.WriteLine("\n======================================");
        Console.WriteLine("🧮 Exercício 03 - Área do Retângulo");
        Console.WriteLine("======================================\n");

        // Declaração das Variáveis
        double larguraRetangulo, alturaRetangulo, areaRetangulo;

        // Leitura das Dimensões
        Console.Write("Digite a largura do retângulo: ");
        larguraRetangulo = Convert.ToDouble(Console.ReadLine());

        Console.Write("\nDigite a altura do retângulo: ");
        alturaRetangulo = Convert.ToDouble(Console.ReadLine());

        // Cálculo da Área
        areaRetangulo = larguraRetangulo * alturaRetangulo;

        // Exibição do Resultado no Console
        Console.WriteLine("\n📏 Resultado - Área do Retângulo\n")       ;
        Console.WriteLine($"A área do retângulo é: {areaRetangulo}\n");
    }
}