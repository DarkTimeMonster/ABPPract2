namespace AbstractPluginsLib.Plugins
{
    public class MultiplicationPluginBase : MathOperationBase
    {
        public override string Name => "Умножение";
        public override string Symbol => "*";
        public override double Execute(double a, double b) => a * b;
    }
}
