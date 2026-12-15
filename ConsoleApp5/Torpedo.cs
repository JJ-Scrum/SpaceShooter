using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Torpedo: Bullet
    {
        // einstellen, wer Schaden nehmen soll
        public bool DamageShips = true;      // Schaden bei Schiffen?
        public bool DamagePlanets = false;   // Schaden bei Planeten?
        public bool DamageStars = false;     // Schaden bei Sternen?

        public Torpedo(double x, double y, double velocityX, double velocityY, bool playerBullet) 
            : base(x, y, 5, velocityX, velocityY, playerBullet)
        {
            // Torpedos größer, stärker aber langsamer als Laser
            damage = 10;
            Size = 5;
        }

        public bool CollidesWithShip(Ship ship)
        {
            double distance = Math.Sqrt(Math.Pow(X - ship.GetX(), 2) + Math.Pow(Y - ship.GetY(), 2));
            return distance < Size + ship.GetSize();
        }

        public bool CollidesWithPlanet(Planet planet)
        {
            double distance = Math.Sqrt(Math.Pow(X - planet.GetX(), 2) + Math.Pow(Y - planet.GetY(), 2));
            return distance < Size + planet.GetSize();
        }

        public bool CollidesWithStar(Star star)
        {
            double distance = Math.Sqrt(Math.Pow(X - star.GetX(), 2) + Math.Pow(Y - star.GetY(), 2));
            return distance < Size + star.GetSize();
        }

        // Schaden anpassen wenn nötig
        public void SetDamage(int newDamage) => damage = newDamage;
    }
}
