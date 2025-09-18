using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonProperties
{
    public abstract class Pokemon
    {
        public string Name { get; private set; }
        public int Level { get; private set; }

        public int Hp { get; private set; }



        protected Pokemon(string name, int level, int hp)
        {
            Name = name;
            Level = level;
            Hp = hp;

        }

        public abstract void Attack();

        public void Info()
        {
            Console.WriteLine($"{Name} is level {Level}, and has {Hp}Hp");
        }
        

    }
}
