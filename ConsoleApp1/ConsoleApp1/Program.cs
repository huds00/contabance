using ConsoleApp1;

internal class Program
{
    static void Main(string[] args)
    {
        Banco meuBanco = new Banco();
        meuBanco.Nome = "Banco do Brasil";
        meuBanco.CodigoBACEN = "001";

        Transacao minhaTransacao = new Transacao();
        minhaTransacao.valor = 250.00m;
        minhaTransacao.data = DateTime.Now;
        minhaTransacao.tipo = "PIX";

        ContaBancaria minhaContaBancaria = new ContaBancaria();
        minhaContaBancaria.Agencia = "0001";
        minhaContaBancaria.NumeroConta = "1234567890";
        minhaContaBancaria.Saldo = 1610.00;

        Console.WriteLine("--- REGISTRO BACEN ---");
        Console.WriteLine("Banco:  " + meuBanco.Nome);
        Console.WriteLine("Codigo: " + meuBanco.CodigoBACEN);
        Console.WriteLine("----------------------");
        Console.WriteLine("Tipo:   " + minhaTransacao.tipo);
        Console.WriteLine("Valor:  " + minhaTransacao.valor);
        Console.WriteLine("Data:   " + minhaTransacao.data);
    }
}