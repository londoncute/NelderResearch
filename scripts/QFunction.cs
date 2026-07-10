namespace NELDER
{
    public class QFunction : IObjectiveFunction
    {
        private readonly double[,] A;
        private readonly double[] B;
        public double[,] AOut => A;
        public double[] BOut => B;

        public int Dimension => B.Length;

        public QFunction(double[,] A, double[] B)
        {
            this.A = A;
            this.B = B;
        }

        public double Evaluate(double[] x)
        {
            int n = B.Length;
            double quad = 0.0;
            double linear = 0.0;

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    quad += A[i, j] * x[i] * x[j];

            for (int i = 0; i < n; i++)
                linear += B[i] * x[i];

            double value = quad + linear;


            return value;
        }
    }

}