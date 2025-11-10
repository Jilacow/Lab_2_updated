using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_updated
{
    public abstract class Enemy : LevelElement
    {
        // Provide safe defaults so non-nullable requirement is satisfied
        public string Name { get; protected set; } = string.Empty;
        public int HP { get; set; }
        public Dice AttackDice { get; protected set; } = new Dice(1, 1, 0);
        public Dice DefenceDice { get; protected set; } = new Dice(1, 1, 0);

        public abstract void Update(Player player, List<LevelElement> elements);
    }

}
