using System;

namespace InterfacePluginsLib.Plugins
{
    public class FactorialPlugin : IMathOperation
    {
        public string Name => "Факториал (второй аргумент игнорируется)";
        public string Symbol => "!";
        public double Execute(double a, double b)
        {
            if (a < 0 || a != Math.Floor(a)) throw new ArgumentException("Факториал определен только для целых неотрицательных чисел.");
            double result = 1;
            for (int i = 2; i <= (int)a; i++) result *= i;
            return result;
        }
    }
}
