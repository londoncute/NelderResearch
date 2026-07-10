namespace NELDER
{
    public class ExperimentResult
    {
        public TestFunction TestFunction { get; }
        public double[] FoundMinimum { get; }
        public double ArgumentError { get; }
        public double FunctionError { get; }
        public OptimizationTrace Trace { get; }

        public double ExecutionTime { get; } 

        public ExperimentResult(
            TestFunction testFunction,
            double[] foundMinimum,
            double argumentError,
            double functionError,
            OptimizationTrace trace,
            double executionTime) 
        {
            TestFunction = testFunction;
            FoundMinimum = foundMinimum;
            ArgumentError = argumentError;
            FunctionError = functionError;
            Trace = trace;
            ExecutionTime = executionTime;
        }
    }

}