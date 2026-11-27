
using System;

class SnakeGame
{
    static void Main()
    {
        const int larghezza = 20;
        const int altezza = 10;

        int[] snakeX = new int[200];
        int[] snakeY = new int[200];

        int lunghezza = 3;

        snakeX[0] = 5;
        snakeY[0] = 5;

        snakeX[1] = 4;
        snakeY[1] = 5;

        snakeX[2] = 3;
        snakeY[2] = 5;

        int ciboX = 10;
        int ciboY = 5;

        int direzione = 2;
        // 0 = su, 1 = giù, 2 = destra, 3 = sinistra

        int punteggio = 0;
        bool gameOver = false;

        Console.CursorVisible = false;

        while (!gameOver)
        {
            // Legge il tasto premuto senza bloccare il gioco
            if (Console.KeyAvailable)
            {
                ConsoleKey tasto = Console.ReadKey(true).Key;

                if (tasto == ConsoleKey.UpArrow && direzione != 1)
                    direzione = 0;

                else if (tasto == ConsoleKey.DownArrow && direzione != 0)
                    direzione = 1;

                else if (tasto == ConsoleKey.RightArrow && direzione != 3)
                    direzione = 2;

                else if (tasto == ConsoleKey.LeftArrow && direzione != 2)
                    direzione = 3;
            }

            // Calcola la nuova posizione della testa
            int nuovaX = snakeX[0];
            int nuovaY = snakeY[0];

            if (direzione == 0)
                nuovaY--;
            else if (direzione == 1)
                nuovaY++;
            else if (direzione == 2)
                nuovaX++;
            else if (direzione == 3)
                nuovaX--;

            // Controlla i bordi
            if (nuovaX < 0 || nuovaX >= larghezza ||
                nuovaY < 0 || nuovaY >= altezza)
            {
                gameOver = true;
                break;
            }

            // Controlla se il serpente colpisce se stesso
            bool mangia = nuovaX == ciboX && nuovaY == ciboY;

            int limite = mangia ? lunghezza : lunghezza - 1;

            for (int i = 0; i < limite; i++)
            {
                if (snakeX[i] == nuovaX && snakeY[i] == nuovaY)
                {
                    gameOver = true;
                    break;
                }
            }

            if (gameOver)
                break;

            // Sposta il corpo dalla coda verso la testa
            if (mangia && lunghezza < snakeX.Length)
                lunghezza++;

            for (int i = lunghezza - 1; i > 0; i--)
            {
                snakeX[i] = snakeX[i - 1];
                snakeY[i] = snakeY[i - 1];
            }

            snakeX[0] = nuovaX;
            snakeY[0] = nuovaY;

            // Gestisce il cibo
            if (mangia)
            {
                punteggio += 10;

                do
                {
                    ciboX = new Random().Next(larghezza);
                    ciboY = new Random().Next(altezza);
                }
                while (CiboSulSerpente(
                    snakeX, snakeY, lunghezza, ciboX, ciboY));
            }

            // Disegna il campo
            Console.SetCursorPosition(0, 0);

            for (int y = 0; y < altezza; y++)
            {
                for (int x = 0; x < larghezza; x++)
                {
                    char simbolo = ' ';

                    if (x == ciboX && y == ciboY)
                        simbolo = '*';

                    for (int i = 0; i < lunghezza; i++)
                    {
                        if (snakeX[i] == x && snakeY[i] == y)
                        {
                            simbolo = i == 0 ? 'O' : 'o';
                            break;
                        }
                    }

                    Console.Write(simbolo);
                }

                Console.WriteLine();
            }

            Console.WriteLine("Punteggio: " + punteggio);
            Console.WriteLine("Frecce = movimento");

            // Rallenta il movimento senza usare Timer
            System.Threading.Thread.Sleep(150);
        }

        Console.CursorVisible = true;
        Console.WriteLine();
        Console.WriteLine("GAME OVER!");
        Console.WriteLine("Punteggio finale: " + punteggio);
    }

    static bool CiboSulSerpente(
        int[] snakeX, int[] snakeY,
        int lunghezza, int ciboX, int ciboY)
    {
        for (int i = 0; i < lunghezza; i++)
        {
            if (snakeX[i] == ciboX && snakeY[i] == ciboY)
                return true;
        }

        return false;
    }
}
