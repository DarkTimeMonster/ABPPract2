using System;

namespace AbstractPluginsLib.Plugins
{
    public class FactorialPluginBase : MathOperationBase
    {
        public override string Name => "Факториал (второй аргумент игнорируется)";
        public override string Symbol => "!";
        public override double Execute(double a, double b)
        {
            if (a < 0 || a != Math.Floor(a)) throw new ArgumentException("Факториал определен только для целых неотрицательных чисел.");
            double result = 1;
            for (int i = 2; i <= (int)a; i++) result *= i;
            return result;
        }
    }
}
