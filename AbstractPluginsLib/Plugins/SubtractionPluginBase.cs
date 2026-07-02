namespace AbstractPluginsLib.Plugins
{
    public class SubtractionPluginBase : MathOperationBase
    {
        public override string Name => "Вычитание";
        public override string Symbol => "-";
        public override double Execute(double a, double b) => a - b;
    }
}
