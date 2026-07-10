using DiplomLib;
using System.Data;

namespace NELDER
{
    public static class QFactory
    {
        public static double[,] GeneratePositiveDefiniteMatrix(int n, Random rnd)
        {
            double[,] R = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    R[i, j] = rnd.NextDouble() * 2 - 1;

            double[,] A = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    for (int k = 0; k < n; k++)
                        A[i, j] += R[k, i] * R[k, j];

            for (int i = 0; i < n; i++)
                A[i, i] += n;

            return A;
        }

        private static void SaveToFile(string file, double[,] A, double[] B, string tag)
        {
            using var w = new StreamWriter(file);
            int n = B.Length;

            w.WriteLine($"# Type: {tag}");
            w.WriteLine($"# Dimension: {n}");
            w.WriteLine("\nA =");

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    w.Write($"{A[i, j]:F6} ");
                w.WriteLine();
            }

            w.WriteLine("\nB =");
            for (int i = 0; i < n; i++)
                w.WriteLine($"{B[i]:F6}");
        }

        // --- Внутри области ---
        public static (QFunction, double[] xStar) CreateInsideMinimum(
    int n, ConstraintSet _constraint, Random rnd, string file = "Q_inside.txt")
        {
            var A = GeneratePositiveDefiniteMatrix(n, rnd);

            double[] xStar = new double[n];

            xStar = _constraint.GetInteriorPoint();
            // B = -2 A x*
            double[] B = new double[n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    B[i] -= 2 * A[i, j] * xStar[j];

            SaveToFile(file, A, B, "Minimum inside box");

            return (new QFunction(A, B), xStar);
        }


        // --- На границе ---
        public static (QFunction, double[] xStar) CreateBoundaryMinimum(
    int n,ConstraintSet _constraint, Random rnd, string file = "Q_boundary.txt")
        {
            var A = GeneratePositiveDefiniteMatrix(n, rnd);

            double[] xStar = new double[n];

            xStar = _constraint.RandomBoundaryPoint(_constraint.GetInteriorPoint());
                       
            // B = -2 A x*
            double[] B = new double[n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    B[i] -= 2 * A[i, j] * xStar[j];

            SaveToFile(file, A, B, "Minimum on boundary");

            return (new QFunction(A, B), xStar);
        }

        
       
    }

}