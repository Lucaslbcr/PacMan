using System;
using System.Globalization;
using System.Threading;

namespace PacMan
{
    public class Labirinto
    {
        public char[,] tabuleiro = new char[20, 30];
        public int linha = 20;
        public int coluna = 30;
        public int TotalPastilhas;

        public void PreencherBordas()
        {
            for (int i = 0; i < tabuleiro.GetLength(0); i++)
            {
                for (int j = 0; j < tabuleiro.GetLength(1); j++)
                {
                    if (i == 0 || i == tabuleiro.GetLength(0) - 1)
                    {
                        tabuleiro[i, j] = '_';
                    }

                    if (j == 0 || j == tabuleiro.GetLength(1) - 1)
                    {
                        tabuleiro[i, j] = '|';
                    }
                }
            }
        }

        public void PosicionarBlocosFixos()
        {
            string[] layout =
            {
                "##############################",
                "#.............##.............#",
                "#.##.#####....##....#####.##.#",
                "#.............##.............#",
                "#.##.#..##############..#.##.#",
                "#....#........##........#....#",
                "#.####..................####.#",
                "#....#..................#....#",
                "#..........#......#..........#",
                "#.###......#......#......###.#",
                "#.###....................###.#",
                "#..........##....##..........#",
                "#....#..................#....#",
                "#.####..................####.#",
                "#....#........##........#....#",
                "#.##.#..##############..#.##.#",
                "#.............##.............#",
                "#.##.#####....##....#####.##.#",
                "#.............##.............#",
                "##############################"
            };

            for (int i = 0; i < linha; i++)
            {
                for (int j = 0; j < coluna; j++)
                {
                    if (layout[i][j] == '#')
                        tabuleiro[i, j] = '#';
                    else
                        tabuleiro[i, j] = ' ';
                }
            }
        }

        public void GerarLabirinto()
        {
            PosicionarBlocosFixos();
            PreencherBordas();
            PosicionarPastilhas();
        }

        public void PosicionarPastilhas()
        {
            int qntdpastilhas = 0;
            for (int i = 0; i < tabuleiro.GetLength(0); i++)
            {
                for (int j = 0; j < tabuleiro.GetLength(1); j++)
                {
                    bool naCasaFantasmas = i >= 8 && i <= 11 && j >= 11 && j <= 18;
                    bool inicioPacMan = (i == 13 && j == 14);
                    if (tabuleiro[i, j] == ' ' && !naCasaFantasmas && !inicioPacMan)
                    {
                        tabuleiro[i, j] = '●';
                        qntdpastilhas++;
                    }
                }
            }
            TotalPastilhas = qntdpastilhas;
        }

        public bool EhParede(int linha, int coluna)
        {
            if (tabuleiro[linha, coluna] == '#' || tabuleiro[linha, coluna] == '|' || tabuleiro[linha, coluna] == '_')
            {
                return true;
            }
            return false;
        }

        public bool TemPastilha(int linha, int coluna)
        {
            if (tabuleiro[linha, coluna] == '●')
            {
                return true;
            }
            return false;
        }

        public void RemoverPastilha(int linha, int coluna)
        {
            if (TemPastilha(linha, coluna))
            {
                tabuleiro[linha, coluna] = ' ';
            }
        }

        public int PastilhasRestantes()
        {
            int PastilhasSobrando = 0;
            for (int i = 0; i < tabuleiro.GetLength(0); i++)
            {
                for (int j = 0; j < tabuleiro.GetLength(1); j++)
                {
                    if (tabuleiro[i, j] == '●')
                    {
                        PastilhasSobrando++;
                    }
                }
            }
            return PastilhasSobrando;
        }

        public void DesenharTabuleiro(Personagem pacman, Fantasma[] fantasmas)
        {
            for (int i = 0; i < tabuleiro.GetLength(0); i++)
            {
                for (int j = 0; j < tabuleiro.GetLength(1); j++)
                {
                    if (i == pacman.Linha && j == pacman.Coluna)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write('C');
                        Console.ResetColor();
                    }
                    else
                    {
                        bool temFantasma = false;
                        for (int k = 0; k < fantasmas.Length; k++)
                        {
                            if (fantasmas[k].Linha == i && fantasmas[k].Coluna == j)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write(fantasmas[k].Simbolo);
                                Console.ResetColor();
                                temFantasma = true;
                                break;
                            }
                        }
                        if (!temFantasma)
                        {
                            Console.Write(tabuleiro[i, j]);
                        }
                    }
                }
                Console.WriteLine();
            }
        }
    }


    public class Personagem
    {
        public int Linha;
        public int Coluna;

        public Personagem(int linha, int coluna)
        {
            Linha = linha;
            Coluna = coluna;
        }

        public void Mover(char wasd)
        {
            if (wasd == 'W' || wasd == 'w')
            {
                Linha--;
            }
            else if (wasd == 'A' || wasd == 'a')
            {
                Coluna--;
            }
            else if (wasd == 'S' || wasd == 's')
            {
                Linha++;
            }
            else if (wasd == 'D' || wasd == 'd')
            {
                Coluna++;
            }
        }

        public bool MesmaPosicao(Fantasma fantasma)
        {
            if (Linha == fantasma.Linha && Coluna == fantasma.Coluna)
            {
                return true;
            }
            return false;
        }
    }

    public class Fantasma
    {
        public int Coluna;
        public int Linha;
        public int TipoDeMovimento;
        public char DirAtual;
        public char Simbolo;
        private static Random random = new Random();

        public Fantasma(int linha, int coluna, int tipodemov, char diratual, char simbolo)
        {
            Linha = linha;
            Coluna = coluna;
            TipoDeMovimento = tipodemov;
            DirAtual = diratual;
            Simbolo = simbolo;
        }

        public void MoverAleatorio(Labirinto labirinto)
        {
            int NovaLinha = Linha;
            int NovaColuna = Coluna;
            char dir;
            
            int num = random.Next(4);
            if (num == 0)
            {
                NovaLinha--;
                dir = 'W';
            }
            else if (num == 1)
            {
                NovaLinha++;
                dir = 'S';
            }
            else if (num == 2)
            {
                NovaColuna--;
                dir = 'A';
            }
            else
            {
                NovaColuna++;
                dir = 'D';
            }

            if (!labirinto.EhParede(NovaLinha, NovaColuna))
            {
                Linha = NovaLinha;
                Coluna = NovaColuna;
                DirAtual = dir;
            }
        }

        public void MoverPerserguidor(Labirinto labirinto, Personagem pacman)
        {
            int NovaLinha = Linha;
            int NovaColuna = Coluna;
            char dir;
            int distLinha = Math.Abs(pacman.Linha - Linha);
            int distColuna = Math.Abs(pacman.Coluna - Coluna);

            if (distLinha > distColuna)
            {
                if (pacman.Linha < Linha)
                {
                    NovaLinha--;
                    dir = 'W';
                }
                else
                {
                    NovaLinha++;
                    dir = 'S';
                }
            }
            else
            {
                if (pacman.Coluna < Coluna)
                {
                    NovaColuna--;
                    dir = 'A';
                }
                else
                {
                    NovaColuna++;
                    dir = 'D';
                }
            }
            if (!labirinto.EhParede(NovaLinha, NovaColuna))
            {
                Linha = NovaLinha;
                Coluna = NovaColuna;
                DirAtual = dir;
            }
            else
            {
                MoverAleatorio(labirinto);
            }
        }

        public void MoverPatrulha(Labirinto labirinto)
        {
            int novaLinha = Linha;
            int novaColuna = Coluna;

            if (DirAtual == 'W')
            {
                novaLinha--;
            }
            else if (DirAtual == 'S')
            {
                novaLinha++;
            }
            else if (DirAtual == 'A')
            {
                novaColuna--;
            }
            else
            {
                novaColuna++;
                DirAtual = 'D';
            }

            if (!labirinto.EhParede(novaLinha, novaColuna))
            {
                Linha = novaLinha;
                Coluna = novaColuna;
            }
            else
            {
                if (DirAtual == 'W')
                {
                    DirAtual = 'S';
                }
                else if (DirAtual == 'S')
                {
                    DirAtual = 'W';
                }
                else if (DirAtual == 'A')
                {
                    DirAtual = 'D';
                }
                else
                {
                    DirAtual = 'A';
                }
            }
        }
        public void Mover(Labirinto labirinto, Personagem pacman)
        {
            if (TipoDeMovimento == 1)
            {
                MoverAleatorio(labirinto);
            }

            if (TipoDeMovimento == 2)
            {
                MoverPerserguidor(labirinto, pacman);
            }

            if (TipoDeMovimento == 3)
            {
                MoverPatrulha(labirinto);
            }
        }
    }


    public class Jogador
    {
        public string Nome;
        public int Pontuacao;

        public Jogador(string nome)
        {
            Nome = nome;
            Pontuacao = 0;
        }

        public void AddPontos()
        {
            Pontuacao += 10;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string nome=LerNomeJogador(); 
            Jogador jogador = new Jogador(nome);  
            IniciarPartida(jogador);
        }
         static string LerNomeJogador()
         {
            string nome;
            bool valido;

            do
            {
                Console.WriteLine("Qual seu nome?");
                nome=Console.ReadLine();
                valido=true;

                if (string.IsNullOrWhiteSpace(nome))
                {
                    Console.WriteLine("O nome não pode ser vazio.");
                    valido=false;
                }
            }while (!valido);
            return nome;
         }    
            
            static void IniciarPartida(Jogador jogador)
            {
                
                
            
            Labirinto labirinto = new Labirinto();
            labirinto.GerarLabirinto();

            Personagem pacman = new Personagem(13, 14);
            

            char direcao = ' ';
            bool jogando = true;
            bool perdeu=false;

            Console.Clear();

            Fantasma[] fantasmas = new Fantasma[3];
            fantasmas[0] = new Fantasma(7, 13, 1, 'A', 'W');
            fantasmas[1] = new Fantasma(7, 16, 2, 'A', 'G');
            fantasmas[2] = new Fantasma(13, 8, 3, 'D', 'P');

            while (jogando && labirinto.PastilhasRestantes() > 0)
            {
                while (Console.KeyAvailable)
                {
                    ConsoleKey tecla = Console.ReadKey(true).Key;

                    if (tecla == ConsoleKey.UpArrow || tecla == ConsoleKey.W)
                        direcao = 'W';
                    else if (tecla == ConsoleKey.DownArrow || tecla == ConsoleKey.S)
                        direcao = 'S';
                    else if (tecla == ConsoleKey.LeftArrow || tecla == ConsoleKey.A)
                        direcao = 'A';
                    else if (tecla == ConsoleKey.RightArrow || tecla == ConsoleKey.D)
                        direcao = 'D';
                    else if (tecla == ConsoleKey.Escape)
                        jogando = false;
                }

                MoverPacMan(pacman, labirinto, direcao);

                if (labirinto.TemPastilha(pacman.Linha, pacman.Coluna))
                {
                    labirinto.RemoverPastilha(pacman.Linha, pacman.Coluna);
                    jogador.AddPontos();
                }

                Console.SetCursorPosition(0, 0);
                labirinto.DesenharTabuleiro(pacman, fantasmas);
            
                
                

                Thread.Sleep(150);

                MoverFantasma(labirinto, fantasmas, pacman);

                if (VerificarPacManFantasma(pacman, fantasmas))
                {
                    perdeu=true;
                    jogando = false;
                }
            }

            Console.WriteLine();

            if (labirinto.PastilhasRestantes() == 0)
                Console.WriteLine("Voce comeu todas as pastilhas! Pontuacao final: " + jogador.Pontuacao);
            else
                Console.WriteLine("Jogo encerrado. Pontuacao final: " + jogador.Pontuacao);

        }
        static void MoverPacMan(Personagem pacman, Labirinto labirinto, char direcao)
        {
            int linhaAntiga = pacman.Linha;
            int colunaAntiga = pacman.Coluna;

            pacman.Mover(direcao);

            if (VerificarColisaoParede(labirinto, pacman.Linha, pacman.Coluna))
            {
                pacman.Linha = linhaAntiga;
                pacman.Coluna = colunaAntiga;
            }
        }

        static bool VerificarColisaoParede(Labirinto labirinto, int linha, int coluna)
        {
            return labirinto.EhParede(linha, coluna);
        }

        static void ExibirResultado(Jogador jogador, bool venceu, bool perdeu)
        {
            if (venceu)
            {
                Console.WriteLine("VITORIA!! Você comeu todas as pastilhas");
            }
            else if (perdeu)
            {
                Console.WriteLine("PERDEU!! Um fantasma pegou você");
            }
            else
            {
                Console.WriteLine("Jogo encerrado.");
            }
            Console.WriteLine("Jogador: " + jogador.Nome + " | Pontuacao final: " + jogador.Pontuacao);
        }

        static void MoverFantasma(Labirinto labirinto, Fantasma[] fantasmas, Personagem pacman)
        {
            for (int i = 0; i < fantasmas.Length; i++)
            {
                fantasmas[i].Mover(labirinto, pacman);
            }
        }

         static void ExibirPontuacao(Jogador jogador, Labirinto labirinto)
        {
            Console.WriteLine(("Jogador: " + jogador.Nome + "   Pontuacao: " + jogador.Pontuacao).PadRight(50));
            Console.WriteLine(("Pastilhas restantes: " + labirinto.PastilhasRestantes()).PadRight(50));
            Console.WriteLine("Setas ou WASD para mover | ESC para sair".PadRight(50));
        }
        static bool VerificarPacManFantasma(Personagem pacman, Fantasma[] fantasmas)
        {
            for (int i = 0; i < fantasmas.Length; i++)
            {
                if (pacman.MesmaPosicao(fantasmas[i]))
                {
                    return true;
                }
            }
            return false;
        }
        
    }
}
