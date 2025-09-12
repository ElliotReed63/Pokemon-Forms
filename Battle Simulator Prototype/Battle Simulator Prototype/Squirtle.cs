using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle_Simulator_Prototype
{
    class Squirtle : Pokemon
    {
        public Squirtle(string squirtle) : base("Squirtle", 60, "water")
        {
        }
        public override void Attack(Pokemon Opponent)
        {
            double damage = 0;
            string attackMessage = "";
            Console.WriteLine("1) Ember 2)Fire Fang 3)Flamethrower 4)Fire Spin");
            int choice = Convert.ToInt32(Console.ReadLine());
            if (choice == 1)
            {
                damage = 30;
                attackMessage = "Squirtle uses Ember!";
            }
            else if (choice == 2)
            {
                damage = 40;
                attackMessage = "Squirtle uses Fire Fang!";
            }
            else if (choice == 3)
            {
                damage = 50;
                attackMessage = "Squirtle uses Flamethrower";
            }
            else if (choice == 4)
            {
                damage = 60;
                attackMessage = "Squirtle uses Fire Spin!";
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
