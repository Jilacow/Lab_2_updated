using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_updated
{
    public class Dice
    {
        private readonly int numberOfDice;
        private readonly int sidesPerDice;
        private readonly int modifier;
        private readonly Random rng = new();

        public Dice(int numberOfDice, int sidesPerDice, int modifier)
        {
            this.numberOfDice = numberOfDice;
            this.sidesPerDice = sidesPerDice;
            this.modifier = modifier;
        }

        public int Throw()
        {
            int total = 0;
            for (int i = 0; i < numberOfDice; i++)
                total += rng.Next(1, sidesPerDice + 1);
            return total + modifier;
        }

        public override string ToString() => $"{numberOfDice}d{sidesPerDice}+{modifier}";
    }

}
