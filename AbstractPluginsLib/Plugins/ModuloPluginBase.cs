using System;

namespace AbstractPluginsLib.Plugins
{
    public class ModuloPluginBase : MathOperationBase
    {
        public override string Name => "Остаток от деления";
        public override string Symbol => "%";
        public override double Execute(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("Деление на ноль невозможно.");
            return a % b;
        }
    }
}
