using System;

class RevisaoCharp1
{
    static void Main()
    {
        int opcao;

        do
        {
            Console.Clear();
            Console.WriteLine("=-=-=-=-=-= MENU DE REVISÃO =-=-=-=-=-=");
            Console.WriteLine("1 - Calcular Média");
            Console.WriteLine("2 - Converter Temperatura");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out opcao))
            {
                Console.WriteLine("\nEntrada inválida! Digite um número.");
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
                continue;
            }

            Console.Clear();
            switch (opcao)
            {
                case 1:
                    CalcularMedia();
                    break;
                case 2:
                    ConverterTemperatura();
                    break;
                case 0:
                    Console.WriteLine("Encerrando o programa...");
                    break;
                default:
                    Console.WriteLine("Opção não implementada.");
                    break;
            }

            if (opcao != 0)
            {
                Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                Console.ReadKey();
            }

        } while (opcao != 0);
    }

    static void CalcularMedia()
    {
        double soma = 0;
        int quantidade = 3;

        for (int i = 1; i <= quantidade; i++)
        {
            Console.Write($"Digite a nota {i}: ");
            string entrada = Console.ReadLine();
            if (!double.TryParse(entrada, out double nota))
            {
                Console.WriteLine("Nota inválida. Será considerada 0.");
                nota = 0;
            }
            soma += nota;
        }

        double media = soma / quantidade;
        Console.WriteLine($"\nMédia final: {media:F2}");

        if (media >= 7)
            Console.WriteLine("Resultado: Aprovado!");
        else
            Console.WriteLine("Resultado: Reprovado.");
    }

    static void ConverterTemperatura()
    {
        Console.Write("Digite a temperatura em Celsius: ");
        string entrada = Console.ReadLine();

        if (double.TryParse(entrada, out double celsius))
        {
            double fahrenheit = (celsius * 9 / 5) + 32;
            Console.WriteLine($"\n{celsius} °C = {fahrenheit:F1} °F");
        }
        else
        {
            Console.WriteLine("Entrada inválida!");
        }
    }
}