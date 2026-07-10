using NELDER;
using Npgsql;


namespace DiplomLib
{
 
    public class ExperimentLogger
    {
        private readonly string _connectionString;

        public ExperimentLogger(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Log(ExperimentResult r)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            string query = @"
        INSERT INTO experiment_results_new
        (function_name, formula, dimension,
         x_star, x_found,
         constraint_type,
         iterations, function_evaluations,
         argument_error, function_error,
         boundary_violations,
         execution_time)

        VALUES
        (@FunctionName, @Formula, @Dimension,
         @XStar, @XFound,
         @ConstraintType,
         @Iterations, @FunctionEvaluations,
         @ArgumentError, @FunctionError,
         @BoundaryViolations,
         @ExecutionTime)";

            using var cmd = new NpgsqlCommand(query, connection);

            // значения функции
            double foundValue =
                r.TestFunction.Function.Evaluate(r.FoundMinimum);

            double trueValue =
                r.TestFunction.Function.Evaluate(r.TestFunction.TrueMinimum);

            // параметры
            cmd.Parameters.AddWithValue("FunctionName", r.TestFunction.Description);
            cmd.Parameters.AddWithValue("Formula", r.TestFunction.Formula);
            cmd.Parameters.AddWithValue("Dimension", r.TestFunction.Dimension);

            cmd.Parameters.AddWithValue("XStar", r.TestFunction.TrueMinimum);
            cmd.Parameters.AddWithValue("XFound", r.FoundMinimum);

            cmd.Parameters.AddWithValue("ConstraintType", r.TestFunction.ConstraintType);

            cmd.Parameters.AddWithValue("Iterations", r.Trace.Iterations);
            cmd.Parameters.AddWithValue("FunctionEvaluations", r.Trace.FunctionCalls);

            cmd.Parameters.AddWithValue("ArgumentError", r.ArgumentError);
            cmd.Parameters.AddWithValue("FunctionError", r.FunctionError);

            cmd.Parameters.AddWithValue("BoundaryViolations", r.Trace.BoundaryViolations);

            cmd.Parameters.AddWithValue("ExecutionTime", r.ExecutionTime);

            cmd.ExecuteNonQuery();
        }
    }
}
