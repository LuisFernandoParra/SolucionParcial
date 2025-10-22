using NUnit.Framework.Legacy;

namespace TestProject1
{
    public class Tests
    {
        //[SetUp]
        //public void Setup()
        //{
        //}

        //[TestCase(40)]
        //[TestCase(0)]
        //[TestCase(-90)]
        //[TestCase(256)]
        //public void TestMoveCreation(int poder)
        //{
        //    var move = new Move("Water Gun", PokemonType.Water, Move.MoveType.Special, poder);


        //    ClassicAssert.LessOrEqual(move.BasePower, 255);
        //    ClassicAssert.GreaterOrEqual(move.BasePower, 1);
        //}

        //[Test]
        //public void TestDefaultMovePower()
        //{
        //    Move move1 = new Move("Water Gun", PokemonType.Water, Move.MoveType.Special);
        //    Assert.That(move1.BasePower, Is.EqualTo(100));
        //}

        //[Test]
        //public void TestPokemonCreation()
        //{
        //    Pokemon squirtle = new Pokemon("Squirtle", PokemonType.Water);

        //    Assert.That(squirtle.Level, Is.EqualTo(1));
        //    Assert.That(squirtle.Attack, Is.EqualTo(10));
        //    Assert.That(squirtle.Defense, Is.EqualTo(10));
        //    Assert.That(squirtle.SpAttack, Is.EqualTo(10));
        //    Assert.That(squirtle.SpDefense, Is.EqualTo(10));
        //}

        //[TestCase(PokemonType.Electric, PokemonType.Ground, 0.0)]
        //[TestCase(PokemonType.Grass, PokemonType.Fire, 0.5)]
        //[TestCase(PokemonType.Psychic, PokemonType.Ghost, 1.0)]
        //[TestCase(PokemonType.Rock, PokemonType.Bug, 2.0)]
        //public void CalcularUnSoloTipo(PokemonType attackType, PokemonType defenderType, double expectedMod)
        //{
        //    // Act
        //    double actualMod = Dano.encontrar(new List<PokemonType> { attackType }, new List<PokemonType> { defenderType });

        //    // Assert
        //    Assert.That(actualMod, Is.EqualTo(expectedMod));
        //}

        //[TestCase(PokemonType.Ground, PokemonType.Electric, PokemonType.Poison, 4.0)]
        //[TestCase(PokemonType.Electric, PokemonType.Water, PokemonType.Ground, 0.0)]
        //[TestCase(PokemonType.Fire, PokemonType.Water, PokemonType.Bug, 1.0)]
        //[TestCase(PokemonType.Bug, PokemonType.Grass, PokemonType.Electric, 2.0)]
        //[TestCase(PokemonType.Poison, PokemonType.Water, PokemonType.Poison, 0.5)]
        //public void CalcularVariosTipos(PokemonType attackType, PokemonType defType1, PokemonType defType2, double expectedMod)
        //{
        //    // Arrange
        //    List<PokemonType> defenderTypes = new List<PokemonType> { defType1, defType2 };

        //    // Act
        //    double actualMod = Dano.encontrar(new List<PokemonType> { attackType }, defenderTypes);

        //    // Assert
        //    Assert.That(actualMod, Is.EqualTo(expectedMod));
        //}

        //[Test]
        //public void Calcular()
        //{
            
        //    var weedle = new weedle();      
        //    var Chorrotuga = new Chorrotuga();    
        //    var charmander = new charmander();       
        //    var Jolteon = new jolteon();        
        //    var Nidoqueen = new Nidoqueen();      

            //double mod1 = Dano.encontrar(weedle.Types, Chorrotuga.Types);
            //Assert.That(mod1, Is.EqualTo(1.0));

            //double mod2 = Dano.encontrar(charmander.Types, Jolteon.Types);
            //Assert.That(mod2, Is.EqualTo(1.0));

            //double mod3 = Dano.encontrar(Jolteon.Types, Nidoqueen.Types);
            //Assert.That(mod3, Is.EqualTo(0.0));

            //double mod4 = Dano.encontrar(Nidoqueen.Types, weedle.Types);
            //Assert.That(mod4, Is.EqualTo(0.5));

            //double mod5 = Dano.encontrar(Nidoqueen.Types, charmander.Types);
            //Assert.That(mod5, Is.EqualTo(1.0));
        //}

        [TestCase(21,20,30,5,250,1, ExpectedResult = 1f)]
        [TestCase(22, 2, 10, 1, 255, 1, ExpectedResult = 1f)]
        [TestCase(23, 3, 5, 2, 3, 1, ExpectedResult = 1f)]
        [TestCase(24, 15, 200, 255, 255, 1, ExpectedResult = 33f)]
        [TestCase(25, 16, 200, 255, 254, 1, ExpectedResult = 34f)]
        [TestCase(26, 17, 200, 255, 128, 1, ExpectedResult = 36f)]
        [TestCase(27, 33, 77, 77, 77, 1, ExpectedResult = 25f)]
        [TestCase(28, 48, 33, 99, 11, 4, ExpectedResult = 508f)]
        [TestCase(29, 55, 44, 88, 22, 1, ExpectedResult = 44f)]
        [TestCase(30, 66, 11, 11, 11, 1, ExpectedResult = 8f)]
        [TestCase(31, 77, 123, 200, 100, 2, ExpectedResult = 326f)]
        [TestCase(32, 88, 200, 100, 50, 4, ExpectedResult = 1197f)]
        [TestCase(33, 10, 200, 200, 200, 0, ExpectedResult = 0f)]
        [TestCase(34, 50, 255, 100, 50, 0, ExpectedResult = 0f)]
        [TestCase(35, 75, 180, 255, 180, 0, ExpectedResult = 0f)]
        [TestCase(36, 99, 255, 255, 1, 0, ExpectedResult = 0f)]
        [TestCase(37, 25, 60, 40, 20, 0, ExpectedResult = 0f)]
        [TestCase(38, 60, 100, 255, 128, 1, ExpectedResult = 40f)]
        [TestCase(39, 80, 90, 45, 90, 1, ExpectedResult = 17f)]
        [TestCase(40, 99, 200, 150, 150, 1, ExpectedResult = 84f)]

        public float calculador(int Id,int AL,int MP,int AA,int DD,float MOD)
        {
            Move.MoveType AtaqueTipo;
            if (Id % 2 ==0)
            {
                AtaqueTipo = Move.MoveType.Special;
            }
            else
            {
                AtaqueTipo = Move.MoveType.Physical;
            }

            Pokemon Atacante = new Pokemon("Yeseba",AL,AA,DD,AA,DD);
            Pokemon Defensa = new Pokemon("Camila", AL, AA, DD, AA, DD);
            Move disparo = new Move("bala",PokemonType.Fire,AtaqueTipo,MP);                 //21-40
            float dano = CalculadorDeDano.CalculadorDeMod(disparo,Defensa,Atacante,MOD);
            return dano;

        }
        
    }
}