using System;

namespace AbstractPluginsLib.Plugins
{
    public class PowerPluginBase : MathOperationBase
    {
        public override string Name => "Возведение в степень";
        public override string Symbol => "^";
        public override double Execute(double a, double b) => Math.Pow(a, b);
    }
}
