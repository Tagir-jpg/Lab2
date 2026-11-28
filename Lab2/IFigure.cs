namespace Lab2
{
    /// Интерфейс объёмной геометрической фигуры.
    public interface IFigure
    {
        /// название фигуры.
        string Name { get; }

        /// вычислить объём фигуры
        double Volume();

        /// Вычислить площадь поверхности фигуры
        double SurfaceArea();
    }
}
