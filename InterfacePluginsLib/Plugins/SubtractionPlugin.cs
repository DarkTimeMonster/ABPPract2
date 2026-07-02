namespace InterfacePluginsLib.Plugins
{
    public class SubtractionPlugin : IMathOperation
    {
        public string Name => "Вычитание";
        public string Symbol => "-";
        public double Execute(double a, double b) => a - b;
    }
}
