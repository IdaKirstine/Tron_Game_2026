using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Media;
using System.Net;
using System.Linq;

namespace TronEksamensprojekt
{
    internal class Program
    {
         static SoundPlayer musik = new SoundPlayer("Tron.wav");
         static SoundPlayer baneKonstruktion = new SoundPlayer("TegnBane.wav");
         static SoundPlayer GameOver = new SoundPlayer("Crash.wav");
        static void Main(string[] args)
        {
            
            musik.PlayLooping(); //spiller musik på loop
            Thread.Sleep(900);


            int j = 20; //bruges til rød motorcykels animation
            Console.CursorVisible = false; //gemmer cursoren så når sporerne printes gennem iterationerne, kan man ikke se cursoren flytte sig

            

            //printer sej motocykel animation
            for (int i = 0; i <= 20; i++)
            {
                // blå motorcykel der bevæger sig mod højre
                Console.SetCursorPosition(i, 0);
                Console.ForegroundColor = ConsoleColor.Blue; //spiller 1
                Console.Write("█ o=o");

                // rød motorcykel der bevæger sig mod venstre
                Console.SetCursorPosition(j--, 4);
                Console.ForegroundColor = ConsoleColor.Red; //spiller 2
                Console.Write("o=o █");
                Thread.Sleep(100);


            }

            //introduktion
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.SetCursorPosition(2, 2);
            Console.WriteLine("Velkommen til TRON!");
            Console.SetCursorPosition(0, 6);
            Console.WriteLine("Regler for spillet: ");
            Console.WriteLine("To spillere styrer hver sin motorcykel. Motorcyklen kan dreje men aldrig stoppe.");

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Spiller 1: W,S,A,D");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Spiller 2: piltaster");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Hver motorcykel efterlader et spor, undgå kollisioner med spor, andre spiller og banens kanter");
            Console.WriteLine("Den spiller der overlever længst tid, vinder.");
            Console.WriteLine("Held og lykke...");

            Console.WriteLine("Tryk på hvilken som helst knap for at fortsætte.");
            Console.ReadKey(true);

            // opret 2 objekter
            Spiller spillerWASD = new Spiller(29, 7, ConsoleColor.Blue, Retning.Venstre);
            Spiller spillerPil = new Spiller(30, 7, ConsoleColor.Red, Retning.Hojre);

            int vinder = StartSpil(spillerWASD, spillerPil);
            

            while (!SlutSkarm(vinder))
            {
                 spillerWASD = new Spiller(29, 7, ConsoleColor.Blue, Retning.Venstre);
                 spillerPil = new Spiller(30, 7, ConsoleColor.Red, Retning.Hojre);
                 vinder = StartSpil(spillerWASD, spillerPil);
            }
            
        }

        static void TegnBane()
        {
            musik.Stop();
            baneKonstruktion.Play();

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            //toppen

            int j = 29;
            for (int i = 30; i <= 60; i++)
            {
                Console.SetCursorPosition(i, 0);
                Console.Write("_");
                Console.SetCursorPosition(j--, 0);
                Console.Write("_");

                if (j == 1) break;
                Thread.Sleep(50);
            }
            //siderne
            int k = 1;
            for (int i = 1; i <= 15; i++)
            {
                Console.SetCursorPosition(58, i);
                Console.Write("|");

                Console.SetCursorPosition(1, k++);
                Console.Write("|");

                if (k == 15) break;
                Thread.Sleep(50);
            }

            //bunden
            int h = 58;
            for (int i = 1; i <= 31; i++)
            {
                Console.SetCursorPosition(i, 15);
                Console.Write("¯");
                Console.SetCursorPosition(h--, 15);
                Console.Write("¯");

                if (h == 29) break;
                Thread.Sleep(50);
            }
        }

        static int StartSpil(Spiller spiller1, Spiller spiller2)
        {
            
            TegnBane();

            musik.PlayLooping();
            //tjekker om spillerne vil ændre retning af deres motorcykel
            while (true)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    //spiller 1
                    if (key == ConsoleKey.W) spiller1.SkiftRetning(Retning.Op);
                    if (key == ConsoleKey.A) spiller1.SkiftRetning(Retning.Venstre);
                    if (key == ConsoleKey.S) spiller1.SkiftRetning(Retning.Ned);
                    if (key == ConsoleKey.D) spiller1.SkiftRetning(Retning.Hojre);
                    //spiller 2
                    if (key == ConsoleKey.UpArrow) spiller2.SkiftRetning(Retning.Op);
                    if (key == ConsoleKey.LeftArrow) spiller2.SkiftRetning(Retning.Venstre);
                    if (key == ConsoleKey.DownArrow) spiller2.SkiftRetning(Retning.Ned);
                    if (key == ConsoleKey.RightArrow) spiller2.SkiftRetning(Retning.Hojre);


                }
                //gemmer spillernes bevægelse
                spiller1.Move();
                spiller2.Move();

                //tjekker for kollision med spor og banekant
                if (spiller1.Kollision() || spiller2.spor.Any(s => s.x == spiller1.X && s.y == spiller1.Y))
                {
                    musik.Stop();
                    GameOver.Play();
                    return 2;
                }
                if (spiller2.Kollision() || spiller1.spor.Any(s => s.x == spiller2.X && s.y == spiller2.Y))
                {
                    musik.Stop();
                    GameOver.Play();
                    return 1;
                }

                //tegner spillerne i deres "nye" position
                spiller1.Tegn();
                spiller2.Tegn();

                OpdaterSpor(spiller1);
                OpdaterSpor(spiller2);

                Thread.Sleep(300); //de kør meget langsomt
            }
        }

        static bool SlutSkarm(int vinder)
        {
            Console.Clear();
            Console.SetCursorPosition(2, 3);
            Console.ResetColor();
            Console.WriteLine("GAME OVER");

            if (vinder == 1)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
            }
            else if (vinder == 2)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else
            {
                Console.WriteLine("Fejl. Vinder ikke fundet.");
            }

                for (int i = 0; i <= 17; i++)
                {
                    Console.SetCursorPosition(i, 5);
                    Console.Write("█ o=o");
                    Thread.Sleep(100);
                }
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(0, 7);
            Console.WriteLine("Spiller {0} vinder", vinder);
            Console.WriteLine("\nTryk på 'R' for genstart");
            Console.WriteLine("Tryk på 'Q' for at afslutte");
            while (true)
            {
                string brugerSvar = Console.ReadLine().ToLower();
                switch (brugerSvar)
                {
                    case "r": Console.WriteLine("Spillet starter igen"); return false;
                    case "q": Console.ReadKey(true); return true;
                    default:
                        Console.WriteLine("tast venligst en af mulighederne!");break;
                      

                }
            }
        }

        

        static void OpdaterSpor(Spiller spiller)
        {
            foreach (var s in spiller.spor.ToList())
            {
                double levetid = (DateTime.Now - s.tid).TotalSeconds;

                if (levetid >25 && levetid < 28)
                {
                    Console.SetCursorPosition(s.x, s.y);

                    if (spiller.Farve == ConsoleColor.Blue)
                        Console.ForegroundColor = ConsoleColor.DarkBlue;
                    else
                        Console.ForegroundColor = ConsoleColor.DarkRed;

                    Console.Write("█");
                }
                               
                else if (levetid > 28)
                {
                    Console.SetCursorPosition(s.x, s.y);
                    Console.Write(" ");
                    spiller.spor.Remove(s);
                }   
            }
        }
    }
}
