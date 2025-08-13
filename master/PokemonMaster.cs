namespace Pokemon_Game.master;

public class PokemonMaster
{
    public int Attack(string AttackingType, string DefendingType, int defense, int[] attack)
    {
        Random rng = new Random();

        bool hasAdvantage = false;
        bool hasDisadvantage = true;

        switch ((AttackingType, DefendingType))
        {
            case ("electric", "water"):
            case ("fire", "grass"):
            case ("grass", "water"):
            case ("rock", "electric"):
            case ("water", "rock"):
            case ("water", "fire"):
                hasAdvantage = true;
                break;

            case ("water", "electric"):
            case ("grass", "fire"):
            case ("water", "grass"):
            case ("electric", "rock"):
            case ("rock", "water"):
            case ("fire", "water"):
                hasDisadvantage = true;
                break;
        }

        int trueDamage = rng.Next(attack[0], attack[1] + 1);

        if (hasAdvantage)
        {
            return (int)Math.Round((double)trueDamage * 2) - defense > 0 ? (int)Math.Round((double)trueDamage * 2) - defense : 1;
        }
        else if (hasDisadvantage)
        {
            return (int)Math.Round((double)trueDamage * 0.8) - defense > 0 ? (int)Math.Round((double)trueDamage * 0.8) - defense : 1;
        }
        else
        {
            return trueDamage - defense > 0 ? trueDamage - defense : 1;
        }
    }

    public int Defend() => 1;
}