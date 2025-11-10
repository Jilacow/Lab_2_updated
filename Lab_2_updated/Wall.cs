using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_updated
{
    public class Wall : LevelElement
    {
        public Wall(int x, int y)
        {
            X = x;
            Y = y;
            Symbol = '#';
            Color = ConsoleColor.Gray;
        }
    }

}
