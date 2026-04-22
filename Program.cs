// See https://aka.ms/new-console-template for more information
namespace Stopwatch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }



        static void Menu()
        {
            Console.Clear();
            Console.WriteLine("-----MENU-----");
            Console.WriteLine("S = Segundo => 10s = 10 ");
            Console.WriteLine("M = Minuto => 10m = 10");
            Console.WriteLine("0 = Sair");
            Console.WriteLine("QUANTO TEMPO DESEJA CONTAR? ");

            string entrada = Console.ReadLine()!.ToLower();
            char type = char.Parse(entrada.Substring(entrada.Length - 1, 1));
            int time = int.Parse(entrada.Substring(0, entrada.Length - 1));
            int multiplicador = 1;

            if (type == 'm')
            {
                multiplicador = 60;
            }

            if (time == 0)
            {
                System.Environment.Exit(0);
            }

            Start(time * multiplicador);

        }
        static void Start(int time)
        {
            int currentTime = 0;
            while (currentTime != time)
            {
                Console.Clear();
                currentTime++;
                Console.WriteLine(currentTime);
                Thread.Sleep(1000);

            }

            Console.Clear();
            Console.WriteLine("Stopwatch finalizado");
            Thread.Sleep(2500);
            Menu();
        }
    }
}

