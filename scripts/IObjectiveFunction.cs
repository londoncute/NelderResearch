namespace NELDER
{
    public interface IObjectiveFunction
    {
        double Evaluate(double[] x);
        int Dimension { get; }
    }

}