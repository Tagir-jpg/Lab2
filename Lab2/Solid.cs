namespace Lab2
{
      
    
    public abstract class Solid : IFigure
    {
        
        private string name;

        /// Свойство: название тела (пустые значения заменяются на «Тело»).
        public string Name
        {
            get => name;
            set => name = string.IsNullOrWhiteSpace(value) ? "Тело" : value;
        }

        /// конструктор базового класса — вызывается из наследников через base().
        /// <param name="name">Название тела</param>
        protected Solid(string name)
        {
            Name = name;
        }

        /// вычислить объём тела (реализуется в наследниках)
        public abstract double Volume();

        /// вычислить площадь поверхности тела (реализуется в наследниках)
        public abstract double SurfaceArea();

        
        /// виртуальный метод: возвращает строку с описанием тела.
        /// переопределяется в классе Cube, в Cylinder и Tetrahedron НЕ переопределяется.
        
        public virtual string Describe()
        {
            return $"{Name}: объём = {Volume():F3}, площадь поверхности = {SurfaceArea():F3}";
        }
    }
}
