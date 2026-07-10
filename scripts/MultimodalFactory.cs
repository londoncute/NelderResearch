using DiplomLib;
using NELDER;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NELDER
{
    public class MultimodalFactory
    {
        public static (IObjectiveFunction f, double[] xStar)
            CreateInsideMinimum(
                int n,
                double[] min,
                double[] max,
                Random rnd,
                string file)
        {
            var A = QFactory.GeneratePositiveDefiniteMatrix(n, rnd);

            
            var domain = ConstraintFactory.CreateHyperParallelepiped(min, max, BoundaryMode.Penalty);
            var xStar = domain.GetInteriorPoint();

            double[] B = new double[n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    B[i] -= 2 * A[i, j] * xStar[j];

            double[] C = new double[n];
            double[] Omega = new double[n];
            for (int i = 0; i < n; i++)
            {
                C[i] = 2 + rnd.NextDouble() * 4;
                Omega[i] = 1 + rnd.NextDouble() * 3;
            }

            
            var f = new MultimodalFunction(A, B, C, Omega);

            SaveMultimodal(file, A, B, C, Omega, xStar, "Multimodal inside");

            return (f, xStar);
        }

        public static (IObjectiveFunction f, double[] xStar)
            CreateBoundaryMinimum(
                int n,
                double[] min,
                double[] max,
                Random rnd,
                string file)
        {
            var A = QFactory.GeneratePositiveDefiniteMatrix(n, rnd);

            var domain = ConstraintFactory.CreateHyperParallelepiped(min, max, BoundaryMode.Penalty);
            var xStar = domain.RandomBoundaryPoint(domain.GetInteriorPoint());

            double[] B = new double[n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    B[i] -= 2 * A[i, j] * xStar[j];

            double[] C = new double[n];
            double[] Omega = new double[n];
            for (int i = 0; i < n; i++)
            {
                C[i] = 3 + rnd.NextDouble() * 5;
                Omega[i] = 1 + rnd.NextDouble() * 4;
            }

            var f = new MultimodalFunction(A, B, C, Omega);

            SaveMultimodal(file, A, B, C, Omega, xStar, "Multimodal boundary");

            return (f, xStar);
        }

        private static void SaveMultimodal(
            string file,
            double[,] A,
            double[] B,
            double[] C,
            double[] Omega,
            double[] xStar,
            string tag)
        {
            using var w = new StreamWriter(file);
            w.WriteLine($"# {tag}");
            w.WriteLine($"# Dimension: {xStar.Length}");

            w.WriteLine("\nA =");
            for (int i = 0; i < xStar.Length; i++)
            {
                for (int j = 0; j < xStar.Length; j++)
                    w.Write($"{A[i, j]:F6} ");
                w.WriteLine();
            }

            w.WriteLine("\nB =");
            foreach (var v in B) w.WriteLine($"{v:F6}");

            w.WriteLine("\nC =");
            foreach (var v in C) w.WriteLine($"{v:F6}");

            w.WriteLine("\nOmega =");
            foreach (var v in Omega) w.WriteLine($"{v:F6}");

            w.WriteLine("\nxStar:");
            w.WriteLine(string.Join(", ", xStar));
        }
    }

}
