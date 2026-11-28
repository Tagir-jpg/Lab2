using System;

namespace Lab2
{
    /// <summary>Цилиндр — задаётся радиусом основания и высотой.</summary>
    public class Cylinder : Solid
    {
        // Поле: радиус основания
        private double radius;

        // Поле: высота цилиндра
        private double height;

        /// <summary>Свойство: радиус основания (должен быть положительным).</summary>
        public double Radius
        {
            get => radius;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Радиус цилиндра должен быть больше нуля!");
                radius = value;
            }
        }

        /// <summary>Свойство: высота цилиндра (должна быть положительной).</summary>
        public double Height
        {
            get => height;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Высота цилиндра должна быть больше нуля!");
                height = value;
            }
        }

        /// <summary>Конструктор цилиндра — вызывает конструктор родителя через base().</summary>
        public Cylinder(double radius, double height) : base("Цилиндр")
        {
            Radius = radius;
            Height = height;
        }

        /// <summary>Объём цилиндра: V = π r² h.</summary>
        public override double Volume() => Math.PI * Radius * Radius * Height;

        /// <summary>Площадь полной поверхности: S = 2π r (r + h).</summary>
        public override double SurfaceArea() => 2 * Math.PI * Radius * (Radius + Height);

        // Метод Describe() здесь НЕ переопределяется — работает версия из класса Solid.
    }
}
