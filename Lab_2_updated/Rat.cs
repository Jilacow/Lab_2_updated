using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_updated
{
    public class Rat : Enemy
    {
        private readonly Random rand = new();

        public Rat(int x, int y)
        {
            Name = "Rat";
            X = x;
            Y = y;
            HP = 10;
            AttackDice = new Dice(1, 6, 3);
            DefenceDice = new Dice(1, 6, 1);
            Symbol = 'r';
            Color = ConsoleColor.DarkRed;
        }

        public override void Update(Player player, List<LevelElement> elements)
        {
            int dx = 0, dy = 0;
            switch (rand.Next(4))
            {
                case 0: dy = -1; break;
                case 1: dy = 1; break;
                case 2: dx = -1; break;
                case 3: dx = 1; break;
            }

            TryMove(dx, dy, player, elements);
        }

        private void TryMove(int dx, int dy, Player player, List<LevelElement> elements)
        {
            int newX = X + dx;
            int newY = Y + dy;

            if (player.X == newX && player.Y == newY)
            {
                Game.Attack(this, player);
                return;
            }

            if (!elements.Any(e => e.X == newX && e.Y == newY && (e is Wall || e is Enemy)))
            {
                X = newX;
                Y = newY;
            }
        }
    }
}
