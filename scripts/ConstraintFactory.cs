using NELDER;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiplomLib
{
    public  class ConstraintFactory
    {
        //BoundaryMode mode = BoundaryMode.Clamp;

        public static ConstraintSet CreateBoxAroundPoint(
    double[] center,
    double radius,
    BoundaryMode mode,
    double penalty = 1000)
        {
            int n = center.Length;

            double[] min = new double[n];
            double[] max = new double[n];

            for (int i = 0; i < n; i++)
            {
                min[i] = center[i] - radius;
                max[i] = center[i] + radius;
            }

            return CreateHyperParallelepiped(min, max, mode, penalty);
        }
        public static ConstraintSet CreateBoxSpherAroundPoint(
    double[] center,
    double radius,
    double radiusSph,
    BoundaryMode mode,
    double penalty = 1000)
        {
            int n = center.Length;

            double[] min = new double[n];
            double[] max = new double[n];

            for (int i = 0; i < n; i++)
            {
                min[i] = center[i] - radius;
                max[i] = center[i] + radius;
            }

            return CreateBoxWithSphericalCap(min, max, radiusSph, mode, penalty);
        }


        public static ConstraintSet CreateHyperParallelepiped(
            double[] lowerBounds,
            double[] upperBounds, BoundaryMode mode, double penalty = 1000)
        {
            if (lowerBounds.Length != upperBounds.Length)
                throw new ArgumentException("Bounds dimension mismatch");

            int n = lowerBounds.Length;

            var set = new ConstraintSet(lowerBounds.Length, mode, penalty);

            for (int i = 0; i < n; i++)
            {
                // x_i <= upper
                var upperCoeffs = new double[n];
                upperCoeffs[i] = 1.0;

                set.Add(new HyperplaneConstraint(upperCoeffs, upperBounds[i]));

                // x_i >= lower  ->  -x_i <= -lower
                var lowerCoeffs = new double[n];
                lowerCoeffs[i] = -1.0;

                set.Add(new HyperplaneConstraint(lowerCoeffs, -lowerBounds[i]));
            }

            return set;
        }
        public static ConstraintSet CreateBoxWithSphericalCap(
    double[] min,
    double[] max,
    double radius,
    BoundaryMode mode, 
    double penalty = 1000)
        {
            int n = min.Length;

            var set = new ConstraintSet(n, mode, penalty);

            // обычные стороны гиперпараллелепипеда
            for (int i = 0; i < n - 1; i++)
            {
                double[] a1 = new double[n];
                a1[i] = 1;
                set.Add(new HyperplaneConstraint(a1, max[i]));

                double[] a2 = new double[n];
                a2[i] = -1;
                set.Add(new HyperplaneConstraint(a2, -min[i]));
            }

            // нижняя граница последней координаты
            double[] bottom = new double[n];
            bottom[n - 1] = -1;
            set.Add(new HyperplaneConstraint(bottom, -min[n - 1]));

            // сферическая граница
            double[] center = new double[n];
            for (int i = 0; i < n; i++)
                center[i] = (min[i] + max[i]) / 2;

            set.Add(new HypersurfaceConstraint(x =>
            {
                double sum = 0;

                for (int i = 0; i < n; i++)
                    sum += (x[i] - center[i]) * (x[i] - center[i]);

                return sum - radius * radius;
            }));

            return set;
        }
    }
}
