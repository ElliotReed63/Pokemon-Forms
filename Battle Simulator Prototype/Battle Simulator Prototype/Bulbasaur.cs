using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle_Simulator_Prototype
{
    class Bulbasaur : Pokemon
    {
        public Bulbasaur(string bulbasaur) : base("Bulbasaur", 100, "water")
        {
        }
        public override void Attack(Pokemon Opponent)
        {
            Random random = new Random();
            double damage = 0;
            string attackMessage = "";
            Console.WriteLine("1) Vine Whip 2)Razor Leef 3)Seed Bomb 4)Solar Beam");
            int choice = Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {

                int Chance = random.Next(1, 100);
                if (Chance > 24)
                {
                    damage = 5;
                    attackMessage = "Bulbasaur uses Vine Whip!";
                }
                else
                {
                    damage = 0;
                    attackMessage = "Bulbasaur Missed!";
                }
            }
            else if (choice == 2)
            {

                int Chance = random.Next(1, 100);
                if (Chance > 34)
                {
                    damage = 10;
                    attackMessage = "Bulbasaur uses Razor Leef!";
                }
                else
                {
                    damage = 0;
                    attackMessage = "Bulbasaur Missed!";
                }
            }
            else if (choice == 3)
            {

                int Chance = random.Next(1, 100);
                if (Chance > 44)
                {
                    damage = 20;
                    attackMessage = "Bulbasaur uses Seed Bomb";
                }
                else
                {
                    damage = 0;
                    attackMessage = "Bulbasaur Missed!";
                }
            }
            else if (choice == 4)
            {

                int Chance = random.Next(1, 100);
                if (Chance > 54)
                {
                    damage = 25;
                    attackMessage = "Bulbasaur uses Solar Beam!";
                }
                else
                {
                    damage = 0;
                    attackMessage = "Bulbasaur Missed!";
                }
                double effective = 1;
                Console.WriteLine($"{attackMessage}  {Opponent.getName()}");
                string type = Opponent.getType();
                if (type == "water")
                    effective = 2;
                else if (type == "fire")
                {
                    effective = 0.5;
                }
                double TotalDamage = damage * effective;
                Opponent.setHealth(Opponent.getHealth() - TotalDamage);
                Console.WriteLine($"{Opponent.getName()} now has {Opponent.getHealth()} health");

            }
        }
    }
}
