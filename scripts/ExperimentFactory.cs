
using DiplomLib;

namespace NELDER
{
    public static class ExperimentFactory
    {
            
        public static List<TestFunction> GenerateExperiments(Random rnd, List<int> dims, bool monoExt = true, bool Heperparalelepiped = true, BoundaryMode BMode = BoundaryMode.Penalty, double penaltyW = 1000)
        {
            var tests = new List<TestFunction>();

           

            int half = dims.Count / 2;

            for (int idx = 0; idx < dims.Count; idx++)
            {
                int n = dims[idx];

                double[] min = new double[n];
                double[] max = new double[n];
                for (int i = 0; i < n; i++)
                {
                    double left = rnd.NextDouble() * 50;
                    double width = 10 + rnd.NextDouble() * 20;
                    min[i] = left;
                    max[i] = left + width;
                }

                var constrainght = new ConstraintSet(n);
                if (Heperparalelepiped)
                {
                     constrainght = ConstraintFactory.CreateHyperParallelepiped(min, max, BoundaryMode.Penalty, penaltyW);
                }
                else
                {
                     constrainght = ConstraintFactory.CreateBoxWithSphericalCap(min, max, Math.Abs(min[n - 1] - max[n - 1]) * 2, BMode, penaltyW);
                }

                // ---------- Одноэкстремальные ----------
                if (monoExt)
                {
                    if (idx < half)
                    {
                        var (Q, xStar) =
                            QFactory.CreateInsideMinimum(
                                n, constrainght, rnd,
                                $"Function_{idx + 1}_inside.txt");
                        if (Heperparalelepiped)
                        {
                            tests.Add(new TestFunction(
                            Q,
                            constrainght,
                            xStar,
                            $"Unimodal inside of Hyperparalelepiped",
                             "Q",
                            "Hyperparalelepiped"
                        ));
                        }
                        else
                        {
                            tests.Add(new TestFunction(
                            Q,
                            constrainght,
                            xStar,
                            $"Unimodal inside of Hyperpsurface",
                             "Q",
                            "Hyperpsurface"
                            ));
                        }

                        
                    }
                    else
                    {
                        var (Q, xStar) =
                            QFactory.CreateBoundaryMinimum(
                                n, constrainght, rnd,
                                $"Function_{idx + 1}_boundary.txt");

                        if (Heperparalelepiped)
                        {
                            tests.Add(new TestFunction(
                            Q,
                            constrainght,
                            xStar,
                            $"Unimodal boundary on Hyperparalelepiped",
                             "Q",
                            "Hyperparalelepiped"
                        ));
                        }
                        else
                        {
                            tests.Add(new TestFunction(
                            Q,
                            constrainght,
                            xStar,
                            $"Unimodal boundary on Hyperpsurface",
                             "Q",
                            "Hyperpsurface"
                            ));
                        }
                    }
                }
                else
                {

                    // ---------- МНОГОЭКСТРЕМАЛЬНЫЕ ----------
                    if (idx < half)
                    {
                        var (f, xStar) =
                            MultimodalFactory.CreateInsideMinimum(
                                n, min, max, rnd,
                                $"Multimodal_{idx + 1}_inside.txt");

                        
                        if (Heperparalelepiped)
                        {
                            tests.Add(new TestFunction(
                            f,
                            constrainght,
                            xStar,
                            $"Multimodal inside of Hyperparalelepiped",
                             "Q",
                            "Hyperparalelepiped"
                        ));
                        }
                        else
                        {
                            tests.Add(new TestFunction(
                            f,
                            constrainght,
                            xStar,
                            $"Multimodal inside of Hyperpsurface",
                            "Q",
                            "Hyperpsurface"
                            ));
                        }
                    }
                    else
                    {
                        var (f, xStar) =
                            MultimodalFactory.CreateBoundaryMinimum(
                                n, min, max, rnd,
                                $"Multimodal_{idx + 1}_boundary.txt");

                       
                        if (Heperparalelepiped)
                        {
                            tests.Add(new TestFunction(
                            f,
                            constrainght,
                            xStar,
                            $"Multimodal boundary on Hyperparalelepiped",
                            "Q",
                            "Hyperparalelepiped"
                        ));
                        }
                        else
                        {
                            tests.Add(new TestFunction(
                            f,
                            constrainght,
                            xStar,
                            $"Multimodal boundary on Hyperpsurface",
                            "Q",
                            "Hyperpsurface"
                            ));
                        }
                    }
                }
            }

            return tests;
        }

        private static void SaveHyperParallelepiped(QFunction Q, double[] min, double[] max, double[] xStar, string desc, string file)
        {
            using var w = new StreamWriter(file);

            w.WriteLine($"# Description: {desc}");
            w.WriteLine($"# Dimension: {xStar.Length}");

            w.WriteLine("\nGiperparallelepiped (min, max):");
            for (int i = 0; i < min.Length; i++)
                w.WriteLine($"{min[i]:F6}, {max[i]:F6}");

            w.WriteLine("\nTrue minimum xStar:");
            w.WriteLine(string.Join(", ", xStar));

            int n = xStar.Length;
            w.WriteLine("\nA =");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    w.Write($"{Q.AOut[i, j]:F6} ");
                w.WriteLine();
            }

            w.WriteLine("\nB =");
            for (int i = 0; i < n; i++)
                w.WriteLine($"{Q.BOut[i]:F6}");
        }
    }

}