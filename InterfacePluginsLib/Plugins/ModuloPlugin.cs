using System;

namespace InterfacePluginsLib.Plugins
{
    public class ModuloPlugin : IMathOperation
    {
        public string Name => "Остаток от деления";
        public string Symbol => "%";
        public double Execute(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("Деление на ноль невозможно.");
            return a % b;
        }
    }
}
