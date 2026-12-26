using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TronEksamensprojekt
{
    enum Retning
    {
        Op,
        Ned,
        Hojre,
        Venstre
    }
    internal class Spiller
    {
        
        public int X {  get;  set; }
        public  int Y { get; set; }
        public Retning NuvarendeRetning { get; set; }

        public ConsoleColor Farve { get; set; }

        public List<(int x, int y, DateTime tid)> spor {  get; set; }
        public Spiller(int startX, int StartY, ConsoleColor farve, Retning startRetning)
        {
            X = startX;
            Y = StartY;
            Farve = farve;
            NuvarendeRetning = startRetning;
            spor = new List<(int x, int y, DateTime tid)>();
        }
        
        //ændre retning, men forhindre 180 grader vending
        public void SkiftRetning(Retning nyRetning)
        {
            if ((NuvarendeRetning == Retning.Op && nyRetning == Retning.Ned) || 
                (NuvarendeRetning == Retning.Ned && nyRetning == Retning.Op) ||
                (NuvarendeRetning == Retning.Hojre && nyRetning == Retning.Venstre) ||
                (NuvarendeRetning == Retning.Venstre && nyRetning == Retning.Hojre))
            {
                return;
            }

            NuvarendeRetning = nyRetning;

        }

        public void Move()
        {
            spor.Add((X, Y, DateTime.Now)); // gemmer positioner som spor (kollision)

            switch (NuvarendeRetning)
            {
                case Retning.Op: Y--; break;
                case Retning.Ned: Y++; break;
                case Retning.Venstre: X--; break;
                case Retning.Hojre: X++; break;
            }
        }
       
        

        public void Tegn()
        {
            Console.ForegroundColor = Farve;


            foreach (var pos in spor)
            {
                Console.SetCursorPosition(pos.x, pos.y);
                Console.WriteLine("█");
            }

            Console.SetCursorPosition(X, Y);
            Console.WriteLine("o");
        }

        
        
        public bool Kollision()
        {
            if (spor.Any(s => s.x == X && s.y == Y))
            {
                Console.WriteLine("Kollision med eget spor");
                return true;
            }
            else if (X == 0 || X == 58)
            {
                Console.WriteLine("Kollision med banekant");
                return true;
            }
            else if (Y == 0 || Y == 15)
            {
                Console.WriteLine("Kollision med banekant");
                return true;
            }
            else return false;
        }
    }
}
