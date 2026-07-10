using NELDER;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NCalc;

namespace NELDER
{
    public class FormulaFunction : IObjectiveFunction
    {
        private readonly Expression expression;
        private readonly int dimension;

        public int Dimension => dimension;

        public FormulaFunction(string formula, int dimension)
        {
            this.dimension = dimension;
            expression = new Expression(formula);
        }

        public double Evaluate(double[] x)
        {
            if (x.Length != dimension)
                throw new ArgumentException("Размерность не совпадает");

            // передаём переменные x0, x1, x2...
            for (int i = 0; i < dimension; i++)
            {
                expression.Parameters["x" + i] = x[i];
            }

            return Convert.ToDouble(expression.Evaluate());
        }
    }
}
