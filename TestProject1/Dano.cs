using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
     internal static class Dano
    {
        public static Dictionary<PokemonType, Dictionary<PokemonType, float>> danos = new Dictionary<PokemonType, Dictionary<PokemonType, float>>
        {
            { PokemonType.Rock, new Dictionary <PokemonType, float>
                {
                    { PokemonType.Ground, 1/2 }, { PokemonType.Water, 1 }, { PokemonType.Electric, 1 },
                    { PokemonType.Fire, 2 }, { PokemonType.Grass, 1/2}, { PokemonType.Ghost, 1 },
                    { PokemonType.Poison, 1 }, { PokemonType.Psychic, 1}, { PokemonType.Bug, 2 },
                    { PokemonType.Rock,1}
                }
            },

            { PokemonType.Ground, new Dictionary <PokemonType, float>
                {
                    { PokemonType.Ground, 1 }, { PokemonType.Water, 1 }, { PokemonType.Electric, 2 },
                    { PokemonType.Fire, 1 }, { PokemonType.Grass, 1/2}, { PokemonType.Ghost, 1 },
                    { PokemonType.Poison, 1 }, { PokemonType.Psychic, 1}, { PokemonType.Bug, 1/2 },
                    { PokemonType.Rock,2}
                }
            },

            { PokemonType.Water, new Dictionary <PokemonType, float>
                {
                    { PokemonType.Ground, 2 }, { PokemonType.Water, 1/2 }, { PokemonType.Electric, 1 },
                    { PokemonType.Fire, 2 }, { PokemonType.Grass, 1/2}, { PokemonType.Ghost, 1 },
                    { PokemonType.Poison, 1 }, { PokemonType.Psychic, 1}, { PokemonType.Bug, 1 },
                    { PokemonType.Rock,2}
                }
            },

            { PokemonType.Electric, new Dictionary <PokemonType, float>
                {
                    { PokemonType.Ground, 0 }, { PokemonType.Water, 2 }, { PokemonType.Electric, 1/2 },
                    { PokemonType.Fire, 1 }, { PokemonType.Grass, 1/2}, { PokemonType.Ghost, 1 },
                    { PokemonType.Poison, 1 }, { PokemonType.Psychic, 1}, { PokemonType.Bug, 1 },
                    { PokemonType.Rock,1}
                }
            },

            { PokemonType.Fire, new Dictionary <PokemonType, float>
                {
                    { PokemonType.Ground, 1 }, { PokemonType.Water, 1/2}, { PokemonType.Electric, 1 },
                    { PokemonType.Fire, 1/2}, { PokemonType.Grass, 2}, { PokemonType.Ghost, 1 },
                    { PokemonType.Poison, 1 }, { PokemonType.Psychic, 1}, { PokemonType.Bug, 2 },
                    { PokemonType.Rock,1/2}
                }

            },


            { PokemonType.Fire, new Dictionary <PokemonType, float>
                {
                    { PokemonType.Ground, 1 }, { PokemonType.Water, 1/2}, { PokemonType.Electric, 1 },
                    { PokemonType.Fire, 1/2}, { PokemonType.Grass, 2}, { PokemonType.Ghost, 1 },
                    { PokemonType.Poison, 1 }, { PokemonType.Psychic, 1}, { PokemonType.Bug, 2 },
                    { PokemonType.Rock,1/2}
                }

            },


            { PokemonType.Grass, new Dictionary <PokemonType, float>
                {
                    { PokemonType.Ground, 2 }, { PokemonType.Water, 2}, { PokemonType.Electric, 1 },
                    { PokemonType.Fire, 1/2}, { PokemonType.Grass, 1/2}, { PokemonType.Ghost, 1 },
                    { PokemonType.Poison, 1/2 }, { PokemonType.Psychic, 1}, { PokemonType.Bug, 1 / 2 },
                    { PokemonType.Rock,2}
                }

            },


            { PokemonType.Ghost, new Dictionary <PokemonType, float>
                {
                    { PokemonType.Ground, 1 }, { PokemonType.Water, 1}, { PokemonType.Electric, 1 },
                    { PokemonType.Fire, 1}, { PokemonType.Grass, 1}, { PokemonType.Ghost, 2 },
                    { PokemonType.Poison, 1 }, { PokemonType.Psychic, 2}, { PokemonType.Bug, 1 },
                    { PokemonType.Rock,1}
                }

            },

            { PokemonType.Poison, new Dictionary <PokemonType, float>
                {
                   { PokemonType.Ground, 1/2 }, { PokemonType.Water, 1}, { PokemonType.Electric, 1 },
                    { PokemonType.Fire, 1}, { PokemonType.Grass, 2}, { PokemonType.Ghost, 1 / 2 },
                    { PokemonType.Poison, 1 / 2 }, { PokemonType.Psychic, 1}, { PokemonType.Bug, 1 },
                    { PokemonType.Rock,1/2}
                }

            },



            { PokemonType.Psychic, new Dictionary <PokemonType, float>
                {
                     { PokemonType.Ground, 1 }, { PokemonType.Water, 1}, { PokemonType.Electric, 1 },
                    { PokemonType.Fire, 1}, { PokemonType.Grass, 1}, { PokemonType.Ghost, 1 },
                    { PokemonType.Poison, 2 }, { PokemonType.Psychic, 1/2}, { PokemonType.Bug, 1 },
                    { PokemonType.Rock,1}
                }

            },



            { PokemonType.Bug, new Dictionary <PokemonType, float>
                {
                     { PokemonType.Ground, 1 }, { PokemonType.Water, 1}, { PokemonType.Electric, 1 },
                    { PokemonType.Fire, 1/2}, { PokemonType.Grass, 2}, { PokemonType.Ghost, 1/5 },
                    { PokemonType.Poison, 1/5 }, { PokemonType.Psychic, 2}, { PokemonType.Bug, 1 },
                    { PokemonType.Rock,1}
                }



            }




        };

        public static float  encontrar (Move ataque, List<PokemonType> defensas)
        {
            float mod = 1;

            
                foreach (PokemonType defensa in defensas)
                {
                    if (danos.ContainsKey ( ataque.type)&& danos.ContainsKey (defensa))
                    {
                        mod *= danos[ataque.type][defensa];
                    }
                }
            
            return mod;
        }
            
    }
}
