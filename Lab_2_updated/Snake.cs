using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_updated
{
    public class Snake : Enemy
    {
        public Snake(int x, int y)
        {
            Name = "Snake";
            X = x;
            Y = y;
            HP = 25;
            AttackDice = new Dice(3, 4, 2);
            DefenceDice = new Dice(1, 8, 5);
            Symbol = 's';
            Color = ConsoleColor.Green;
        }

        public override void Update(Player player, List<LevelElement> elements)
        {
            double dist = Math.Sqrt(Math.Pow(X - player.X, 2) + Math.Pow(Y - player.Y, 2));
            if (dist <= 2)
            {
                // move towards player (normalize sign)
                int dx = X > player.X ? -1 : (X < player.X ? 1 : 0);
                int dy = Y > player.Y ? -1 : (Y < player.Y ? 1 : 0);

                TryMove(dx, dy, player, elements);
            }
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
