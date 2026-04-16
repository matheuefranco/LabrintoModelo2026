using System;
using System.Collections.Generic;
class Labirinto
{
    private const int limit = 10;

    static void mostrarLabirinto(char[,] array)
    {
        for (int i = 0; i < limit; i++)
        {
            Console.WriteLine();
            for (int j = 0; j < limit; j++)
            {
                Console.Write($" {array[i, j]} ");
            }
        }
        Console.WriteLine();
    }

    static void criarLabirinto(char[,] meuLab)
    {
        Random random = new Random();
        for (int i = 0; i < limit; i++)
        {
            for (int j = 0; j < limit; j++)
            {
                meuLab[i, j] = random.Next(4) == 1 ? '|' : '.';
            }
        }

        for (int i = 0; i < limit; i++)
        {
            meuLab[0, i] = '*';
            meuLab[limit - 1, i] = '*';
            meuLab[i, 0] = '*';
            meuLab[i, limit - 1] = '*';
        }

        int x = random.Next(limit);
        int y = random.Next(limit);
        meuLab[x, y] = 'Q'; 
    }

    static void percorrerLabirinto(char[,] labirinto, int i, int j)
    {   
        Stack<int> pilhaI = new Stack<int>();
        Stack<int> pilhaJ = new Stack<int>();

        while(true){
            labirinto[i,j]='v';
            if(labirinto[i,j+1]=='.')
            {
                pilhaI.Push(i);
                pilhaJ.Push(j);
                j++;
            }
            // else if baixo
            //else if atras
            // else cima
            // volta - pega o pop da pilha
            // i = pilhaI.pop e j .... i,j = 'x'
            //se pilha vazio ... impossivel achar

            Thread.Sleep(300);
            Console.Clear();
            mostrarLabirinto(labirinto);

        }    



        
    }

    static void Main(string[] args)
    {
        char[,] meuLabirinto = new char[limit, limit];
        int posX, posY;
        criarLabirinto(meuLabirinto);
        mostrarLabirinto(meuLabirinto);
        Console.WriteLine("\nPosições iniciais (linha e coluna):");
        posX = Convert.ToInt32( Console.ReadLine());
        posY = Convert.ToInt32(Console.ReadLine());
        percorrerLabirinto(meuLabirinto, posX, posY);
        Console.ReadKey();
    }
}