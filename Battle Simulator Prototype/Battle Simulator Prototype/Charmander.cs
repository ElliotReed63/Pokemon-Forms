using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Battle_Simulator_Prototype
{
    class Charmander : Pokemon
    {
        public Charmander(string Charmander) : base("Charmander", 100, "fire")
        {
        }
        public override void Attack(Pokemon Opponent)
        {
            Random random = new Random();
            double damage = 0;
            string attackMessage = "";
            Console.WriteLine("1) Ember 2)Fire Fang 3)Flamethrower 4)Fire Spin");
            int choice = Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {

                int Chance = random.Next(1, 100);
                if (Chance > 24)
                {
                    damage = 5;
                    attackMessage = "Charmander uses Ember!";
                }
                else
                {
                    damage = 0;
                    attackMessage = "Charmander Missed!";
                }
            }
            else if (choice == 2)
            {

                int Chance = random.Next(1, 100);
                if (Chance > 34)
                {
                    damage = 10;
                    attackMessage = "Charmander uses Fire Fang!";
                }
                else
                {
                    damage = 0;
                    attackMessage = "Charmander Missed!";
                }
            }
            else if (choice == 3)
            {

                int Chance = random.Next(1, 100);
                if (Chance > 44)
                {
                    damage = 20;
                    attackMessage = "Charmander uses Flamethrower";
                }
                else
                {
                    damage = 0;
                    attackMessage = "Charmander Missed!";
                }
            }
            else if (choice == 4)
            {

                int Chance = random.Next(1, 100);
                if (Chance > 54)
                {
                    damage = 25;
                    attackMessage = "Charmander uses Fire Spin!";
                }
                else
                {
                    damage = 0;
                    attackMessage = "Charmander Missed!";
                }
            }
            double effective = 1;
            Console.WriteLine($"{attackMessage}  {Opponent.getName()}");
            string type = Opponent.getType();
            if (type == "grass")
                effective = 2;
            else if (type == "water")
            {
                effective = 0.5;
            }
            double TotalDamage = damage * effective;
            Opponent.setHealth(Opponent.getHealth() - TotalDamage);
            Console.WriteLine($"{Opponent.getName()} now has {Opponent.getHealth()} health");

        }
    }

}
