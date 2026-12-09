using System;
using System.Collections.Generic;

namespace APRILSI.Functions.Entities;

public sealed class RegulaFalsiResult
{
    public IReadOnlyList<RegulaFalsiIteration> Iterations { get; init; } = Array.Empty<RegulaFalsiIteration>();

    public double Root { get; init; }

    public double InitialFX0 { get; init; }

    public double InitialFXa { get; init; }

    public bool HasEvaluatedEndpoints { get; init; }

    public bool HasValidSignChange { get; init; }

    public bool HasConverged { get; init; }

    public bool IsExactRoot { get; init; }

    public string StopReason { get; init; } = string.Empty;

    public string? ErrorMessage { get; init; }

    public bool IsSuccess => string.IsNullOrWhiteSpace(ErrorMessage);
}