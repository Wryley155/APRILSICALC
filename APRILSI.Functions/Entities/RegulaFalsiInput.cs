namespace APRILSI.Functions.Entities;

public sealed class RegulaFalsiInput
{
    public string Equation { get; init; } = string.Empty;

    public double X0 { get; init; }

    public double Xa { get; init; }

    public int DecimalPlaces { get; init; } = 6;

    public double Tolerance { get; init; } = 0.000001;

    public int MaximumIterations { get; init; } = 50;
}