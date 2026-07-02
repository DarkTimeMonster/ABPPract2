namespace InterfacePluginsLib.Plugins
{
    public class MultiplicationPlugin : IMathOperation
    {
        public string Name => "Умножение";
        public string Symbol => "*";
        public double Execute(double a, double b) => a * b;
    }
}
