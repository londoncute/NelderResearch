using System.Data;

public static class FormulaGenerator
{
    public static string Sphere(int n)
    {
        return string.Join(" + ", Enumerable.Range(0, n)
            .Select(i => $"x{i}*x{i}"));
    }

    public static string Rastrigin(int n)
    {
        var terms = Enumerable.Range(0, n)
            .Select(i => $"(x{i}*x{i} - 10*Cos(2*3.14159265*x{i}))");

        return $"{10 * n} + " + string.Join(" + ", terms);
    }

    public static string AbsSum(int n)
    {
        return string.Join(" + ", Enumerable.Range(0, n)
            .Select(i => $"Abs(x{i})"));
    }

    public static string MaxAbs(int n)
    {
        return string.Join(", ", Enumerable.Range(0, n)
            .Select(i => $"Abs(x{i})"))
            .Insert(0, "Max(") + ")";
    }
}