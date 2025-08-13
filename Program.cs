using System;
using System.IO;
using Pokemon_Game.pokemon;
using Pokemon_Game.master;

namespace Pokemon_Game;

public class Program
{
    /*
        ? the method for running a single game with 2 pokemon and 2 strategies. I hate this method with a passion, it is poorly written and i should fix it, but i refuse to make a TODO.
        ? at the end, it increases the score of the winner by 1, or does nothing if it is a tie.
    */
    public static int[] ExecuteRound(int[] currentScore, Pokemon p1pokemon, Pokemon p2pokemon, IStrategy p1strategy, IStrategy p2strategy)
    {
        /*
            ? creates an instance of the PokemonMaster, the class that contains every move that can be used besides potion (has defend for no reason at all).
            ? then the playing pokemons are copied from the method inputs because i was too lazy to **replace all** with the placeholder name i used when originally making the method.
        */
        PokemonMaster masterController = new PokemonMaster();
        Pokemon player1Pokemon = p1pokemon;
        Pokemon player2Pokemon = p2pokemon;

        /*
            TODO replace the playerNOPokemon.CurrentStrategy with the method input (and then do the same for the playing pokemon you lazy ass).
            ?initializes the pokemons hp, and then copies the strategy from the method input... again.
        */
        player1Pokemon.currentHP = player1Pokemon.maxHP;
        player2Pokemon.currentHP = player2Pokemon.maxHP;
        player1Pokemon.CurrentStrategy = p1strategy;
        player2Pokemon.CurrentStrategy = p2strategy;

        /*
            ? the loop that handles every round in a game, running until either one pokemon is dead or the game has gone on for 40 rounds.
            ? at the start the loop finds whose turn it currently is, and then gets the relevant stats for potion use.
            ? it also gets the current action by calling upon the OnAction method in the corresponding strategy.
        */
        int currentRound = 1;

        while (true)
        {
            int actorCurrentHP = currentRound % 2 != 0 ? player1Pokemon.currentHP : player2Pokemon.currentHP;
            int actorMaxHP = currentRound % 2 != 0 ? player1Pokemon.maxHP : player2Pokemon.maxHP;
            int actorCurrentPotions = currentRound % 2 != 0 ? player1Pokemon.potions : player2Pokemon.potions;
            string currentAction = currentRound % 2 != 0 ? player1Pokemon.CurrentStrategy.OnAction(currentRound, actorCurrentHP, actorMaxHP, actorCurrentPotions) : player2Pokemon.CurrentStrategy.OnAction(currentRound, actorCurrentHP, actorMaxHP, actorCurrentPotions);

            /*
                ? this switch/case defines what should happen based on current action being taken by the pokemon whose turn it is.
                ? in case of "attack" it will call on the Attack method in the controller, and input the required variables (see also: PokemonMaster.cs)
                ? in case of "defend" it will increase the defense of the current actor by 1.
                TODO just remove the Defend method from the controller and add 1, wouter. 
                ? in case of "potion" it will reset the hp of the current actor to the max hp the pokemon can have.
            */
            switch (currentAction)
            {
                case ("attack"):
                    int damage = masterController.Attack(
                        currentRound % 2 != 0 ? player1Pokemon.type : player2Pokemon.type,
                        currentRound % 2 == 0 ? player1Pokemon.type : player2Pokemon.type,
                        currentRound % 2 == 0 ? player1Pokemon.defense : player2Pokemon.defense,
                        currentRound % 2 != 0 ? player1Pokemon.attack : player2Pokemon.attack
                    );
                    if (currentRound % 2 == 0)
                        player1Pokemon.currentHP -= damage;
                    else
                        player2Pokemon.currentHP -= damage;
                    break;
                case ("defend"):
                    int defenseToAdd = masterController.Defend();
                    if (currentRound % 2 != 0)
                        player1Pokemon.defense += defenseToAdd;
                    else
                        player2Pokemon.defense += defenseToAdd;
                    break;
                case ("potion"):
                    if (currentRound % 2 != 0)
                    {
                        player1Pokemon.currentHP = actorMaxHP;
                        player1Pokemon.potions -= 1;
                    }
                    else
                    {
                        player2Pokemon.currentHP = actorMaxHP;
                        player2Pokemon.potions -= 1;
                    }
                    break;
            }
            if (player1Pokemon.currentHP <= 0 | player2Pokemon.currentHP <= 0 | currentRound >= 40)
                break;
            currentRound++;
        }
        /*
            ? the old debugging print statements to check the stats of each pokemon, that im scared to remove in case i will need them again, because this project might be fucked, and everything might be wrong.
            TODO learn how to use a fucking debugger
        */
        /*
        Console.WriteLine("Final Stats:");
        Console.WriteLine("Strategy: " + player1Pokemon.CurrentStrategy + "      Strategy: " + player2Pokemon.CurrentStrategy);
        Console.WriteLine("HP: " + player1Pokemon.currentHP + "                     HP: " + player2Pokemon.currentHP);
        Console.WriteLine("DEF: " + player1Pokemon.defense + "                     DEF: " + player2Pokemon.defense);
        Console.WriteLine("ATK: {0}" + "                   " + "ATK: {1}", string.Join("-", player1Pokemon.attack), string.Join("-", player2Pokemon.attack));
        Console.WriteLine("Potions: " + player1Pokemon.potions + "                 Potions: " + player2Pokemon.potions);
        */

        if (player1Pokemon.currentHP <= 0) { currentScore[1] += 1; }
        else if (player2Pokemon.currentHP <= 0) { currentScore[0] += 1; }
        return currentScore;
    }

    /*
        ? runs 200 games of each strategy for each pokemon, and logs their scores to an external output.txt file with the corresponding pokemon names and strategies with it
        ? the Clone/Reset method is used here to create a new instance of the pokemon for each battle (poor bugfix by me, but it works)
    */

    public static void RunSequenceForStrats(Pokemon poke1, Pokemon poke2)
    {
        IStrategy strat1 = new AttackOnly_WithoutPotion();
        IStrategy strat2 = new _50_50_WithPotion();
        Pokemon p1pokemon = poke1.Clone();
        Pokemon p2pokemon = poke2.Clone();

        int[] currentScore = [0, 0];

        for (int i = 0; i < 200; i++)
        {
            p1pokemon = poke1.Clone();
            p2pokemon = poke2.Clone();

            currentScore = ExecuteRound(currentScore, p1pokemon, p2pokemon, strat1, strat2);
        }
        File.AppendAllText("output.txt", $"{p1pokemon.name} vs {p2pokemon.name}\n");
        File.AppendAllText("output.txt", $"({p1pokemon.CurrentStrategy.Name}) vs ({p2pokemon.CurrentStrategy.Name}): [{currentScore[0]}, {currentScore[1]}]\n");


        currentScore = [0, 0];

        for (int i = 0; i < 200; i++)
        {
            p1pokemon = poke1.Clone();
            p2pokemon = poke2.Clone();

            currentScore = ExecuteRound(currentScore, p1pokemon, p2pokemon, strat2, strat1);
        }
        File.AppendAllText("output.txt", $"({p1pokemon.CurrentStrategy.Name}) vs ({p2pokemon.CurrentStrategy.Name}): [{currentScore[0]}, {currentScore[1]}]\n\n");
    }

    /*
        ? improperly runs through every pokemon combination and runs the battles for them
        TODO make sure that both in this method and the RunSequence that there are no double matches, for non existant optimization
    */
    public static void Main()
    {
        File.WriteAllText("output.txt", "");

        Pokemon[] pokemons = new Pokemon[10];
        pokemons[0] = new Pikachu();
        pokemons[1] = new Voltorb();
        pokemons[2] = new Charmander();
        pokemons[3] = new Magmar();
        pokemons[4] = new Bulbasaur();
        pokemons[5] = new Oddish();
        pokemons[6] = new Geodude();
        pokemons[7] = new Onix();
        pokemons[8] = new Krabby();
        pokemons[9] = new Squirtle();

        foreach (Pokemon p1pokemon in pokemons)
        {
            foreach (Pokemon p2pokemon in pokemons)
            {
                RunSequenceForStrats(p1pokemon, p2pokemon);
            }
        }
    }
}