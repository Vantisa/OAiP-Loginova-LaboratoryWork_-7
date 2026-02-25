using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using DrawFigureLibrary;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private RenderTargetBitmap? _renderTarget;
        private Figure? _selectedFigure;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Init.DrawingImage = DrawingImage;

                int width = (int)DrawingImage.ActualWidth;
                int height = (int)DrawingImage.ActualHeight;

                if (width <= 0) width = 600;
                if (height <= 0) height = 400;

                _renderTarget = new RenderTargetBitmap(
                    width, height,
                    96, 96,
                    PixelFormats.Pbgra32);

                DrawingImage.Source = _renderTarget;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Redraw()
        {
            try
            {
                if (_renderTarget == null) return;

                DrawingVisual drawingVisual = new DrawingVisual();
                using (var dc = drawingVisual.RenderOpen())
                {
                    foreach (var figure in ShapeContainer.FigureList)
                    {
                        figure.Draw(dc);
                    }
                }

                _renderTarget.Clear();
                _renderTarget.Render(drawingVisual);
                DrawingImage.Source = _renderTarget;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при перерисовке: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateFigureList()
        {
            try
            {
                FigureListCombo.ItemsSource = null;
                FigureListCombo.ItemsSource = ShapeContainer.GetFigureNames();

                if (FigureListCombo.Items.Count > 0)
                    FigureListCombo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления списка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int ParseInt(TextBox textBox)
        {
            try
            {
                return int.Parse(textBox.Text);
            }
            catch (FormatException)
            {
                throw new FormatException($"Некорректный формат числа в поле '{textBox.Name}'");
            }
        }

        private bool IsNameUnique(string name)
        {
            return ShapeContainer.FindFigureByName(name) == null;
        }

        private void DrawRect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int x = ParseInt(RectX);
                int y = ParseInt(RectY);
                int w = ParseInt(RectWidth);
                int h = ParseInt(RectHeight);
                string name = RectName.Text;

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Введите имя фигуры.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    RectName.Focus();
                    return;
                }

                if (!IsNameUnique(name))
                {
                    MessageBox.Show($"Фигура с именем '{name}' уже существует. Используйте другое имя.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    RectName.Clear();
                    RectName.Focus();
                    return;
                }

                var rect = new Rectangle(x, y, w, h, name);
                ShapeContainer.AddFigure(rect);

                Redraw();
                UpdateFigureList();

                MessageBox.Show($"Прямоугольник '{name}' добавлен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                RectName.Clear();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DrawSquare_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int x = ParseInt(SquareX);
                int y = ParseInt(SquareY);
                int side = ParseInt(SquareSide);
                string name = SquareName.Text;

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Введите имя фигуры.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    SquareName.Focus();
                    return;
                }

                if (!IsNameUnique(name))
                {
                    MessageBox.Show($"Фигура с именем '{name}' уже существует. Используйте другое имя.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    SquareName.Clear();
                    SquareName.Focus();
                    return;
                }

                var square = new Square(x, y, side, name);
                ShapeContainer.AddFigure(square);

                Redraw();
                UpdateFigureList();

                MessageBox.Show($"Квадрат '{name}' добавлен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                SquareName.Clear();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DrawEllipse_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int x = ParseInt(EllipseX);
                int y = ParseInt(EllipseY);
                int w = ParseInt(EllipseWidth);
                int h = ParseInt(EllipseHeight);
                string name = EllipseName.Text;

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Введите имя фигуры.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    EllipseName.Focus();
                    return;
                }

                if (!IsNameUnique(name))
                {
                    MessageBox.Show($"Фигура с именем '{name}' уже существует. Используйте другое имя.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    EllipseName.Clear();
                    EllipseName.Focus();
                    return;
                }

                var ellipse = new Ellipse(x, y, w, h, name);
                ShapeContainer.AddFigure(ellipse);

                Redraw();
                UpdateFigureList();

                MessageBox.Show($"Овал '{name}' добавлен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                EllipseName.Clear();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DrawCircle_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int x = ParseInt(CircleX);
                int y = ParseInt(CircleY);
                int d = ParseInt(CircleDiameter);
                string name = CircleName.Text;

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Введите имя фигуры.", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    CircleName.Focus();
                    return;
                }

                if (!IsNameUnique(name))
                {
                    MessageBox.Show($"Фигура с именем '{name}' уже существует. Используйте другое имя.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    CircleName.Clear();
                    CircleName.Focus();
                    return;
                }

                var circle = new Circle(x, y, d, name);
                ShapeContainer.AddFigure(circle);

                Redraw();
                UpdateFigureList();

                MessageBox.Show($"Круг '{name}' добавлен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                CircleName.Clear();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FigureListCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                string? selectedName = FigureListCombo.SelectedItem as string;
                if (!string.IsNullOrEmpty(selectedName))
                {
                    _selectedFigure = ShapeContainer.FindFigureByName(selectedName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выбора фигуры: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MoveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedFigure == null)
                {
                    MessageBox.Show("Фигура не выбрана", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int deltaX = ParseInt(MoveX);
                int deltaY = ParseInt(MoveY);

                _selectedFigure.MoveTo(deltaX, deltaY);
                Redraw();

                MessageBox.Show($"Фигура перемещена на ({deltaX}, {deltaY})", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка перемещения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResizeButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedFigure == null)
                {
                    MessageBox.Show("Фигура не выбрана", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int newWidth = ParseInt(ResizeWidth);
                int newHeight = ParseInt(ResizeHeight);

                if (_selectedFigure is Rectangle rect)
                {
                    rect.Resize(newWidth, newHeight);
                }
                else if (_selectedFigure is Circle circle)
                {
                    circle.SetRadius(newWidth / 2);
                }
                else if (_selectedFigure is Ellipse ellipse)
                {
                    ellipse.Width = newWidth;
                    ellipse.Height = newHeight;
                }
                else
                {
                    MessageBox.Show("Изменение размера недоступно для данной фигуры",
                        "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                Redraw();

                MessageBox.Show("Размер фигуры изменен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения размера: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedFigure == null)
                {
                    MessageBox.Show("Фигура не выбрана", "Предупреждение",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                ShapeContainer.RemoveFigure(_selectedFigure);
                _selectedFigure = null;
                Redraw();
                UpdateFigureList();

                MessageBox.Show("Фигура удалена", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshList_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdateFigureList();
                MessageBox.Show("Список фигур обновлен", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}