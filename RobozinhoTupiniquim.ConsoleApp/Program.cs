namespace RobozinhoTupiniquim.ConsoleApp
{
    class Program
    {

        static bool DevContinuar()
        {
            Console.WriteLine("Deseja Continuar? S/N");
            string? desejaContinuar = Console.ReadLine();

            if (desejaContinuar?.ToUpper() != "S")
                Console.WriteLine("Programa Finalizado, tenha um ótimo dia!!");    
            return false;
        }
        public static string? InteracaoUsuario()
        {
            Console.Clear();
            Console.WriteLine("Digite um dos Comandos para fazer o robo se movimentar E = esqueda, D = direita e M = movimentar para frente");
            return Console.ReadLine();
        }

        static void Main(string[] args)
        {
            while (true)
            {
                MovimentacaoComputador.Movimentar();

                if (!DevContinuar())
                    break;
            }
        }
    }
}