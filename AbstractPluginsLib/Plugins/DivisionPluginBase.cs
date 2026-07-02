using System;

namespace AbstractPluginsLib.Plugins
{
    public class DivisionPluginBase : MathOperationBase
    {
        public override string Name => "Деление";
        public override string Symbol => "/";
        public override double Execute(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("Деление на ноль невозможно.");
            return a / b;
        }
    }
}
