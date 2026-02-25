using System;

namespace Aula01Variaveis
{
    internal class Program


    {

        static void Main(string[] args)
        {
            ConcatenarPalavras();
            VerificarAulaEtec();

        }
        


        //Antes de fechamento da chave da classe

        public static void ConcatenarPalavras()
        {

            Console.WriteLine("Digite o seu nome");
            string nome = Console.ReadLine();

            string frase1 = $"Olá {nome}, hoje é {DateTime.Now} ";
            Console.WriteLine(frase1);
            Console.WriteLine("====================");

            Console.WriteLine("Quando cutsa um dólar em reais");
            decimal valorDolarReais = decimal.Parse(Console.ReadLine());
            string frase2 = string
            .Format("Dólar {0:c} em {1:dd/MM/yy}", valorDolarReais);
            Console.WriteLine(frase2);
            Console.WriteLine("===============");

            string cabecalho = string.Format("{0:dddd},{0:MMMM} de {0:yy} - {0:HH:MM:SS}", DateTime.Now);
            Console.WriteLine(cabecalho);


            Console.ReadKey();
        }


        public static void VerificarAulaEtec()
        {
            Console.WriteLine("Digite a data");
            DateTime data = DateTime.Parse(Console.ReadLine());

            if(data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday)
            {
                Console.WriteLine("Final de semana! Hoje não tem aula! Revisarei exercícios.");

            }
            else
            {
                Console.WriteLine("Dia da semana! Bora pra Etec!");
            }
        }

    }
}