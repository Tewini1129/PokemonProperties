using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonProperties
{
    public class FirePokemon : Pokemon
    {
        public FirePokemon(string name, int level, int hp) : base(name, level, hp)
        {
        }

        public override void Attack()
        {
            Console.WriteLine($"{Name} use Fireball");
        }

        //public override void Attack()
        //{
        //    Console.WriteLine("You attacked");
        //}

    }
}
