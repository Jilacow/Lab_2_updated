using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_updated
{
    class Program
    {
        static void Main()
        {
            Console.CursorVisible = false;

            // Windows-only console size calls to avoid platform warnings
            if (OperatingSystem.IsWindows())
            {
                try
                {
                    Console.SetWindowSize(80, 25);
                    Console.SetBufferSize(80, 25);
                }
                catch
                {
                    // ignore if not allowed
                }
            }

            var level = new LevelData();
            level.Load("Level1.txt");
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Level1.txt");
            level.Load(path);


            if (level.Player == null)
            {
                Console.WriteLine("Error: No player '@' found in level file!");
                return;
            }

            // Promote to non-null local variable so compiler won't warn when passing to Draw/Update
            Player player = level.Player!;

            while (true)
            {
                Console.Clear();

                // Use the non-nullable local 'player'
                foreach (var el in level.Elements)
                    el.Draw(player);
                player.Draw(player);

                Console.SetCursorPosition(0, 22);
                Console.Write($"HP: {player.HP}   Enemies: {level.Elements.OfType<Enemy>().Count()}");

                if (player.HP <= 0)
                {
                    Console.Clear();
                    Console.WriteLine("Game Over!");
                    break;
                }

                var key = Console.ReadKey(true).Key;
                int dx = 0, dy = 0;
                switch (key)
                {
                    case ConsoleKey.W: dy = -1; break;
                    case ConsoleKey.S: dy = 1; break;
                    case ConsoleKey.A: dx = -1; break;
                    case ConsoleKey.D: dx = 1; break;
                    case ConsoleKey.Escape: return;
                }

                player.Move(dx, dy, level.Elements.ToList());

                // iterate a copy so we can remove safely
                foreach (var enemy in level.Elements.OfType<Enemy>().ToList())
                {
                    enemy.Update(player, level.Elements.ToList());

                    if (enemy.HP <= 0)
                        level.RemoveElement(enemy); // <-- use RemoveElement on LevelData, not .Remove on IReadOnlyList
                }
            }
        }
    }
}
