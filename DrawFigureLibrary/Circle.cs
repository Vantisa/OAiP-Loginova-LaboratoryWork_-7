namespace DrawFigureLibrary
{
    public class Circle : Ellipse
    {
        public Circle(int x, int y, int diameter, string name = "")
            : base(x, y, diameter, diameter, name)
        { }

        public void SetRadius(int newRadius)
        {
            if (newRadius > 0)
            {
                Width = newRadius * 2;
                Height = newRadius * 2;
            }
        }
    }
}