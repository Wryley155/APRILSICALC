using System.Text;

namespace APRILSI.Functions
{
    public class FalsePositionEngine
    {
        public CalculationReport Execute(SolverParameters parameters)
        {
            if (parameters == null)
            {
                return new CalculationReport
                {
                    IsValid = false,
                    StatusNote = "Parameters cannot be null."
                };
            }

            int decimals = Math.Clamp(parameters.Precision, 2, 10);
            string fmt = $"F{decimals}";

            var report = new CalculationReport
            {
                Parameters = new SolverParameters
                {
                    FunctionExpression = parameters.FunctionExpression.Trim(),
                    X0 = parameters.X0,
                    XA = parameters.XA,
                    ErrorTolerance = parameters.ErrorTolerance,
                    IterationLimit = parameters.IterationLimit,
                    Precision = decimals
                }
            };

            string expr = EquationEvaluator.NormalizeEquation(parameters.FunctionExpression);
            if (string.IsNullOrWhiteSpace(expr))
            {
                report.IsValid = false;
                report.StatusNote = "Please provide a valid function f(x).";
                return report;
            }

            if (parameters.ErrorTolerance <= 0)
            {
                report.IsValid = false;
                report.StatusNote = "Absolute error tolerance must be greater than zero.";
                return report;
            }

            if (parameters.IterationLimit <= 0)
            {
                report.IsValid = false;
                report.StatusNote = "Max iterations must be at least 1.";
                return report;
            }

            if (Math.Abs(parameters.X0 - parameters.XA) < 1e-15)
            {
                report.IsValid = false;
                report.StatusNote = "X_0 and X_A must be distinct numbers.";
                return report;
            }

            double fx0, fxAInitial;
            try
            {
                fx0 = EquationEvaluator.Evaluate(expr, parameters.X0);
                fxAInitial = EquationEvaluator.Evaluate(expr, parameters.XA);
            }
            catch (Exception ex)
            {
                report.IsValid = false;
                report.StatusNote = $"Evaluation Error: {ex.Message}";
                return report;
            }

            report.InitialFX0 = Round(fx0, decimals);
            report.InitialFXA = Round(fxAInitial, decimals);

            var log = new StringBuilder();
            log.AppendLine($"FUNCTION       : f(x) = {expr}");
            log.AppendLine($"INTERVAL       : X_0 = {parameters.X0.ToString(fmt)}, X_A = {parameters.XA.ToString(fmt)}");
            log.AppendLine($"TARGET ERROR   : <= {parameters.ErrorTolerance}");
            log.AppendLine($"INITIAL VALUES : f(X_0) = {fx0.ToString(fmt)}, f(X_A) = {fxAInitial.ToString(fmt)}");
            log.AppendLine(new string('=', 74));

            if (Math.Abs(fx0) < 1e-12)
            {
                report.IsValid = true;
                report.TargetAchieved = true;
                report.EstimatedRoot = Round(parameters.X0, decimals);
                report.RootFunctionValue = Round(fx0, decimals);
                report.FinalError = 0;
                report.StepsExecuted = 1;
                report.Steps.Add(new StepRecord
                {
                    StepIndex = 0,
                    Xn = Round(parameters.X0, decimals),
                    FXn = Round(fx0, decimals),
                    DeltaX = Round(parameters.X0 - parameters.XA, decimals),
                    DeltaF = Round(fx0 - fxAInitial, decimals),
                    NextX = Round(parameters.X0, decimals),
                    ErrorMagnitude = 0,
                    Remarks = "True"
                });
                report.StatusNote = $"Exact root found at X_0 = {report.EstimatedRoot.ToString(fmt)}.";
                log.AppendLine(report.StatusNote);
                report.DetailedLog = log.ToString();
                return report;
            }

            if (Math.Abs(fxAInitial) < 1e-12)
            {
                report.IsValid = true;
                report.TargetAchieved = true;
                report.EstimatedRoot = Round(parameters.XA, decimals);
                report.RootFunctionValue = Round(fxAInitial, decimals);
                report.FinalError = 0;
                report.StepsExecuted = 1;
                report.Steps.Add(new StepRecord
                {
                    StepIndex = 0,
                    Xn = Round(parameters.XA, decimals),
                    FXn = Round(fxAInitial, decimals),
                    DeltaX = 0,
                    DeltaF = 0,
                    NextX = Round(parameters.XA, decimals),
                    ErrorMagnitude = 0,
                    Remarks = "True"
                });
                report.StatusNote = $"Exact root found at X_A = {report.EstimatedRoot.ToString(fmt)}.";
                log.AppendLine(report.StatusNote);
                report.DetailedLog = log.ToString();
                return report;
            }

            if (fx0 * fxAInitial > 0)
            {
                report.IsValid = false;
                report.TargetAchieved = false;
                report.StatusNote = $"No sign change on [X_0, X_A]: f(X_0) = {fx0.ToString(fmt)} and f(X_A) = {fxAInitial.ToString(fmt)} have the same sign.";
                return report;
            }

            double xn = parameters.X0;
            double fxn = fx0;
            double xA = parameters.XA;
            double fxA = fxAInitial;

            double latestRoot = xn;
            double latestF = fxn;
            double latestError = double.MaxValue;
            bool converged = false;

            for (int n = 0; n < parameters.IterationLimit; n++)
            {
                double deltaX = xn - xA;
                double deltaF = fxn - fxA;

                if (Math.Abs(deltaF) < 1e-15)
                {
                    report.IsValid = false;
                    report.StatusNote = $"Stopped at n = {n}: division by zero (f(x_n) - f(x_A) = 0).";
                    return report;
                }

                double xNext = xn - (fxn * deltaX) / deltaF;

                double fxNext;
                try
                {
                    fxNext = EquationEvaluator.Evaluate(expr, xNext);
                }
                catch (Exception ex)
                {
                    report.IsValid = false;
                    report.StatusNote = $"Math error at n = {n}: {ex.Message}";
                    return report;
                }

                double absError = Math.Abs(xNext - xn);
                bool achieved = absError <= parameters.ErrorTolerance || Math.Abs(fxNext) < 1e-12;
                string remark = achieved ? "True" : "False";

                report.Steps.Add(new StepRecord
                {
                    StepIndex = n,
                    Xn = Round(xn, decimals),
                    FXn = Round(fxn, decimals),
                    DeltaX = Round(deltaX, decimals),
                    DeltaF = Round(deltaF, decimals),
                    NextX = Round(xNext, decimals),
                    ErrorMagnitude = Round(absError, decimals),
                    Remarks = remark
                });

                log.AppendLine($"STEP n = {n}:");
                log.AppendLine($"  x_n           = {xn.ToString(fmt)}   |   x_A           = {xA.ToString(fmt)}");
                log.AppendLine($"  f(x_n)        = {fxn.ToString(fmt)}   |   f(x_A)        = {fxA.ToString(fmt)}");
                log.AppendLine($"  x_n - x_A     = {deltaX.ToString(fmt)}   |   f(x_n)-f(x_A) = {deltaF.ToString(fmt)}");
                log.AppendLine($"  x_(n+1)       = {xn.ToString(fmt)} - ({fxn.ToString(fmt)} * {deltaX.ToString(fmt)}) / ({deltaF.ToString(fmt)}) = {xNext.ToString(fmt)}");
                log.AppendLine($"  f(x_(n+1))    = {fxNext.ToString(fmt)}");
                log.AppendLine($"  |x_(n+1)-x_n| = {absError.ToString(fmt)}   -->   Remarks: {remark}");
                log.AppendLine();

                latestRoot = xNext;
                latestF = fxNext;
                latestError = absError;

                if (achieved)
                {
                    converged = true;
                    report.StepsExecuted = n + 1;
                    break;
                }

                if (fxNext * fxA < 0)
                {
                    xn = xNext;
                    fxn = fxNext;
                }
                else
                {
                    xA = xn;
                    fxA = fxn;
                    xn = xNext;
                    fxn = fxNext;
                }
            }

            report.IsValid = true;
            report.TargetAchieved = converged;
            report.EstimatedRoot = Round(latestRoot, decimals);
            report.RootFunctionValue = Round(latestF, decimals);
            report.FinalError = Round(latestError, decimals);

            if (converged)
            {
                report.StatusNote = $"Root converged to {report.EstimatedRoot.ToString(fmt)} in {report.StepsExecuted} step(s).";
            }
            else
            {
                report.StepsExecuted = parameters.IterationLimit;
                report.StatusNote = $"Reached iteration limit ({parameters.IterationLimit}). Best root: {report.EstimatedRoot.ToString(fmt)}.";
            }

            log.AppendLine(new string('=', 74));
            log.AppendLine($"FINAL APPROXIMATE ROOT ({decimals} decimals): {report.EstimatedRoot.ToString(fmt)}");
            report.DetailedLog = log.ToString();

            return report;
        }

        private static double Round(double value, int decimals)
        {
            return Math.Round(value, decimals, MidpointRounding.AwayFromZero);
        }
    }
}