using System;

namespace Lab2
{
    /// <summary>Правильный тетраэдр — пирамида с четырьмя равными гранями.</summary>
    public class Tetrahedron : Solid
    {
        // Поле: длина ребра тетраэдра
        private double edge;

        /// <summary>Свойство: длина ребра (должна быть положительной).</summary>
        public double Edge
        {
            get => edge;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Ребро тетраэдра должно быть больше нуля!");
                edge = value;
            }
        }

        /// <summary>Конструктор тетраэдра — вызывает конструктор родителя через base().</summary>
        public Tetrahedron(double edge) : base("Тетраэдр")
        {
            Edge = edge;
        }

        /// <summary>Объём правильного тетраэдра: V = a³ / (6√2).</summary>
        public override double Volume() => Math.Pow(Edge, 3) / (6 * Math.Sqrt(2));

        /// <summary>Площадь поверхности: S = √3 · a².</summary>
        public override double SurfaceArea() => Math.Sqrt(3) * Edge * Edge;

        // Метод Describe() здесь НЕ переопределяется — работает версия из класса Solid.
    }
}
