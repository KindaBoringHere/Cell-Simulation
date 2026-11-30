using Raylib_cs;



const int Width = 500;
const int Height = 500;

const string WindowTitle = "Cell Simulation";

int TargetFPS = 165;


Color BgColor = Color.RayWhite;

Raylib.InitWindow(Width,Height,WindowTitle);
Raylib.SetTargetFPS(TargetFPS);


while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(BgColor);

    

    Raylib.EndDrawing();


}