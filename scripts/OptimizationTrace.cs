namespace NELDER
{
    public class OptimizationTrace
    {
        public int Iterations { get; set; }
        public int FunctionCalls { get; set; }

        public List<double> SimplexSizes { get; } = new();
        public int ReflectionCount { get; set; }
        public int ExpansionCount { get; set; }
        public int ContractionCount { get; set; }

        public int BoundaryViolations { get; set; }
    }

}