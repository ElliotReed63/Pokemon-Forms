using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle_Simulator_Prototype
{
    class Squirtle : Pokemon
    {
        public Squirtle(string squirtle) : base("Squirtle", 100, "water")
        {
        }
        public override void Attack(Pokemon Opponent)
        {
            Random random = new Random();
            double damage = 0;
            string attackMessage = "";
            Console.WriteLine("1) Water Gun 2)Water Pulse 3)Aqua Tail 4)Hydro Pump");
            int choice = Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {

                int Chance = random.Next(1, 100);
                if (Chance>24)
                {
                    damage = 5;
                    attackMessage = "Squirtle uses Water Gun!";
                }
                else
                {
                    damage = 0;
                    attackMessage = "Squirtle Missed!";
                }
            }
            else if (choice == 2)
            {

                int Chance = random.Next(1, 100);
                if (Chance > 34)
                {
                    damage = 10;
                    attackMessage = "Squirtle uses Water Pulse!";
                }
                else
                {
                    damage = 0;
                    attackMessage = "Squirtle Missed!";
                }
            }
            else if (choice == 3)
            {

                int Chance = random.Next(1, 100);
                if (Chance > 44)
                {
                    damage = 20;
                    attackMessage = "Squirtle uses Aqua Tail";
                }
                else
                {
                    damage = 0;
                    attackMessage = "Squirtle Missed!";
                }
            }
            else if (choice == 4)
            {

                int Chance = random.Next(1, 100);
                if (Chance > 54)
                {
                    damage = 25;
                    attackMessage = "Squirtle uses Hydro Pump!";
                }
                else
                {
                    damage = 0;
                    attackMessage = "Squirtle Missed!";
                }
            }
            double effective = 1;
            Console.WriteLine($"{attackMessage}  {Opponent.getName()}");
            string type = Opponent.getType();
            if (type == "fire")
                effective = 2;
            else if (type == "grass")
            {
                effective = 0.5;
            }
            double TotalDamage = damage * effective;
            Opponent.setHealth(Opponent.getHealth() - TotalDamage);
            Console.WriteLine($"{Opponent.getName()} now has {Opponent.getHealth()} health");

        }
    }
}
