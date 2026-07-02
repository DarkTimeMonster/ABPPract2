using System;

namespace InterfacePluginsLib.Plugins
{
    public class LogarithmPlugin : IMathOperation
    {
        public string Name => "Логарифм (основание b)";
        public string Symbol => "log";
        public double Execute(double a, double b)
        {
            if (a <= 0 || b <= 0 || b == 1) throw new ArgumentException("Неверные аргументы для логарифма.");
            return Math.Log(a, b);
        }
    }
}
