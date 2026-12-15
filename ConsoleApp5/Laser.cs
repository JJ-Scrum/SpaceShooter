using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Laser : Bullet
    {
        public Laser(double x, double y, double velocityX, double velocityY, bool playerBullet) 
            : base(x, y, 2, velocityX, velocityY, playerBullet)
        {
            // Laser kleiner und schneller als Torpedo, aber mehr schaden
            damage = 5;
            Size = 2;
        }
    }
}
