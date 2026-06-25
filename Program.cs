using System;

namespace JAP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int oculto;
            int palpite;
            int li;
            int ls;
            int vez;
            int qtde;
            int erros;
            bool jogoEncerrado = false;
            
            Random r = new Random();

            li = 1;
            ls = 100;
            vez = 1;

            oculto = r.Next(2, 100);

            do
            {
                Console.Write("Quantos jogadores? (2 até 5) ");
                qtde = int.Parse(Console.ReadLine());
            }
            while (qtde < 2 || qtde > 5);

            do
            {
                erros = 0;
                
                do
                {
                    Console.Write("Jogador {0}, digite número entre {1} e {2}: ", vez, li, ls);
                    palpite = int.Parse(Console.ReadLine());

                    if (palpite <= li || palpite >= ls)
                    {
                        erros++;
                        
                        if (erros == 1)
                        {
                            Console.WriteLine("Erro 1: Palpite inválido. Verifique.");
                        }
                        else if (erros == 2)
                        {
                            Console.WriteLine("Erro 2: Palpite continua inválido. Preste atenção no intervalo!");
                        }
                        else if (erros >= 3)
                        {
                            Console.WriteLine("Erro 3: Sem condição. Você não tem condição de continuar participando. Você perdeu!");
                            jogoEncerrado = true;
                            break;
                        }
                    }
                }
                while (palpite <= li || palpite >= ls);

                if (jogoEncerrado)
                {
                    break;
                }

                if (palpite < oculto)
                {
                    li = palpite;
                }
                else
                {
                    if (palpite > oculto)
                    {
                        ls = palpite;
                    }
                    else
                    {
                        Console.WriteLine("Parabéns jogador {0}, você perdeu!!!", vez);
                    }
                }

                vez++;
                if (vez > qtde)
                {
                    vez = 1;
                }
            }
            while (oculto != palpite);
            
            Console.WriteLine("\nFim de jogo. Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
