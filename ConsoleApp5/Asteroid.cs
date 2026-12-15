using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raylib_cs;

namespace ConsoleApp5
{
    internal class Asteroid : SpaceObject
    {
        private int damage = 10; // Asteroid Schaden
        private int spawnFrames = 0; // Check Counter wie viele Frames der Asteroid bereits existiert
        private const int SPAWN_SCHUTZ_ZEIT = 10; // Asteroid "Spawn-Schutz" für n Frames (weil er am anfang außerhalb des screens ist und dann despawnen könnte)

        // Hier kannst du einstellen, wer Schaden nehmen soll:
        public bool DamageShips = true;      // Schaden bei Schiffen?
        public bool DamagePlanets = false;   // Schaden bei Planeten?
        public bool DamageStars = false;     // Schaden bei Sternen?

        public Asteroid(double x, double y, int size) : base(x, y, size)
        {
            Size = size;

            // Zufällige Ecke spawnen (oben/unten/links/rechts außerhalb des Spielfelds)
            Random rand = new Random();
            int edge = rand.Next(0, 4);

            switch (edge)
            {
                case 0: //oben
                    Y = -size;
                    X = rand.Next(0, 1000);
                    break;
                case 1: //unten
                    Y = 700 + size;
                    X = rand.Next(0, 1000);
                    break;
                case 2: //links
                    X = -size;
                    Y = rand.Next(0, 700);
                    break;
                case 3: //rechts
                    X = 1000 + size;
                    Y = rand.Next(0, 700);
                    break;
            }

            // Richtung zur Mitte berechnen (500, 350)
            double midX = 500;
            double midY = 350;
            double dx = midX - X;
            double dy = midY - Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            // Geschwindigkeit so normalisieren, dass der Asteroid immer gleich schnell fliegt
            double speed = 2.0;
            vX = (dx / distance) * speed;
            vY = (dy / distance) * speed;
        }

        // Prüft ob der Asteroid außerhalb des Spielbereichs ist (und nicht gerade spawnt)
        public bool IsOutOfBounds()
        {
            spawnFrames++;

            // Wenn der Asteroid noch spawn schutz haz,zählt er nicht als out of bounds
            if (spawnFrames < SPAWN_SCHUTZ_ZEIT)
                return false;

            // Checken ob Asteroid außerhalb des Spielfelds ist
            int padding = (int)Size;
            return X < -padding || X > 1000 + padding || Y < -padding || Y > 700 + padding; // Vielleicht einfacher lösbar mit case?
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

        public int GetDamage() => damage;

        // Schadne einstelleN wenn nötig
        public void SetDamage(int newDamage) => damage = newDamage;
    }
}
