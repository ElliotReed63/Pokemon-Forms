using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle_Simulator_Prototype
{
    internal class Pokemon_Select
    {
        public Pokemon SelectPokemon(Pokemon[] pokemons, string player)
        {
            while (true)
            {
                Console.WriteLine($"{player}, choose your character:");
                for (int i = 0; i < pokemons.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {pokemons[i].getName()}");
                }

                Console.Write("Enter the number of your choice: ");
                int choice = Convert.ToInt16(Console.ReadLine());
                if (choice > 0 && choice <= pokemons.Length)
                {
                    return pokemons[choice - 1];
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
        }
    }

}
