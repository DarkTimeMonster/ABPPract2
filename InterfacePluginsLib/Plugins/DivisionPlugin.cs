using System;

namespace InterfacePluginsLib.Plugins
{
    public class DivisionPlugin : IMathOperation
    {
        public string Name => "Деление";
        public string Symbol => "/";
        public double Execute(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("Деление на ноль невозможно.");
            return a / b;
        }
    }
}
