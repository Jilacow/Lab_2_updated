using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_updated
{
    public abstract class LevelElement
    {
        public int X { get; set; }
        public int Y { get; set; }
        public char Symbol { get; protected set; }
        public ConsoleColor Color { get; protected set; }

        public virtual void Draw(Player player)
        {
            double dist = Math.Sqrt(Math.Pow(X - player.X, 2) + Math.Pow(Y - player.Y, 2));
            if (this is Wall || dist <= 5)
            {
                Console.SetCursorPosition(X, Y);
                Console.ForegroundColor = Color;
                Console.Write(Symbol);
                Console.ResetColor();
            }
        }
    }

}
