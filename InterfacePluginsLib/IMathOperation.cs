namespace InterfacePluginsLib
{
    public interface IMathOperation
    {
        string Name { get; }
        string Symbol { get; }
        double Execute(double a, double b);
    }
}
