namespace Pokemon_Game.pokemon;

public class GrassType : Pokemon
{
    public GrassType()
    {
        type = "grass";
        defense = 1;
        maxHP = 45;
    }
}
public class Oddish : GrassType
{
    public Oddish()
    {
        name = "Oddish";
        attack = [5, 6];
    }
}

public class Bulbasaur : GrassType
{
    public Bulbasaur()
    {
        name = "Bulbasaur";
        attack = [4, 6];
    }
}