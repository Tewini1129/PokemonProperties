using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonProperties
{
    public class Trainer
    {
        //Auto Property
        public string Name { get; private set; }


        //field
        private List<Pokemon> Team = new List<Pokemon>();

        



        public Trainer(string name)
        {
            Name = name;

        }


        public void AddPokemon(Pokemon p)
        {
            Team.Add(p);
        }


        public void ShowTeam()
        {
            Console.WriteLine($"{Name}'s Pokemon Team:");

            foreach(Pokemon p in Team)
            {
                Console.WriteLine(p.GetInfo());
            }
        }

    }
}
