using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_updated
{
    public static class Game
    {
        public static void Attack(LevelElement attacker, LevelElement defender)
        {
            if (attacker is Player p1 && defender is Enemy e1)
            {
                int attack = p1.AttackDice.Throw();
                int defense = e1.DefenceDice.Throw();
                int damage = attack - defense;
                if (damage > 0) e1.HP -= damage;

                if (e1.HP > 0)
                {
                    int retaliation = e1.AttackDice.Throw() - p1.DefenceDice.Throw();
                    if (retaliation > 0) p1.HP -= retaliation;
                }
            }
            else if (attacker is Enemy e2 && defender is Player p2)
            {
                int attack = e2.AttackDice.Throw();
                int defense = p2.DefenceDice.Throw();
                int damage = attack - defense;
                if (damage > 0) p2.HP -= damage;

                if (p2.HP > 0)
                {
                    int retaliation = p2.AttackDice.Throw() - e2.DefenceDice.Throw();
                    if (retaliation > 0) e2.HP -= retaliation;
                }
            }
        }
    }

}
