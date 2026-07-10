using DiplomLib;
using Microsoft.Data.SqlClient;
using System.Diagnostics;

namespace NELDER
{
    class ExperimentRunner
    {
        private readonly List<TestFunction> _tests;
        //private readonly NelderMead _optimizer;
        private readonly ExperimentLogger _logger;

        public ExperimentRunner(List<TestFunction> tests,
            ExperimentLogger logger)
        {
            _tests = tests;
            _logger = logger;
        }
       

        private double Distance(double[] a, double[] b)
        {
            double s = 0;
            for (int i = 0; i < a.Length; i++)
                s += (a[i] - b[i]) * (a[i] - b[i]);
            return Math.Sqrt(s);
        }

        public void RunAll()
        {
            foreach (var test in _tests)
            {
                var result = RunSingle(test);
                _logger.Log(result);
            }
        }

        private ExperimentResult RunSingle(TestFunction test)
        {
            var trace = new OptimizationTrace();

            // Создаём оптимизатор с трассировкой
            var optimizer = new NelderMead(
                test.Function,
                test.Constraint,
                trace
            );

            // Стартовая точка — середина области ограничения
            double[] startPoint = test.Constraint.GetInteriorPoint();


            // старт таймера
            var stopwatch = Stopwatch.StartNew();
            // Минимизация
            double[] foundMinimum = optimizer.Minimize(startPoint);

            //  стоп таймера
            stopwatch.Stop();

            double executionTime = stopwatch.Elapsed.TotalMilliseconds;
            // Ошибка аргументов
            double argumentError = Distance(foundMinimum, test.TrueMinimum);

            // Ошибка функции
            double functionError =
                Math.Abs(
                    test.Function.Evaluate(foundMinimum) -
                    test.Function.Evaluate(test.TrueMinimum)
                );

            return new ExperimentResult(
                test,
                foundMinimum,
                argumentError,
                functionError,
                trace,
                executionTime
            );
        }

       
    }

}