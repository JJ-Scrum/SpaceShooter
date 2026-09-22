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

        public Ship(double x, double y, bool Ally)
        {
            X = x;
            Y = y;
            isAlly = Ally;
            size = 20;
            vX = 0;
            vY = 0;
        }

        public int GetHealth() => health;
        public bool IsAlly() => isAlly;

        public void TakeDamage(int damage)
        {
            health -= damage;
        }

        public bool IsAlive() => health > 0;
    }
}
