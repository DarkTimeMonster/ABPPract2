namespace AbstractPluginsLib
{
    public abstract class MathOperationBase
    {
        public abstract string Name { get; }
        public abstract string Symbol { get; }
        public abstract double Execute(double a, double b);
    }
}
