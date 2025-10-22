using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    internal class jolteon:Pokemon
    {
       
            public jolteon() : base("jolteon", PokemonType.Electric)
            {
                Level = 1;
                Attack = 49;
                Defense = 49;
                SpAttack = 65;
                SpDefense = 65;
            }
        
    }
}
