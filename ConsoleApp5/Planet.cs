
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Planet : SpaceObject
    {
        private int planetType; // 0 = Blau (Erdähnlich), 1 = Orange (Venusähnlich), 2 = Rot (Marsähnlich)

        public Planet(double x, double y, int type)
        {
            X = x;
            Y = y;
            planetType = type;
            size = 40;
            vX = 0;
            vY = 0;
        }

        public int GetPlanetType() => planetType;
    }
}
