namespace Pokemon_Game.pokemon;

public class FireType : Pokemon
{
    public FireType()
    {
        type = "fire";
        defense = 1;
    }
}

public class Charmander : FireType
{
    public Charmander()
    {
        name = "Charmander";
        maxHP = 39;
        attack = [5, 8];
    }
}

public class Magmar : FireType
{
    public Magmar()
    {
        name = "Magmar";
        maxHP = 65;
        attack = [9, 10];
    }
}