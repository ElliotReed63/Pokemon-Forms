using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Battle_Simulator_Prototype
{
    class Battle
    {

        private Pokemon player1;
        private Pokemon player2;

        //Setup the battle
        public Battle(Pokemon p1, Pokemon p2)
        {
            player1 = p1;
            player2 = p2;
        }
        //start the battle
        public void Start()
        {
            String winner;

            Console.WriteLine($"{player1.getName()} and {player2.getName()} are ready for battle!");

            while (player1.IsAlive() && player2.IsAlive())
            {
                    player1.Attack(player2);
                    if (player2.IsAlive())
                    {
                        player2.Attack(player1);
                    }

            }
        }


        
    }
}
