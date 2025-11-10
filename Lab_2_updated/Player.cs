using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_updated
{
    public class Player : LevelElement
    {
        public int HP { get; set; } = 100;
        public Dice AttackDice { get; } = new Dice(2, 6, 2);
        public Dice DefenceDice { get; } = new Dice(2, 6, 0);

        public Player(int x, int y)
        {
            X = x;
            Y = y;
            Symbol = '@';
            Color = ConsoleColor.White;
        }

        public void Move(int dx, int dy, List<LevelElement> elements)
        {
            int newX = X + dx;
            int newY = Y + dy;

            var enemy = elements.OfType<Enemy>().FirstOrDefault(e => e.X == newX && e.Y == newY);
            if (enemy != null)
            {
                Game.Attack(this, enemy);
                return;
            }

            if (!elements.Any(e => e.X == newX && e.Y == newY && e is Wall))
            {
                X = newX;
                Y = newY;
            }
        }
    }
}
