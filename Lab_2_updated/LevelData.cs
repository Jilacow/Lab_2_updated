using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_updated
{
    public class LevelData
    {
        private readonly List<LevelElement> elements = new();
        public IReadOnlyList<LevelElement> Elements => elements;
        public Player? Player { get; private set; }

        public void AddElement(LevelElement el) => elements.Add(el);
        public bool RemoveElement(LevelElement el) => elements.Remove(el);

        public void Load(string filename)
        {
            var lines = File.ReadAllLines(filename);
            for (int y = 0; y < lines.Length; y++)
            {
                var line = lines[y];
                for (int x = 0; x < line.Length; x++)
                {
                    char c = line[x];
                    switch (c)
                    {
                        case '#': elements.Add(new Wall(x, y)); break;
                        case 'r': elements.Add(new Rat(x, y)); break;
                        case 's': elements.Add(new Snake(x, y)); break;
                        case '@': Player = new Player(x, y); break;
                    }
                }
            }
        }
    }

}
