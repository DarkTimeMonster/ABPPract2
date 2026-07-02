using System;

namespace AbstractPluginsLib.Plugins
{
    public class LogarithmPluginBase : MathOperationBase
    {
        public override string Name => "Логарифм (основание b)";
        public override string Symbol => "log";
        public override double Execute(double a, double b)
        {
            if (a <= 0 || b <= 0 || b == 1) throw new ArgumentException("Неверные аргументы для логарифма.");
            return Math.Log(a, b);
        }
    }
}
