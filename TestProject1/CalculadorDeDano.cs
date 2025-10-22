using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    internal static class CalculadorDeDano 
    {
        public static float CalculadorDeMod(Move move,Pokemon Defiende ,Pokemon Ataque, float mod)
        {
            float DMG = 0f;
            if (move.moveType == Move.MoveType.Physical)
            {
                DMG = ((2f*((float)Ataque.Level/5f)+2f)*((float)move.BasePower*((float)Ataque.Attack/(float)Defiende.Defense)) / 50f) * mod; 
               
            }
            else
            {
                DMG = ((2f * ((float)Ataque.Level / 5f) + 2f) * ((float)move.BasePower * ((float)Ataque.SpAttack / (float)Defiende.SpDefense)) / 50f) * mod;
                
            }
            return (float)Math.Round(DMG);

            
        }
      
        
    }
}
