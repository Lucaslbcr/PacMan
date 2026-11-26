using System;

namespace PacMan
{
    public class Labirinto
    {
        public [,] char tabuleiro=new char[20,30];
        public int linha;
        public int coluna;
        public int TotalPastilhas; 

        public void PreencherBordas()
        {
            for (int i=0;i<tabuleiro.getLenght(0);i++)
            {
                for (int j=0;i<tabuleiro.getLenght(1);i++)
                {
                    if(i==0 || i==tabuleiro.getLenght(0))
                    {
                        tabuleiro[i,j]='|';
                    }

                    if(j==0 || j==tabuleiro.getLenght(1))
                    {
                        tabuleiro[i,j]=="_";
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
        "#..........###..###..........#",
        "#.###......#......#......###.#",
        "#.###......#......#......###.#",
        "#..........########..........#",
        "#....#..................#....#",
        "#.####..................####.#",
        "#....#........##........#....#",
        "#.##.#..##############..#.##.#",
        "#.............##.............#",
        "#.##.#####....##....#####.##.#",
        "#.............##.............#",
        "##############################"
    };

    for (int i = 0; i < Linha; i++)
    {
        for (int j = 0; j < Coluna; j++)
        {
            if (layout[i][j] == '#')
                Tabuleiro[i, j] = '#';
            else
                Tabuleiro[i, j] = ' ';
        }
    }
}

        public void GerarLabirinto()
        {
           for(int i=0;i<linha;i++)
           {
                for(int j=0;j<coluna;j++)
                {
                    Tabuleiro[i,j]=" ";

                    PreencherBordas();
                    PosicionarBlocosFixos();
                }
           }
        }

        public void PosicionarPastilhas()
        {
            int qntdpastilhas=0;
            for(int i=0; i<tabuleiro.getLenght(0); i++)
            {
                for(int j=0;j<tabuleiro.getLenght(1);j++)
                {
                    bool naCasaFantasmas = i >= 8 && i <= 11 && j >= 11 && j <= 18;
                    bool inicioPacMan = (i == 13 && j == 14);
                    if (tabuleiro[i, j] == ' ' && !naCasaFantasmas && !inicioPacMan)
                    {
                        tabuleiro[i,j]='●';
                        qntdpastilhas++;
                    }

                    if(i>=8 && i<=11 && j<=11 && j<=18 || tabuleiro[13,14])
                    {
                        tabuleiro[i,j]=' ';
                    }
                }
            }
            TotalPastilhas=qntdpastilhas;
        }

        public bool EhParede(int linha, int coluna)
        {
            if(tabuleiro[linha,coluna]=='#'||tabuleiro[linha,coluna]=='|' || tabuleiro[linha,coluna]=='_')
            {
                return true;
            }
            return false;
        }

        public bool TemPastilha(int linha, int coluna)
        {
           if(tabuleiro[linha,coluna]=='●')
           {
                return true;
           }
           return false;
        }

        public void RemoverPastilha(int linha,int coluna)
        {
            if(TemPastilha(linha,coluna))
            {
                tabuleiro[linha,coluna]=' ';
            }
        }

        public int PastilhasRestantes()
        {
            int PastilhasSobrando=0;
            for(int i=0;i<tabuleiro.getLenght(0);i++)
            {
                for(int j=0;j<tabuleiro.getLenght(1);j++)
                {
                    if(tabuleiro[i,j]=='●')
                    {
                        PastilhasSobrando++;
                    }
                }
            }
            return PastilhasSobrando;
        }

        public void DesenharTabuleiro()
        {
            for(int i=0;i<tabuleiro.getLenght(0);i++)
            {
                for(int j=0;tabuleiro.getLenght(1);j++)
                {
                    Console.Write(tabuleiro[i,j]);
                }
                Console.WriteLine();
            }
        }
    }

    class Personagem
    {
        public int Linha;
        public int Coluna;
        public Personagem(int linha, int coluna)
        {
            Linha=linha;
            Coluna=coluna;
        }

        public void Mover(char wasd)
        {
            if(wasd=='W'||wasd=='w')
            {
                Linha--;
            }
            else if(wasd=='A'||wasd=='a')
            {
                Coluna--;
            }
            else if(wasd=='S'||wasd=='s')
            {
                Linha++;
            }
            else if(wasd=='D'|| wasd=='d')
            {
                Coluna++;
            }
        }

        public bool MesmaPosicao(Personagem inimigo)
        {
            if(Linha==Linha.inimigo && Coluna==Coluna.inimigo)
            {
                return true;
            }
            else {return false;}
        }
    }

    class Jogador
    {
        string Nome;
        int Pontuacao;

        public int AddPontos()
        {
            Pontuacao+=10;
        }
    }
    
    
    
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
