using NELDER;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiplomLib
{
    public class ConstraintSet
    {
        private readonly List<IConstraint> _constraints = new();

        private  BoundaryMode _mode;
        private readonly double _penaltyWeight;
        private int  dimension;
        public ConstraintSet(int dim,
            BoundaryMode mode = BoundaryMode.Penalty,
            double penaltyWeight = 500)
        {
            dimension = dim;
            _mode = mode;
            _penaltyWeight = penaltyWeight;
        }

        public void Add(IConstraint constraint)
        {
            _constraints.Add(constraint);
        }

        public double[] GetInteriorPoint(int iterations = 500)
        {
            Random rnd = new Random();

            double[] bestPoint = new double[dimension];
            double bestScore = double.NegativeInfinity;

            for (int k = 0; k < iterations; k++)
            {
                double[] candidate = new double[dimension];

                for (int i = 0; i < dimension; i++)
                    candidate[i] = rnd.NextDouble() * 2 - 1; // [-1,1]

                double score = Score(candidate);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestPoint = (double[])candidate.Clone();
                }
            }

            return bestPoint;
        }
        private double Score(double[] x)
        {
            double score = 0;

            foreach (var c in _constraints)
            {
                double v = c.Evaluate(x);

                if (v > 0)
                    score -= v * v; // штраф если вне области
                else
                    score += -v; // чем дальше внутрь, тем лучше
            }

            return score;
        }

        public double[] FindBoundaryPoint(double[] startPoint, double[] direction)
        {
            double[] inside = (double[])startPoint.Clone();
            double[] outside = (double[])startPoint.Clone();

            double step = 0.1;

            // ищем точку вне области
            while (IsInside(outside))
            {
                for (int i = 0; i < outside.Length; i++)
                    outside[i] = startPoint[i] + direction[i] * step;

                step *= 2;

                if (step > 1e6)
                    throw new Exception("Direction does not leave domain");
            }

            // бинарный поиск границы
            for (int iter = 0; iter < 60; iter++)
            {
                double[] mid = new double[startPoint.Length];

                for (int i = 0; i < mid.Length; i++)
                    mid[i] = (inside[i] + outside[i]) * 0.5;

                if (IsInside(mid))
                    inside = mid;
                else
                    outside = mid;
            }

            return inside;
        }
        public double[] RandomBoundaryPoint(double[] startPoint)
        {
            Random rnd = new Random();

            int dim = startPoint.Length;

            double[] dir = new double[dim];

            for (int i = 0; i < dim; i++)
                dir[i] = rnd.NextDouble() * 2 - 1;

            // нормализация направления
            double norm = Math.Sqrt(dir.Sum(v => v * v));

            for (int i = 0; i < dim; i++)
                dir[i] /= norm;

            return FindBoundaryPoint(startPoint, dir);
        }

        public double[] PointOnHypersurface(int index, double[] startPoint)
        {
            var surface = _constraints[index];

            double[] x = (double[])startPoint.Clone();

            for (int iter = 0; iter < 200; iter++)
            {
                double v = surface.Evaluate(x);

                if (Math.Abs(v) < 1e-6)
                    return x;

                // численный градиент
                double[] grad = new double[x.Length];
                double eps = 1e-6;

                for (int i = 0; i < x.Length; i++)
                {
                    double old = x[i];
                    x[i] = old + eps;
                    double f1 = surface.Evaluate(x);
                    x[i] = old - eps;
                    double f2 = surface.Evaluate(x);
                    x[i] = old;

                    grad[i] = (f1 - f2) / (2 * eps);
                }

                double norm = Math.Sqrt(grad.Sum(g => g * g));

                if (norm == 0)
                    break;

                for (int i = 0; i < x.Length; i++)
                    x[i] -= v * grad[i] / (norm * norm);
            }

            return x;
        }


        public bool IsInside(double[] x)
        {
            foreach (var c in _constraints)
            {
                if (c.Evaluate(x) > 0)
                    return false;
            }

            return true;
        }

        public double Penalty(double[] x)
        {
            if (_mode != BoundaryMode.Penalty)
                return 0;

            double penalty = 0;

            foreach (var c in _constraints)
            {
                double v = c.Evaluate(x);

                if (v > 0)
                    penalty += v * v;
            }

            return penalty * _penaltyWeight;
        }

        public void Apply(ref double[] x)
        {
            if (_mode == BoundaryMode.Penalty)
                return;

            foreach (var c in _constraints)
            {
                double v = c.Evaluate(x);

                if (v <= 0)
                    continue;

                if (_mode == BoundaryMode.Clamp)
                {
                    // простая коррекция (проекция вдоль градиента ограничения)
                    if (c is HyperplaneConstraint hp)
                    {
                        hp.Project(ref x);
                    }
                }
                else if (_mode == BoundaryMode.Reflect)
                {
                    if (c is HyperplaneConstraint hp)
                    {
                        hp.Reflect(ref x);
                    }
                }
            }
        }
    }
}
