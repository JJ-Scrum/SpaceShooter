using ConsoleApp5;
using Raylib_cs;

using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;

namespace ConsoleApp5

{

    internal class BackgroundStars : SpaceObject
    {

        public BackgroundStars() : base(

            Raylib.GetRandomValue(0, 1000),
            Raylib.GetRandomValue(0, 700),
            Raylib.GetRandomValue(1, 3)
            )
        {
            
        }
        public override void Draw()
        {
            float StarBgSize = 1;

            Raylib.DrawCircle((int)X, (int)Y, StarBgSize, Color.White);

        }
    }
}

