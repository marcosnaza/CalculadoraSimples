namespace Projeto_1___Calculadora_simples;

class Program
{
    static void Main(string[] args)
    {
        int continuacao = 1;

        while (continuacao == 1)

        {

        // Variáveis

        string operacao;
        double primeiroValor;
        double segundoValor;

        // entrada de dados

        Console.WriteLine("===Calculadora Simples===");
        Console.WriteLine("Qual é a operação que você quer fazer?");
        Console.WriteLine("(Adição: + , Subtração: -, Multiplicação: *, Divisão: /) ");
        operacao = Console.ReadLine();

        Console.WriteLine ("qual o primeiro valor: ");
        primeiroValor = (Convert.ToDouble(Console.ReadLine()));

        Console.WriteLine("Informe o segundo valor: ");
        segundoValor = (Convert.ToDouble(Console.ReadLine()));

       // processamento e saída de dados

        if (operacao == "+")
        {
            double resultado = primeiroValor + segundoValor;

            Console.WriteLine(" ");
            Console.WriteLine( $"{primeiroValor} + {segundoValor} = {resultado}");


        }
        else if (operacao == "-")
        {
            double resultado = primeiroValor - segundoValor;

            Console.WriteLine(" ");
            Console.WriteLine($"{primeiroValor} - {segundoValor} = {resultado}");

        }
        if (operacao == "*")
        {
            double resultado = primeiroValor * segundoValor;

            Console.WriteLine(" ");
            Console.WriteLine( $"{primeiroValor} * {segundoValor} = {resultado}");


        }
        else if (operacao == "/")
        {
            double resultado = primeiroValor / segundoValor;

            Console.WriteLine(" ");
            Console.WriteLine($"{primeiroValor} / {segundoValor} = {resultado}");

        }

        Console.WriteLine("Deseja fazer outro cálculo?");
        Console.WriteLine("Se sim, pressione 1 - Se não, pressione 0");
        continuacao = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("Obrigado! Fim do Programa.");
    }  
}
