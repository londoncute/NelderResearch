using DiplomLib;

namespace NELDER
{
    public class MultimodalFunction : IObjectiveFunction
    {
        private readonly double[,] A;
        private readonly double[] B;
        private readonly double[] C;
        private readonly double[] Omega;
        

        public int Dimension => B.Length;

        public MultimodalFunction(
            double[,] A,
            double[] B,
            double[] C,
            double[] Omega)
        {
            this.A = A;
            this.B = B;
            this.C = C;
            this.Omega = Omega;
        }

        public double Evaluate(double[] x)
        {
            int n = Dimension;
            double value = 0;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    value += A[i, j] * x[i] * x[j];

                value += B[i] * x[i];
                value += C[i] * Math.Sin(Omega[i] * x[i]);
            }


            return value;
        }
    }

}