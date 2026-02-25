namespace DrawFigureLibrary
{
    public class Square : Rectangle
    {
        public Square(int x, int y, int side, string name = "")
            : base(x, y, side, side, name)
        { }
    }
}