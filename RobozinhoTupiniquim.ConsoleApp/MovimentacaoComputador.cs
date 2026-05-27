namespace RobozinhoTupiniquim.ConsoleApp
{
    static class MovimentacaoComputador
    {

        public static void Movimentar()
        {
            int x = 1;
            int y = 2;
            string direcao = "N";

            string? comandos = Program.InteracaoUsuario();

            for (int i = 0; i < comandos?.Length; i++)
            {
                char comando = comandos.ToUpper()[i];
                switch (comando)
                {
                    case 'E':
                        direcao = MovimentoEsquerda(direcao);
                        break;


                    case 'D':
                        direcao = MovimentoDireita(direcao);
                        break;

                    case 'M':
                        Movimentar(direcao, x, y);
                        break;

                    default:
                        Console.WriteLine("Escreva um comando funcional");
                        break;
                }
            }


            Console.WriteLine($"A posição final do robo é x = {x} y = {y} e sua direção final é {direcao}");
        }

        static string MovimentoEsquerda(string movimento)
        {
            if (movimento == "N") movimento = "O";
            else if (movimento == "O") movimento = "S";
            else if (movimento == "S") movimento = "L";
            else movimento = "N";

            return movimento;
        }

        static string MovimentoDireita(string movimento)
        {
            if (movimento == "N") movimento = "L";
            else if (movimento == "L") movimento = "S";
            else if (movimento == "S") movimento = "O";
            else movimento = "N";

            return movimento;
        }

        static void Movimentar(string direcao, int x, int y)
        {
            if (direcao == "N") y++;
            else if (direcao == "O") x--;
            else if (direcao == "S") y--;
            else if (direcao == "L") x++;
        }
    }
}