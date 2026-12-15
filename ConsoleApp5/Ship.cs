using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Ship : SpaceObject
    {
        private int health = 100;
        private bool isAlly; // wenn true, dann ist der andere ein verbündeter, sonst ein gegner.
        
        public Ship(double x, double y, int size, bool Ally) : base(x, y, size)
        {
            X = x;
            Y = y;
            isAlly = Ally;
            Size = 20;
            vX = 0;
            vY = 0;
        }

        public int GetHealth() => health;
        public bool IsAlly() => isAlly;

        // Schießt einen Torpedo geradeaus von der Spitze des Schiffs
        public Torpedo ShootTorpedo()
        {
            // Torpedo wird von der Spitze des Dreiecks abgefeuert
            // Die Spitze ist bei (X, Y - Size)
            double torpedoX = X;
            double torpedoY = Y - Size;

            // Torpedo fliegt in Richtung oben (Spieler) oder unten (Enemy)
            double torpedoVelocity = isAlly ? -6.0 : 6.0; // Spieler schießt nach oben (negativ), Enemy nach unten (positiv)

            return new Torpedo(torpedoX, torpedoY, 0, torpedoVelocity, isAlly);
        }

        // Schießt einen Laser geradeaus von der Spitze des Schiffs
        public Laser ShootLaser()
        {
            // Laser wird von der Spitze des Dreiecks abgefeuert
            double laserX = X;
            double laserY = Y - Size;

            // Laser fliegt schneller als Torpedos
            double laserVelocity = isAlly ? -10.0 : 10.0; // Spieler nach oben, Enemy nach unten

            return new Laser(laserX, laserY, 0, laserVelocity, isAlly);
        }

        public void TakeDamage(int damage)
        {
            health -= damage;
        }

        public bool IsAlive() => health > 0;
    }
}
