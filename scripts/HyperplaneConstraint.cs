using DiplomLib;

namespace NELDER
{

    public class HyperplaneConstraint : IConstraint
    {
        private readonly double[] a;
        private readonly double b;
        private readonly double _normSquared; // для оптимизации

        public int ExpectedDimension => a.Length;

        public HyperplaneConstraint(double[] coefficients, double bias)
        {
            if (coefficients == null || coefficients.Length == 0)
                throw new ArgumentException("coefficients must be non-null and non-empty", nameof(coefficients));

            a = (double[])coefficients.Clone();
            b = bias;

            double ns = 0.0;
            for (int i = 0; i < a.Length; i++) ns += a[i] * a[i];
            _normSquared = ns;
            if (_normSquared == 0.0)
                throw new ArgumentException("Coefficient vector must be non-zero", nameof(coefficients));
        }

        public double Evaluate(double[] x)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            if (x.Length != a.Length)
                throw new ArgumentException($"Dimension mismatch: expected {a.Length}, got {x.Length}");

            double sum = 0.0;
            for (int i = 0; i < a.Length; i++)
                sum += a[i] * x[i];

            return sum - b;
        }

        /// <summary>Проекция точки на допустимую полупространство вдоль нормали (если точка вне).</summary>
        public void Project(ref double[] x)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            double value = Evaluate(x);
            if (value <= 0.0) return; // уже внутри

            double alpha = value / _normSquared; // смещение вдоль a
            for (int i = 0; i < a.Length; i++)
                x[i] -= alpha * a[i];
        }

        /// <summary>Отражение точки относительно границы гиперплоскости (если точка вне).</summary>
        public void Reflect(ref double[] x)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            double value = Evaluate(x);
            if (value <= 0.0) return;

            double alpha = 2.0 * value / _normSquared;
            for (int i = 0; i < a.Length; i++)
                x[i] -= alpha * a[i];
        }

        /// <summary>
        /// Штраф (penalty) возвращает квадрат расстояния до гиперплоскости, если есть нарушение,
        /// иначе 0. Формально: penalty = max(0, g(x))^2 / ||a||^2.
        /// </summary>
        public double Penalty(double[] x)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            double v = Evaluate(x);
            if (v <= 0.0) return 0.0;

            // squared distance = v^2 / ||a||^2 = v^2 / _normSquared
            return (v * v) / _normSquared;
        }
    }


}