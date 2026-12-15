using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Bullet : SpaceObject
    {
        // Basis-Klasse für Torpedo und Laser
        protected int damage = 5;
        protected bool isPlayerBullet; // vom Spieler=True, vom Enemy=False

        public Bullet(double x, double y, int size, double velocityX, double velocityY, bool playerBullet) : base(x, y, size)
        {
            X = x;
            Y = y;
            Size = size;
            vX = velocityX;
            vY = velocityY;
            isPlayerBullet = playerBullet;
        }

        public int GetDamage() => damage;
        public bool IsPlayerBullet() => isPlayerBullet;

        public bool IsOutOfBounds()
        {
            int padding = (int)Size;
            return X < -padding || X > 1000 + padding || Y < -padding || Y > 700 + padding; // Vielleicht einfacher lösbar mit zb case?
        }
    }
}
