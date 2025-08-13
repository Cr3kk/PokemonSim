using Pokemon_Game.master;

namespace Pokemon_Game.pokemon;

/*
the constructor for the base stats of a pokemon
*/
public class Pokemon
{
    public string type = "";
    public string name = "";
    public int maxHP = 0;
    public int currentHP = 0;
    public int[] attack = [0, 0];
    public int defense = 0;
    public int potions = 1;

    public IStrategy CurrentStrategy { get; set; }


    //TODO: rename **Clone** to **Reset**
    public Pokemon Clone()
    {
        var copy = (Pokemon)this.MemberwiseClone();
        copy.attack = (int[])this.attack.Clone();
        return copy;
    }
}