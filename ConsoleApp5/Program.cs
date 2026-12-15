using ConsoleApp5;
using Raylib_cs;
using System.ComponentModel;

Raylib.InitWindow(1000, 700, "HIT - Space Shooter");
Raylib.SetTargetFPS(60);


// nur Beispiele, müssen immer wieder gespawnt/entfernt werden!

var playerShip = new Ship(500, 650, 10, true);
var enemyShip = new Ship(400, 100, 10, false);
var planet = new Planet(200, 200, 25, 0);
var star = new Star(300, 400, 40, 0);

double vX = 0, vY = 0;

bool isBraking = false;

List<Ship> ships = new List<Ship> { playerShip, enemyShip };
List<Planet> planets = new List<Planet> { planet };
List<Star> stars = new List<Star> { star };
List<Asteroid> asteroids = new List<Asteroid>();
List<Torpedo> torpedos = new List<Torpedo>();
List<Laser> lasers = new List<Laser>();

List<BackgroundStars> starsbg = new List<BackgroundStars>();

for (int i = 0; i < 50; i++)
{
    starsbg.Add(new BackgroundStars());
}

// Asteroid Spawn-System
int asteroidSpawnCounter = 0;
const int ASTEROID_SPAWN_INTERVAL = 60; // Alle 60 Frames (1 Sekunde bei 60 FPS) einen neuen Asteroid spawnen
const int MAX_ASTEROIDS = 20; // Max 20 Asteroiden auf einmal

// Schießsystem für Torpedos und Laser
int playerTorpedoSpawnCounter = 0;
int playerLaserSpawnCounter = 0;
const int TORPEDO_SPAWN_INTERVAL = 30; // Torpedo alle 30 Frames (0,5 Sekunden)
const int LASER_SPAWN_INTERVAL = 5;    // Laser alle 5 Frames (viel schneller)


while (!Raylib.WindowShouldClose())
{
    var playerHp = playerShip.GetHealth();

    Raylib.BeginDrawing();

    Raylib.ClearBackground(Color.Black);

    if (playerHp <= 0)
    {
        Raylib.ClearBackground(Color.Black);
        Raylib.DrawText(
            "Game Over",
            400,
            400,
            40,
            Color.Red
            );
    }
    else
    {
        Raylib.DrawText( // Displays your health
            $"Health: {playerHp}",
            10,
            10,
            20,
            Color.Red
            );

        foreach (var bgstar in starsbg)
        {
            bgstar.Draw();
        }

        if (!isBraking)
        {
            if (Raylib.IsKeyDown(KeyboardKey.W)) vY = -1.0;
            if (Raylib.IsKeyDown(KeyboardKey.S)) vY = 1.0;
            if (Raylib.IsKeyDown(KeyboardKey.A)) vX = -1.0;
            if (Raylib.IsKeyDown(KeyboardKey.D)) vX = 1.0;
        }

        // Schießen mit T (Torpedo) und L (Laser)
        playerTorpedoSpawnCounter++;
        playerLaserSpawnCounter++;

        if (Raylib.IsKeyDown(KeyboardKey.T) && playerTorpedoSpawnCounter >= TORPEDO_SPAWN_INTERVAL)
        {
            torpedos.Add(playerShip.ShootTorpedo());
            playerTorpedoSpawnCounter = 0;
        }

        if (Raylib.IsKeyDown(KeyboardKey.L) && playerLaserSpawnCounter >= LASER_SPAWN_INTERVAL)
        {
            lasers.Add(playerShip.ShootLaser());
            playerLaserSpawnCounter = 0;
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

        foreach (var s in stars)
        {
            s.Move();
            DrawStar(s);
        }

        // Asteroiden spawnen
        asteroidSpawnCounter++;
        if (asteroidSpawnCounter >= ASTEROID_SPAWN_INTERVAL && asteroids.Count < MAX_ASTEROIDS)
        {
            asteroids.Add(new Asteroid(0, 0, 10)); // Größe 10, Position wird im Konstruktor berechnet
            asteroidSpawnCounter = 0;
        }

        // Asteroiden bewegen und zeichnen
        for (int i = asteroids.Count - 1; i >= 0; i--)
        {
            asteroids[i].Move();
            DrawAsteroid(asteroids[i]);

            // Wenn der Asteroid außerhalb des Spielbereichs ist -> löschen
            if (asteroids[i].IsOutOfBounds())
            {
                asteroids.RemoveAt(i);
                continue;
            }

            // Kollisionserkennung mit Schiffen
            for (int s = ships.Count - 1; s >= 0; s--)
            {
                if (asteroids[i].CollidesWithShip(ships[s]))
                {
                    // Nur Schaden wenn die Einstellung aktiv ist
                    if (asteroids[i].DamageShips)
                    {
                        ships[s].TakeDamage(asteroids[i].GetDamage());
                    }
                    asteroids.RemoveAt(i);
                    break; // Asteroid wurde gelöscht, nächster Asteroid
                }
            }

            // Wenn Asteroid noch existiert (nicht gelöscht): Kollision mit Planeten checken
            if (i < asteroids.Count)
            {
                for (int p = 0; p < planets.Count; p++)
                {
                    if (asteroids[i].CollidesWithPlanet(planets[p]))
                    {
                        // Schaden nur wenn eingestellt
                        if (asteroids[i].DamagePlanets)
                        {
                            // Hier könnte man später Methode hinzufügen um Planeten Schaden zu geben
                        }
                        asteroids.RemoveAt(i);
                        break;
                    }
                }
            }

            // Wenn Asteroid noch existiert: Kollision mit Sternen checken
            if (i < asteroids.Count)
            {
                for (int st = 0; st < stars.Count; st++)
                {
                    if (asteroids[i].CollidesWithStar(stars[st]))
                    {
                        // Schaden nur wenn eingestellt
                        if (asteroids[i].DamageStars)
                        {
                            // Hier könnte man später Methode hinzufügen um Sternen Schaden zu geben
                        }
                        asteroids.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        // Torpedos bewegen, zeichnen und Kollisionen checken
        for (int i = torpedos.Count - 1; i >= 0; i--)
        {
            torpedos[i].Move();
            DrawTorpedo(torpedos[i]);

            // Wenn Torpedo außerhalb des Spielbereichs ist -> löschen
            if (torpedos[i].IsOutOfBounds())
            {
                torpedos.RemoveAt(i);
                continue;
            }

            // Kollisionen mit Schiffen checken (aber nicht mit dem Schiff das sie abgefeuert hat)
            for (int s = ships.Count - 1; s >= 0; s--)
            {
                if (torpedos[i].CollidesWithShip(ships[s]))
                {
                    // Freundliches Feuer checken: Spieler-Torpedo darf nicht Spieler treffen, Enemy-Torpedo darf nicht Enemy treffen
                    // IsPlayerBullet = true (Spieler) + IsAlly = true (Spieler/Ally) = Skip
                    // IsPlayerBullet = false (Enemy) + IsAlly = false (Enemy) = Skip
                    // IsPlayerBullet = true (Spieler) + IsAlly = false (Enemy) = Treffer!
                    // IsPlayerBullet = false (Enemy) + IsAlly = true (Spieler) = Treffer!
                    if (torpedos[i].IsPlayerBullet() != ships[s].IsAlly())
                    {
                        if (torpedos[i].DamageShips)
                        {
                            ships[s].TakeDamage(torpedos[i].GetDamage());
                        }
                        torpedos.RemoveAt(i);
                        break;
                    }
                }
            }

            // Wenn Torpedo noch existiert: Kollision mit Asteroiden checken
            if (i < torpedos.Count)
            {
                for (int a = asteroids.Count - 1; a >= 0; a--)
                {
                    double distance = Math.Sqrt(Math.Pow(torpedos[i].GetX() - asteroids[a].GetX(), 2) + 
                                                Math.Pow(torpedos[i].GetY() - asteroids[a].GetY(), 2));
                    if (distance < torpedos[i].GetSize() + asteroids[a].GetSize())
                    {
                        asteroids.RemoveAt(a);
                        torpedos.RemoveAt(i);
                        break;
                    }
                }
            }
        }

        // Laser bewegen, zeichnen und Kollisionen checken
        for (int i = lasers.Count - 1; i >= 0; i--)
        {
            lasers[i].Move();
            DrawLaser(lasers[i]);

            // Wenn Laser außerhalb des Spielbereichs ist -> löschen
            if (lasers[i].IsOutOfBounds())
            {
                lasers.RemoveAt(i);
                continue;
            }

            // Kollisionen mit Schiffen checken (aber nicht mit dem Schiff das sie abgefeuert hat)
            for (int s = ships.Count - 1; s >= 0; s--)
            {
                if (Math.Sqrt(Math.Pow(lasers[i].GetX() - ships[s].GetX(), 2) + 
                              Math.Pow(lasers[i].GetY() - ships[s].GetY(), 2)) < lasers[i].GetSize() + ships[s].GetSize())
                {
                    // Laser darf nur gegnerische Schiffe treffen (Spieler-Laser treffen Enemy, Enemy-Laser treffen Spieler)
                    if (lasers[i].IsPlayerBullet() != ships[s].IsAlly())
                    {
                        ships[s].TakeDamage(lasers[i].GetDamage());
                        lasers.RemoveAt(i);
                        break;
                    }
                }
            }
            
            // Wenn Laser noch existiert: Kollision mit Asteroiden checken
            if (i < lasers.Count)
            {
                for (int a = asteroids.Count - 1; a >= 0; a--)
                {
                    double distance = Math.Sqrt(Math.Pow(lasers[i].GetX() - asteroids[a].GetX(), 2) + 
                                                Math.Pow(lasers[i].GetY() - asteroids[a].GetY(), 2));
                    if (distance < lasers[i].GetSize() + asteroids[a].GetSize())
                    {
                        asteroids.RemoveAt(a);
                        lasers.RemoveAt(i);
                        break;
                    }
                }
            }
        }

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

static void DrawStar(Star star)
{
    float x = (float)star.GetX();
    float y = (float)star.GetY();
    float size = (float)star.GetSize();

    Color color = star.GetStarType() switch
    {
        0 => Color.SkyBlue,
        1 => Color.Yellow,
        2 => Color.Red,
        _ => Color.White
    };
    Raylib.DrawCircle((int)x, (int)y, size, color);
}

static void DrawAsteroid(Asteroid asteroid)
{
    float x = (float)asteroid.GetX();
    float y = (float)asteroid.GetY();
    float size = (float)asteroid.GetSize();

    // Asteroiden als graue Kreise zeichnen
    Raylib.DrawCircle((int)x, (int)y, size, Color.Gray);
}

static void DrawTorpedo(Torpedo torpedo)
{
    float x = (float)torpedo.GetX();
    float y = (float)torpedo.GetY();
    float size = (float)torpedo.GetSize();

    // Torpedos als grüne Kreise zeichnen
    Raylib.DrawCircle((int)x, (int)y, size, Color.Green);
}

static void DrawLaser(Laser laser)
{
    float x = (float)laser.GetX();
    float y = (float)laser.GetY();
    float size = (float)laser.GetSize();

    // Laser als rote Linien zeichnen
    Raylib.DrawLine((int)x, (int)y - 10, (int)x, (int)y + 10, Color.Yellow);
}