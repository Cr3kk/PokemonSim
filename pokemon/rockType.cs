namespace Pokemon_Game.pokemon;

public class RockType : Pokemon
{
    public RockType()
    {
        type = "rock";
    }
}

public class Geodude : RockType
{
    public Geodude()
    {
        name = "Geodude";
        maxHP = 40;
        defense = 2;
        attack = [8, 9];
    }
}

public class Onix : RockType
{
    public Onix()
    {
        name = "Onix";
        maxHP = 35;
        defense = 3;
        attack = [4, 7];
    }
}