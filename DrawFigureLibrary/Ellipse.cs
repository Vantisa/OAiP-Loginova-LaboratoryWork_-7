using System.Windows;
using System.Windows.Media;

namespace DrawFigureLibrary
{
    public class Ellipse : Figure
    {
        public Ellipse() { }

        public Ellipse(int x, int y, int width, int height, string name = "")
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Name = name;
        }

        public override void Draw(DrawingContext drawingContext)
        {
            Point center = new Point(X + Width / 2, Y + Height / 2);
            drawingContext.DrawEllipse(null, Init.Pen, center, Width / 2, Height / 2);
        }

        public override void MoveTo(int deltaX, int deltaY)
        {
            if (X + deltaX >= 0 &&
                Y + deltaY >= 0 &&
                X + deltaX + Width <= Init.DrawingImage.ActualWidth &&
                Y + deltaY + Height <= Init.DrawingImage.ActualHeight)
            {
                X += deltaX;
                Y += deltaY;
            }
        }
    }
}