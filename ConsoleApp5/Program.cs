using ConsoleApp5;
using Raylib_cs;
using System.ComponentModel;

Raylib.InitWindow(1000, 700, "HIT - Space Shooter");
Raylib.SetTargetFPS(60);


// nur Beispiele, müssen immer wieder gespawnt/entfernt werden!

var playerShip = new Ship(500, 650, true);
var enemyShip = new Ship(400, 100, false);
var planet = new Planet(200, 200, 0);


double vX = 0, vY = 0;

bool isBraking = false;

List<Ship> ships = new List<Ship> { playerShip, enemyShip };
List<Planet> planets = new List<Planet> { planet };

while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();

    Raylib.ClearBackground(Color.Black);

    if (!isBraking)
    {
        if (Raylib.IsKeyDown(KeyboardKey.W)) vY = -0.5;
        if (Raylib.IsKeyDown(KeyboardKey.S)) vY = 0.5;
        if (Raylib.IsKeyDown(KeyboardKey.A)) vX = -0.5;
        if (Raylib.IsKeyDown(KeyboardKey.D)) vX = 0.5;
    }
    

    if (Raylib.IsKeyDown(KeyboardKey.Space))
    {
        isBraking = true;
    }
    if (isBraking)
    {
        vX *= 0.97;  // 10% Geschwindigkeit abziehen pro Frame
        vY *= 0.97;

        if (Math.Abs(vX) < 0.01 && Math.Abs(vY) < 0.01)
        {
            vX = 0;
            vY = 0;
            isBraking = false;
        }
    }

    playerShip.SetVelocity(vX, vY);


    enemyShip.SetVelocity(-0.5, 0.5);    // Nach links unten
    planet.SetVelocity(0, 0);   // Nach rechts oben

    foreach (var ship in ships)
    {
        ship.Move();
        DrawShip(ship);
    }

    foreach (var p in planets)
    {
        p.Move();
        DrawPlanet(p);
    }

    Raylib.EndDrawing();
}

Raylib.CloseWindow();

static void DrawShip(Ship ship)
{
    float x = (float)ship.GetX();
    float y = (float)ship.GetY();
    float size = (float)ship.GetSize();
    Color color = ship.IsAlly() ? Color.Blue : Color.Red;

    Raylib.DrawTriangle(
        new System.Numerics.Vector2(x, y - size),
        new System.Numerics.Vector2(x - size, y + size),
        new System.Numerics.Vector2(x + size, y + size),
        color
    );
}

static void DrawPlanet(Planet planet)
{
    float x = (float)planet.GetX();
    float y = (float)planet.GetY();
    float size = (float)planet.GetSize();

    Color color = planet.GetPlanetType() switch
    {
        0 => Color.Blue,
        1 => Color.Orange,
        2 => Color.Red,
        _ => Color.White
    };
    Raylib.DrawCircle((int)x, (int)y, size, color);
}