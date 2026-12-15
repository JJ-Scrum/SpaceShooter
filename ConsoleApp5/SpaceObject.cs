using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class SpaceObject
    {
        // Vererbung: Alien, Asteroid, Planet, PowerUp, Ship, Star, (Bullet)
        protected double X, Y, vX, vY, Size;
        protected int Damage;

        protected SpaceObject(double x, double y, int size)
        {
            X = x;
            Y = y;
            Size = size;
        }

        public double GetX() => X;
        public double GetY() => Y;
        public double GetSize() => Size;
        public double GetVelocityX() => vX;
        public double GetVelocityY() => vY;

        public void SetVelocity(double velocityX, double velocityY)
        {
            vX = velocityX;
            vY = velocityY;
        }


        public void Move()
        {
            X += vX;
            Y += vY;
        }
        public bool CollisionWith()
        {
            return false; // Platzhalter
        }
        
        public virtual void Draw()
        {
        
        }
    }
}
