namespace InterfacePluginsLib.Plugins
{
    public class AdditionPlugin : IMathOperation
    {
        public string Name => "Сложение";
        public string Symbol => "+";
        public double Execute(double a, double b) => a + b;
    }
}
