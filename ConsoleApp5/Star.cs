using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Star : SpaceObject
    {

        private int starType; // 0 = Hellblau (Neutronenstern/starke Gravitation), 1 = Gelb (Unsere Sonne/normale Gravitation), 2 = Rot (Schwacher Stern/schwache Gravitation)

        public Star(double x, double y, int size, int stype) : base(1, 1, 1) // TODO: WERTE ERSETZEN
        {
            X = x;
            Y = y;
            starType = stype;
            Size = 60;
            vX = 0;
            vY = 0;
        }

        public int GetStarType() => starType;
    }
}
