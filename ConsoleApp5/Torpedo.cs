using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Torpedo: Bullet
    {
        public void Hit()
        {
            int damage = Damage;
        }
    }
}
