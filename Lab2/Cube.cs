using System;

namespace Lab2
{
    
    public class Cube : Solid
    {
        // поле длина ребра куба
        private double side;

        /// длинна должна быть больше 0
        public double Side
        {
            get => side;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Ребро куба должно быть больше нуля!");
                side = value;
            }
        }

        
        /// Конструктор куба. Вызывает конструктор родительского класса Solid
        /// с помощью ключевого слова base.
        
        /// <param name="side">Длина ребра</param>
        public Cube(double side) : base("Куб")
        {
            Side = side;
        }

        /// объём куба a^3
        public override double Volume() => Math.Pow(Side, 3);

        /// площадь поверхности куба 6a^2
        public override double SurfaceArea() => 6 * Side * Side;

        /// переопределение виртуального метода родителя
        public override string Describe()
        {
            return $"Куб с ребром {Side}: объём = {Volume():F3}, площадь поверхности = {SurfaceArea():F3}";
        }

        
        /// Перегрузка метода родителя: тот же метод Describe, но с другим набором параметров (строка-заголовок
        /// <param name="header">Заголовок отчёта</param>
        public string Describe(string header)
        {
            return header + base.Describe();
        }
    }
}
