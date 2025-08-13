namespace Pokemon_Game.pokemon;

public class WaterType : Pokemon
{
    public WaterType()
    {
        type = "water";
        defense = 1;
    }
}

public class Krabby : WaterType
{
    public Krabby()
    {
        name = "Krabby";
        maxHP = 30;
        attack = [10, 11];
    }
}

public class Squirtle : WaterType
{
    public Squirtle()
    {
        name = "Squirtle";
        maxHP = 44;
        attack = [4, 7];
    }
}