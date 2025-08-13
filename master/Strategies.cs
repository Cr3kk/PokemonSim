namespace Pokemon_Game.master;
//TODO: rename (with pot) to (**amount of** potions)
public interface IStrategy
{
    string Name { get; }
    string OnAction(int turn, int currentHP, int maxHP, int potions);
}


public class AttackOnly_WithoutPotion : IStrategy
{
    public string Name => "atk only no pot";

    public string OnAction(int turn, int currentHP, int maxHP, int potions)
        => "attack";
}

public class AttackOnly_WithPotion : IStrategy
{
    public string Name => "atk only 1 pot";

    public string OnAction(int turn, int currentHP, int maxHP, int potions)
    {
        if (currentHP <= maxHP * 0.2 && potions > 0)
            return "potion";
        return "attack";
    }
}

public class _50_50_WithoutPotion : IStrategy
{
    public string Name => "50/50 no pot";

    public string OnAction(int turn, int currentHP, int maxHP, int potions)
    {
        return turn % 4 == 0 ? "defend" : "attack";
    }
}

public class _50_50_WithPotion : IStrategy
{
    public string Name => "50/50 1 pot";

    public string OnAction(int turn, int currentHP, int maxHP, int potions)
    {
        if (currentHP <= maxHP * 0.2 && potions > 0)
            return "potion";
        return turn % 4 == 0 ? "defend" : "attack";
    }
}
