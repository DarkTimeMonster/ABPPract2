using System;

namespace InterfacePluginsLib.Plugins
{
    public class PowerPlugin : IMathOperation
    {
        public string Name => "Возведение в степень";
        public string Symbol => "^";
        public double Execute(double a, double b) => Math.Pow(a, b);
    }
}
