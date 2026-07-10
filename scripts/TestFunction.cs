using DiplomLib;

namespace NELDER
{
    public class TestFunction
    {
        public int Dimension { get; }
        public IObjectiveFunction Function { get; }
        public ConstraintSet Constraint { get; }
        public double[] TrueMinimum { get; }
        public string Description { get; }

        public string Formula { get; set; }
        public string ConstraintType { get; set; }

        public TestFunction(
            IObjectiveFunction function,
            ConstraintSet constraint,
            double[] trueMinimum,
            string description,
            string formula,
            string constType)
        {
            Function = function;
            Constraint = constraint;
            TrueMinimum = trueMinimum;
            Dimension = trueMinimum.Length;
            Description = description;
            Formula = formula;
            ConstraintType = constType;
        }
    }

}