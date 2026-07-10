using DiplomLib;

namespace NELDER
{
    public class NelderMead
    {
        private readonly IObjectiveFunction f;
        private readonly ConstraintSet domain;
        private readonly OptimizationTrace trace;

        public double Alpha { get; }
        public double Gamma { get; }
        public double Rho { get; }
        public double Sigma { get; }
        public int MaxIter { get; }

        public List<double[]> History { get; } = new();

        public NelderMead(
            IObjectiveFunction f,
            ConstraintSet domain = null,
            OptimizationTrace trace = null,
            double alpha = 1.0,
            double gamma = 2.0,
            double rho = 0.5,
            double sigma = 0.5,
            int maxIter = 3000)
        {
            this.f = f;
            this.domain = domain;
            this.trace = trace ?? new OptimizationTrace();

            Alpha = alpha;
            Gamma = gamma;
            Rho = rho;
            Sigma = sigma;
            MaxIter = maxIter;
        }

        private double[] Correct(double[] x)
        {
            double[] c = (double[])x.Clone();
            if (domain != null)
            {
                double oldValue = f.Evaluate(c);
                domain.Apply(ref c);
                double newValue = f.Evaluate(c) + domain.Penalty(x);//classic
                if (!domain.IsInside(c))
                    trace.BoundaryViolations++;
            }
            return c;
        }

        public double[] Minimize(double[] start, double step = 1.0)
        {
            int n = f.Dimension;

            // --- Инициализация симплекса ---
            double[][] simplex = new double[n + 1][];
            double[] values = new double[n + 1];

            simplex[0] = Correct(start);
            values[0] = f.Evaluate(simplex[0]);
            trace.FunctionCalls++;

            for (int i = 1; i <= n; i++)
            {
                double[] p = (double[])start.Clone();
                p[i - 1] += step;
                simplex[i] = Correct(p);
                values[i] = f.Evaluate(simplex[i]);
                trace.FunctionCalls++;
            }

            // --- Параметры условия выхода ---
            double tolX = 1e-6;  // точность по аргументу
            double tolF = 1e-8;  // точность по функции

            // --- Основной цикл ---
            for (int iter = 0; iter < MaxIter; iter++)
            {
                trace.Iterations++;

                Array.Sort(values, simplex);
                History.Add((double[])simplex[0].Clone());

                // --- Проверка сходимости ---
                double fRange = values[n] - values[0];
                double size = SimplexSize(simplex);
                if (fRange < tolF && size < tolX)
                    break;

                double[] best = simplex[0];
                double[] worst = simplex[n];
                double[] secondWorst = simplex[n - 1];

                // --- Центроид без худшей точки ---
                double[] centroid = new double[n];
                for (int i = 0; i < n; i++)
                {
                    double sum = 0;
                    for (int j = 0; j < n; j++)
                        sum += simplex[j][i];
                    centroid[i] = sum / n;
                }

                // --- Reflection ---
                double[] reflected = new double[n];
                for (int i = 0; i < n; i++)
                    reflected[i] = centroid[i] + Alpha * (centroid[i] - worst[i]);
                reflected = Correct(reflected);
                double fr = f.Evaluate(reflected);
                trace.FunctionCalls++;
                trace.ReflectionCount++;

                if (fr < values[0]) // Expansion
                {
                    double[] expanded = new double[n];
                    for (int i = 0; i < n; i++)
                        expanded[i] = centroid[i] + Gamma * (reflected[i] - centroid[i]);
                    expanded = Correct(expanded);
                    double fe = f.Evaluate(expanded);
                    trace.FunctionCalls++;
                    trace.ExpansionCount++;

                    if (fe < fr)
                    {
                        simplex[n] = expanded;
                        values[n] = fe;
                    }
                    else
                    {
                        simplex[n] = reflected;
                        values[n] = fr;
                    }
                }
                else if (fr < values[n - 1]) // Accept reflection
                {
                    simplex[n] = reflected;
                    values[n] = fr;
                }
                else // Contraction or Shrink
                {
                    double[] contracted = new double[n];
                    for (int i = 0; i < n; i++)
                        contracted[i] = centroid[i] + Rho * (worst[i] - centroid[i]);
                    contracted = Correct(contracted);
                    double fc = f.Evaluate(contracted);
                    trace.FunctionCalls++;
                    trace.ContractionCount++;

                    if (fc < values[n])
                    {
                        simplex[n] = contracted;
                        values[n] = fc;
                    }
                    else
                    {
                        // Shrink
                        for (int i = 1; i <= n; i++)
                        {
                            for (int j = 0; j < n; j++)
                                simplex[i][j] = best[j] + Sigma * (simplex[i][j] - best[j]);
                            simplex[i] = Correct(simplex[i]);
                            values[i] = f.Evaluate(simplex[i]);
                            trace.FunctionCalls++;
                        }
                    }
                }

                // --- Сохраняем размер симплекса ---
                trace.SimplexSizes.Add(SimplexSize(simplex));
            }

            Array.Sort(values, simplex);
            return simplex[0];
        }


        private double SimplexSize(double[][] simplex)
        {
            // Среднее расстояние от лучшей точки до остальных
            double[] best = simplex[0];
            double sum = 0;
            for (int i = 1; i < simplex.Length; i++)
            {
                sum += Distance(best, simplex[i]);
            }
            return sum / (simplex.Length - 1);
        }

        private double Distance(double[] a, double[] b)
        {
            double s = 0;
            for (int i = 0; i < a.Length; i++)
                s += (a[i] - b[i]) * (a[i] - b[i]);
            return Math.Sqrt(s);
        }
    }

}