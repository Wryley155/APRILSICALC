namespace APRILSI.Functions.Entities;

public sealed class RegulaFalsiIteration
{
    public int IterationNumber { get; init; }

    public double Xn { get; init; }

    public double FXn { get; init; }

    public double Xa { get; init; }

    public double FXa { get; init; }

    public double XDifference { get; init; }

    public double FDifference { get; init; }

    public double XNext { get; init; }

    public double FXNext { get; init; }

    public double AbsoluteError { get; init; }

    public double Tolerance { get; init; }

    public bool IsConverged { get; init; }

    public bool IsExactRoot { get; init; }

    public string Remark { get; init; } = "False";
}