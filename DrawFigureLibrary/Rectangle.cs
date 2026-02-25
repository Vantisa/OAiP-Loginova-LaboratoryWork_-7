using System.Windows;
using System.Windows.Media;

namespace DrawFigureLibrary
{
    public class Rectangle : Figure
    {
        public Rectangle() { }

        public Rectangle(int x, int y, int width, int height, string name = "")
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Name = name;
        }

        public override void Draw(DrawingContext drawingContext)
        {
            var rect = new Rect(X, Y, Width, Height);
            drawingContext.DrawRectangle(null, Init.Pen, rect);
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

        public void Resize(int newWidth, int newHeight)
        {
            if (newWidth > 0 && newHeight > 0)
            {
                Width = newWidth;
                Height = newHeight;
            }
        }
    }
}