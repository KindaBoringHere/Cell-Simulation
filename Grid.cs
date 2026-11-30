using Raylib_cs;



public class Grid
{
    private int Size;
    private int Width;
    private int Height;
    private Cell[] pixelBuffer;

    public Grid(int width, int height)
    {
        Size = width * height;
        Width = width;
        Height = height;
        pixelBuffer = new Cell[Size];
    }

    public int To1D(int x, int y)
    {
        return (y * this.Width) + x;
    }
    public int To2DX(int index)
    {
        return index % Width;
    }
    public int To2DY(int index)
    {
        return index / Width;
    }


}