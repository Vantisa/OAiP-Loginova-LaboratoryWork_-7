using System.Collections.Generic;
using System.Linq;

namespace DrawFigureLibrary
{
    public static class ShapeContainer
    {
        public static List<Figure> FigureList { get; set; } = new List<Figure>();

        public static void AddFigure(Figure figure)
        {
            FigureList.Add(figure);
        }

        public static void RemoveFigure(Figure figure)
        {
            if (figure != null)
                FigureList.Remove(figure);
        }

        public static Figure FindFigureByName(string name)
        {
            return FigureList.FirstOrDefault(f => f.Name == name);
        }

        public static List<string> GetFigureNames()
        {
            return FigureList.Where(f => !string.IsNullOrEmpty(f.Name))
                            .Select(f => f.Name)
                            .ToList();
        }
    }
}