namespace AbstractPluginsLib.Plugins
{
    public class AdditionPluginBase : MathOperationBase
    {
        public override string Name => "Сложение";
        public override string Symbol => "+";
        public override double Execute(double a, double b) => a + b;
    }
}
