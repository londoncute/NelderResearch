using NELDER;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiplomLib
{

    public class HypersurfaceConstraint : IConstraint
    {
        private readonly Func<double[], double> _g;
        private readonly int _expectedDim; // -1 = don't check
        private const double DefaultEps = 1e-6;

        public int ExpectedDimension => _expectedDim;

        public HypersurfaceConstraint(Func<double[], double> g, int expectedDimension = -1)
        {
            _g = g ?? throw new ArgumentNullException(nameof(g));
            _expectedDim = expectedDimension;
        }

        public double Evaluate(double[] x)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            if (_expectedDim != -1 && x.Length != _expectedDim)
                throw new ArgumentException($"Dimension mismatch: expected {_expectedDim}, got {x.Length}");

            return _g(x);
        }

        /// <summary>Вычисление численного градиента центральными разностями.</summary>
        private double[] ComputeGradient(double[] x, double eps = DefaultEps)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            int n = x.Length;
            double[] grad = new double[n];
            double[] tmp = new double[n];

            for (int i = 0; i < n; i++)
                tmp[i] = x[i];

            for (int i = 0; i < n; i++)
            {
                double old = tmp[i];
                double h = eps * Math.Max(1.0, Math.Abs(old)); // scale eps
                tmp[i] = old + h;
                double f1 = _g(tmp);
                tmp[i] = old - h;
                double f2 = _g(tmp);
                grad[i] = (f1 - f2) / (2.0 * h);
                tmp[i] = old;
            }

            return grad;
        }

        /// <summary>
        /// Проекция точки на поверхность g(x)=0 вдоль нормали (градиента).
        /// Если градиент нулевой — метод делает fallback и не двигает точку.
        /// </summary>
        public void Project(ref double[] x)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            double v = Evaluate(x);
            if (Math.Abs(v) < 1e-12) return; // уже на поверхности (или близко)

            // если точка уже внутри (g<=0), то проекция нужна только если g>0 (нарушение)
            if (v <= 0.0)
                return;

            double[] grad = ComputeGradient(x);
            double gradNormSq = 0.0;
            for (int i = 0; i < grad.Length; i++) gradNormSq += grad[i] * grad[i];

            if (gradNormSq <= 0.0)
            {
                // fallback: не знаем в каком направлении двигаться — оставляем x как есть
                return;
            }

            // x <- x - v * grad / ||grad||^2
            double factor = v / gradNormSq;
            for (int i = 0; i < x.Length; i++)
                x[i] -= factor * grad[i];
        }

        /// <summary>Отражение точки относительно гиперповерхности (аппрокс. через нормаль в текущей точке).</summary>
        public void Reflect(ref double[] x)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            double v = Evaluate(x);
            if (Math.Abs(v) < 1e-12) return;
            if (v <= 0.0) return;

            double[] grad = ComputeGradient(x);
            double gradNormSq = 0.0;
            for (int i = 0; i < grad.Length; i++) gradNormSq += grad[i] * grad[i];

            if (gradNormSq <= 0.0)
            {
                // fallback: ничего не делаем
                return;
            }

            // x <- x - 2 * v * grad / ||grad||^2
            double factor = 2.0 * v / gradNormSq;
            for (int i = 0; i < x.Length; i++)
                x[i] -= factor * grad[i];
        }

        /// <summary>
        /// Penalty: возвращает приближённое квадрат расстояния до поверхности (если g(x)>0),
        /// используя приближение distance ≈ g(x)/||∇g(x)||.
        /// Формула: penalty = max(0, g(x))^2 / ||∇g||^2.
        /// Если градиент ≈ 0 возвращается g^2 как fallback.
        /// </summary>
        public double Penalty(double[] x)
        {
            if (x == null) throw new ArgumentNullException(nameof(x));
            double v = Evaluate(x);
            if (v <= 0.0) return 0.0;

            double[] grad = ComputeGradient(x);
            double gradNormSq = 0.0;
            for (int i = 0; i < grad.Length; i++) gradNormSq += grad[i] * grad[i];

            if (gradNormSq <= 0.0)
            {
                // fallback: если градиент нулевой — возвращаем v^2
                return v * v;
            }

            return (v * v) / gradNormSq;
        }
    }

}
