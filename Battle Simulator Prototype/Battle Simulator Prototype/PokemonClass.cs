using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle_Simulator_Prototype
{

    class PokemonClass
    {


    }

    abstract class Pokemon
    {



        protected string Name;
        protected double Health;
        protected string Type;

        public Pokemon(string name, double health, string type)
        {
            Name = name;
            Health = health;
            Type = type;
        }

        // Player 1 attacks player 2 (Player1.Attack(Player2))
        public abstract void Attack(Pokemon Opponent);
        // 
        public bool IsAlive()
        {
            return Health > 0;
        }

        public void setName(string name)
        {
            Name = name;
        }
        public double getHealth()
        {
            return Health;
        }
        public void setHealth(double health)
        {
            Health = health;
        }
        public string getName()
        {
            return Name;
        }
        public string getType()
        {
            return Type;
        }

    }


}
