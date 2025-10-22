namespace TestProject1
{
    public class Chorrotuga : Pokemon //Squirtle

    {
        public Chorrotuga() : base("Chorrotuga", PokemonType.Water, PokemonType.Ground)
        {
            Level = 1;
            Attack = 49;
            Defense = 49;
            SpAttack = 65;
            SpDefense = 65;
        }
    }
}