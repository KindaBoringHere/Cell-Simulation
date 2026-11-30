using Raylib_cs;



const int Width = 1000;
const int Height = 1000;

const string WindowTitle = "Cell Simulation";

const int TargetFPS = 165;

Color BgColor = Color.RayWhite;

Raylib.InitWindow(Width,Height,WindowTitle);
Raylib.SetTargetFPS(TargetFPS);

while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(BgColor);

    Raylib.DrawText("YAY RAYLIB TEXT SO COOL!!",500,500,24,Color.Black);

    Raylib.EndDrawing();


}