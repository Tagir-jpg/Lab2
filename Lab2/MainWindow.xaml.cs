using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Lab2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /// валидация ввода, разрешены только цифры, запятая и точка
        private void Number_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            char c = e.Text[0];
            if (!char.IsDigit(c) && c != ',' && c != '.')
                e.Handled = true;
        }

        /// обработчик переключения радиобаттонов — меняет подсказку и поля
        private void Figure_Checked(object sender, RoutedEventArgs e)
        {
            

            if (RbCube.IsChecked == true)
            {
                HintText.Text = "Куб: введите длину ребра";
                Param1Label.Text = "Ребро:";
                Param2Label.Visibility = Param2Box.Visibility = Visibility.Collapsed;
            }
            else if (RbCylinder.IsChecked == true)
            {
                HintText.Text = "Цилиндр: введите радиус и высоту";
                Param1Label.Text = "Радиус:";
                Param2Label.Text = "Высота:";
                Param2Label.Visibility = Param2Box.Visibility = Visibility.Visible;
            }
            else if (RbTetra.IsChecked == true)
            {
                HintText.Text = "Тетраэдр: введите длину ребра";
                Param1Label.Text = "Ребро:";
                Param2Label.Visibility = Param2Box.Visibility = Visibility.Collapsed;
            }
            else
            {
                return;
            }
        }

        /// Парсинг числа с валидацией (запятая и точка — как разделитель)
        private double ParsePositive(string text, string what)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException($"Поле «{what}» не заполнено!");
            if (!double.TryParse(text.Replace('.', ','), out double value) || value <= 0)
                throw new ArgumentException($"«{what}» должно быть положительным числом!");
            return value;
        }

        /// главный обработчик: создаёт выбранную фигуру и демонстрирует все методы
        private void Compute_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Полиморфизм: ссылка на базовый класс хранит объект наследника
                Solid figure;

                if (RbCube.IsChecked == true)
                    figure = new Cube(ParsePositive(Param1Box.Text, "ребро"));
                else if (RbCylinder.IsChecked == true)
                    figure = new Cylinder(ParsePositive(Param1Box.Text, "радиус"),
                                          ParsePositive(Param2Box.Text, "высота"));
                else
                    figure = new Tetrahedron(ParsePositive(Param1Box.Text, "ребро"));

                var sb = new StringBuilder();
                sb.AppendLine("=== Демонстрация работы методов ===");
                sb.AppendLine();

                // Вызов методов интерфейса через ссылку на IFigure
                IFigure ifig = figure;
                sb.AppendLine($"Название фигуры: {ifig.Name}");
                sb.AppendLine($"Объём: {ifig.Volume():F4}");
                sb.AppendLine($"Площадь поверхности: {ifig.SurfaceArea():F4}");
                sb.AppendLine();

                // Виртуальный метод Describe(): для куба — переопределённая версия,
                // для цилиндра и тетраэдра — версия родителя
                sb.AppendLine("Виртуальный метод Describe():");
                sb.AppendLine(figure.Describe());

                // Перегруженный метод Describe(string) — есть только у куба
                if (figure is Cube cube)
                {
                    sb.AppendLine("Перегруженный метод Describe(header):");
                    sb.AppendLine(cube.Describe("Отчёт по кубу: "));
                }

                // Демонстрация полиморфизма: список тел разных типов
                sb.AppendLine();
                sb.AppendLine("=== Полиморфизм: список тел ===");
                List<Solid> solids = new List<Solid>
                {
                    new Cube(2),
                    new Cylinder(1, 5),
                    new Tetrahedron(3)
                };
                foreach (Solid s in solids)
                    sb.AppendLine(s.Describe());

                OutputBox.Text = sb.ToString();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
