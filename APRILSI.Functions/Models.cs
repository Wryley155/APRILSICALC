namespace APRILSI.Functions
{
    public class SolverParameters
    {
        public string FunctionExpression { get; set; } = string.Empty;
        public double X0 { get; set; }
        public double XA { get; set; }
        public double ErrorTolerance { get; set; } = 0.0001;
        public int IterationLimit { get; set; } = 100;
        public int Precision { get; set; } = 6;
    }

    public class StepRecord
    {
        public int StepIndex { get; set; }
        public double Xn { get; set; }
        public double FXn { get; set; }
        public double DeltaX { get; set; }          // x_n - x_A
        public double DeltaF { get; set; }          // f(x_n) - f(x_A)
        public double NextX { get; set; }           // x_(n+1)
        public double ErrorMagnitude { get; set; }  // |x_(n+1) - x_n|
        public string Remarks { get; set; } = "False";
    }

    public class CalculationReport
    {
        public int SessionId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public SolverParameters Parameters { get; set; } = new();

        public double InitialFX0 { get; set; }
        public double InitialFXA { get; set; }

        public bool IsValid { get; set; }
        public bool TargetAchieved { get; set; }
        public string StatusNote { get; set; } = string.Empty;

        public double EstimatedRoot { get; set; }
        public double RootFunctionValue { get; set; }
        public double FinalError { get; set; }
        public int StepsExecuted { get; set; }

        public List<StepRecord> Steps { get; set; } = [];
        public string DetailedLog { get; set; } = string.Empty;
    }
}