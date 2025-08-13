namespace Pokemon_Game.pokemon;

public class ElectricType : Pokemon
{
    public ElectricType()
    {
        type = "electric";
        defense = 1;
    }
}

public class Pikachu : ElectricType
{
    public Pikachu()
    {
        name = "Pikachu";
        maxHP = 35;
        attack = [6, 8];
    }
}

public class Voltorb : ElectricType
{
    public Voltorb()
    {
        name = "voltorb";
        maxHP = 40;
        attack = [3, 5];
    }
}