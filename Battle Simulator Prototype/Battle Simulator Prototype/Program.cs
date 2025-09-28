using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle_Simulator_Prototype
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to my Battle Simulator Prototype!");

            Pokemon charmander = new Charmander("Charmander");
            Pokemon squirtle = new Squirtle("Squirtle");
            Pokemon bulbasaur = new Bulbasaur("Bulbasaur");
            Pokemon charmander1 = new Charmander("Charmander");
            Pokemon squirtle1 = new Squirtle("Squirtle");
            Pokemon bulbasaur1 = new Bulbasaur("Bulbasaur");
            Pokemon_Select select = new Pokemon_Select();
            Pokemon[] pokemons = { charmander , squirtle , bulbasaur };
            Pokemon[] pokemons1 = {charmander1 , squirtle1 , bulbasaur1 };
            // lets player 1 and 2 choose there Pokemon (only 1 per team currently)
            Pokemon player1 = select.SelectPokemon(pokemons, "Player 1");
            Pokemon player2 = select.SelectPokemon(pokemons1, "Player 2");

            Battle Battle1 = new Battle(player1, player2);
            Battle1.Start();
        }
    }
}
