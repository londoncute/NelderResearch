using DiplomLib;
using NELDER;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=1111;Database=classicneleder";

ExperimentLogger logger = new ExperimentLogger(connectionString);


var tests = new List<TestFunction>();
Random rnd = new Random();

int[] dims = { 2, 3, 4, 5, 6 };
double penaltyW = 500;

foreach (int d in dims)
{
    double[] xStar = new double[d];

    // ===== Sphere =====
    string sphereFormula = FormulaGenerator.Sphere(d);

    AddTestsForFunction(
        tests,
        sphereFormula,
        d,
        xStar,
        $"Sphere n={d}",
        penaltyW
    );

    // ===== Rastrigin =====
    string rastriginFormula = FormulaGenerator.Rastrigin(d);

    AddTestsForFunction(
        tests,
        rastriginFormula,
        d,
        xStar,
        $"Rastrigin n={d}",
        penaltyW
    );

    // ===== L1 =====
    string absFormula = FormulaGenerator.AbsSum(d);

    AddTestsForFunction(
        tests,
        absFormula,
        d,
        xStar,
        $"L1 n={d}",
        penaltyW
    );
}



    int n = 2;

    // Rosenbrock
    AddTestsForFunction(
        tests,
        "100*(x1 - x0*x0)*(x1 - x0*x0) + (1 - x0)*(1 - x0)",
        n,
        new double[] { 1, 1 },
        "Rosenbrock",
        penaltyW
    );

    // Himmelblau
    AddTestsForFunction(
        tests,
        "(x0*x0 + x1 - 11)*(x0*x0 + x1 - 11) + (x0 + x1*x1 - 7)*(x0 + x1*x1 - 7)",
        n,
        new double[] { 3, 2 },
        "Himmelblau",
        penaltyW
    );

    // Booth
    AddTestsForFunction(
        tests,
        "(x0 + 2*x1 - 7)*(x0 + 2*x1 - 7) + (2*x0 + x1 - 5)*(2*x0 + x1 - 5)",
        n,
        new double[] { 1, 3 },
        "Booth",
        penaltyW
    );

    // Beale
    AddTestsForFunction(
        tests,
        "(1.5 - x0 + x0*x1)*(1.5 - x0 + x0*x1) + (2.25 - x0 + x0*x1*x1)*(2.25 - x0 + x0*x1*x1) + (2.625 - x0 + x0*x1*x1*x1)*(2.625 - x0 + x0*x1*x1*x1)",
        n,
        new double[] { 3, 0.5 },
        "Beale",
        penaltyW
    );
n = 1;

AddTestsForFunction(
    tests,
    "x0 > 0 ? x0*x0 : -x0",
    n,
    new double[] { 0 },
    "Piecewise",
    penaltyW
);

var runner = new ExperimentRunner(tests, logger);
runner.RunAll();


void AddTestsForFunction(
    List<TestFunction> tests,
    string formula,
    int n,
    double[] xStar,
    string name,
    double penaltyW)
{
    // ===== Box =====
    var boxConstraint = ConstraintFactory.CreateBoxAroundPoint(
        xStar,
        10,
        BoundaryMode.Penalty,
        penaltyW
    );

    tests.Add(new TestFunction(
        new FormulaFunction(formula, n),
        boxConstraint,
        xStar,
        name + " | Box",
        formula,
        "Box"
    ));

    // ===== Box + Sphere =====
    var sphereConstraint = ConstraintFactory.CreateBoxSpherAroundPoint(
        xStar,
        10,
        10, // радиус сферы (меньше бокса)
        BoundaryMode.Penalty,
        penaltyW
    );

    tests.Add(new TestFunction(
        new FormulaFunction(formula, n),
        sphereConstraint,
        xStar,
        name + " | Box+Sphere",
        formula,
        "Box+Sphere"
    ));
}

/*
var tests = new List<TestFunction>();

int n = 3;
var function1 = new FormulaFunction("x0*x0 + 2*x1 + Sin(x2)", n);
var xStar1 = new double[] {1, 2, 3};

double penaltyW1 = 1000;
double[] min = new double[n];
double[] max = new double[n];

for (int i = 0; i < n; i++)
{
    double left = rnd.NextDouble() * 50;
    double width = 10 + rnd.NextDouble() * 20;
    min[i] = left;
    max[i] = left + width;
}
var const1 = ConstraintFactory.CreateHyperParallelepiped(min, max, BoundaryMode.Penalty, penaltyW1);


tests.Add(new TestFunction(
                            function1,
                            const1,
                            xStar1,
                            $"multy modal F",
                            "x0*x0 + 2*x1 + Sin(x2)",
                            "HyperParallelepiped"
                            ));


var runner = new ExperimentRunner(tests, logger);
runner.RunAll();

*/



 var dims2 = new List<int> { 2, 3, 4, 5, 6, 2, 3, 4, 5, 6 };

var tests1 = ExperimentFactory.GenerateExperiments(rnd, dims2, true, true);
var tests2 = ExperimentFactory.GenerateExperiments(rnd, dims2, false, true);
var tests3 = ExperimentFactory.GenerateExperiments(rnd, dims2, true, false);
var tests4 = ExperimentFactory.GenerateExperiments(rnd, dims2, false, false);
var runner1 = new ExperimentRunner(tests1, logger);
runner1.RunAll();
var runner2 = new ExperimentRunner(tests2, logger);
runner2.RunAll();
var runner3 = new ExperimentRunner(tests3, logger);
runner3.RunAll();
var runner4 = new ExperimentRunner(tests4, logger);
runner4.RunAll();


Console.WriteLine("Эксперименты завершены, все функции сгенерированы и результаты сохранены.");
