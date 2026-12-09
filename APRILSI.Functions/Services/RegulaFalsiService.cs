using System;
using System.Collections.Generic;
using APRILSI.Functions.Entities;

namespace APRILSI.Functions.Services;

public sealed class RegulaFalsiService : IRegulaFalsiService
{
    private readonly IExpressionEvaluator _expressionEvaluator;

    public RegulaFalsiService(IExpressionEvaluator expressionEvaluator)
    {
        _expressionEvaluator = expressionEvaluator ?? throw new ArgumentNullException(nameof(expressionEvaluator));
    }

    public RegulaFalsiResult Calculate(RegulaFalsiInput input)
    {
        if (input is null)
        {
            return CreateErrorResult("Calculation input cannot be null.");
        }

        if (string.IsNullOrWhiteSpace(input.Equation))
        {
            return CreateErrorResult("Please enter an equation f(x).");
        }

        if (!double.IsFinite(input.X0))
        {
            return CreateErrorResult("Initial boundary X₀ must be a finite number.");
        }

        if (!double.IsFinite(input.Xa))
        {
            return CreateErrorResult("Initial boundary Xₐ must be a finite number.");
        }

        if (input.X0 == input.Xa)
        {
            return CreateErrorResult("Initial boundaries X₀ and Xₐ must be different values.");
        }

        if (input.DecimalPlaces < 0 || input.DecimalPlaces > 12)
        {
            return CreateErrorResult("Decimal places must be between 0 and 12.");
        }

        if (!double.IsFinite(input.Tolerance) || input.Tolerance <= 0.0)
        {
            return CreateErrorResult("Absolute error tolerance must be a finite number greater than zero.");
        }

        if (input.MaximumIterations < 1 || input.MaximumIterations > 500)
        {
            return CreateErrorResult("Maximum iterations must be between 1 and 500.");
        }

        Func<double, double> evaluate;
        try
        {
            evaluate = _expressionEvaluator.Parse(input.Equation);
        }
        catch (Exception ex) when (ex is FormatException or ArithmeticException or InvalidOperationException)
        {
            return CreateErrorResult($"Invalid equation: {ex.Message}");
        }

        double initialFX0;
        try
        {
            initialFX0 = evaluate(input.X0);
            if (!double.IsFinite(initialFX0))
            {
                return CreateErrorResult("Evaluating f(X₀) produced a non-finite result.");
            }
        }
        catch (Exception ex) when (ex is ArithmeticException or InvalidOperationException)
        {
            return CreateErrorResult($"Could not evaluate f(X₀): {ex.Message}");
        }

        double initialFXa;
        try
        {
            initialFXa = evaluate(input.Xa);
            if (!double.IsFinite(initialFXa))
            {
                return CreateErrorResult("Evaluating f(Xₐ) produced a non-finite result.");
            }
        }
        catch (Exception ex) when (ex is ArithmeticException or InvalidOperationException)
        {
            return CreateErrorResult($"Could not evaluate f(Xₐ): {ex.Message}");
        }

        if (initialFX0 == 0.0)
        {
            return new RegulaFalsiResult
            {
                Iterations = Array.Empty<RegulaFalsiIteration>(),
                Root = input.X0,
                InitialFX0 = initialFX0,
                InitialFXa = initialFXa,
                HasEvaluatedEndpoints = true,
                HasValidSignChange = true,
                HasConverged = true,
                IsExactRoot = true,
                StopReason = "Exact root found at initial boundary X₀ because f(X₀) = 0."
            };
        }

        if (initialFXa == 0.0)
        {
            return new RegulaFalsiResult
            {
                Iterations = Array.Empty<RegulaFalsiIteration>(),
                Root = input.Xa,
                InitialFX0 = initialFX0,
                InitialFXa = initialFXa,
                HasEvaluatedEndpoints = true,
                HasValidSignChange = true,
                HasConverged = true,
                IsExactRoot = true,
                StopReason = "Exact root found at initial boundary Xₐ because f(Xₐ) = 0."
            };
        }

        // Compare signs directly to avoid overflow when endpoint values are very large.
        if (Math.Sign(initialFX0) == Math.Sign(initialFXa))
        {
            return new RegulaFalsiResult
            {
                Iterations = Array.Empty<RegulaFalsiIteration>(),
                Root = double.NaN,
                InitialFX0 = initialFX0,
                InitialFXa = initialFXa,
                HasEvaluatedEndpoints = true,
                HasValidSignChange = false,
                HasConverged = false,
                IsExactRoot = false,
                StopReason = "Validation failed: no sign change across the selected interval.",
                ErrorMessage = "Invalid interval: f(X₀) and f(Xₐ) have the same sign (f(X₀) × f(Xₐ) > 0). Choose boundaries that bracket a root."
            };
        }

        List<RegulaFalsiIteration> iterations = new(Math.Min(input.MaximumIterations, 64));
        double xn = input.X0;
        double fxn = initialFX0;
        double xa = input.Xa;
        double fxa = initialFXa;
        double latestRoot = xn;

        for (int n = 1; n <= input.MaximumIterations; n++)
        {
            double xDifference = xn - xa;
            double fDifference = fxn - fxa;

            if (fDifference == 0.0 || !double.IsFinite(fDifference))
            {
                return new RegulaFalsiResult
                {
                    Iterations = iterations.AsReadOnly(),
                    Root = latestRoot,
                    InitialFX0 = initialFX0,
                    InitialFXa = initialFXa,
                    HasEvaluatedEndpoints = true,
                    HasValidSignChange = true,
                    HasConverged = false,
                    IsExactRoot = false,
                    StopReason = $"Calculation stopped at iteration {n} because f(xₙ) - f(xₐ) became zero.",
                    ErrorMessage = $"Division by zero detected at iteration {n}: denominator f(xₙ) - f(xₐ) is zero."
                };
            }

            double xNext = xn - fxn * (xDifference / fDifference);
            if (!double.IsFinite(xNext))
            {
                return new RegulaFalsiResult
                {
                    Iterations = iterations.AsReadOnly(),
                    Root = latestRoot,
                    InitialFX0 = initialFX0,
                    InitialFXa = initialFXa,
                    HasEvaluatedEndpoints = true,
                    HasValidSignChange = true,
                    HasConverged = false,
                    IsExactRoot = false,
                    StopReason = $"Calculation stopped at iteration {n} due to a non-finite next approximation.",
                    ErrorMessage = $"Iteration {n} produced a non-finite approximation for xₙ₊₁."
                };
            }

            double fxNext;
            try
            {
                fxNext = evaluate(xNext);
                if (!double.IsFinite(fxNext))
                {
                    return new RegulaFalsiResult
                    {
                        Iterations = iterations.AsReadOnly(),
                        Root = latestRoot,
                        InitialFX0 = initialFX0,
                        InitialFXa = initialFXa,
                        HasEvaluatedEndpoints = true,
                        HasValidSignChange = true,
                        HasConverged = false,
                        IsExactRoot = false,
                        StopReason = $"Calculation stopped at iteration {n} because f(xₙ₊₁) is non-finite.",
                        ErrorMessage = $"Evaluating f(xₙ₊₁) at iteration {n} produced a non-finite value."
                    };
                }
            }
            catch (Exception ex) when (ex is ArithmeticException or InvalidOperationException)
            {
                return new RegulaFalsiResult
                {
                    Iterations = iterations.AsReadOnly(),
                    Root = latestRoot,
                    InitialFX0 = initialFX0,
                    InitialFXa = initialFXa,
                    HasEvaluatedEndpoints = true,
                    HasValidSignChange = true,
                    HasConverged = false,
                    IsExactRoot = false,
                    StopReason = $"Calculation stopped at iteration {n} due to a domain error.",
                    ErrorMessage = $"Could not evaluate f(xₙ₊₁) at iteration {n}: {ex.Message}"
                };
            }

            double absoluteError = Math.Abs(xNext - xn);
            bool isToleranceSatisfied = absoluteError <= input.Tolerance;
            bool isExactRoot = fxNext == 0.0;

            RegulaFalsiIteration iteration = new()
            {
                IterationNumber = n,
                Xn = xn,
                FXn = fxn,
                Xa = xa,
                FXa = fxa,
                XDifference = xDifference,
                FDifference = fDifference,
                XNext = xNext,
                FXNext = fxNext,
                AbsoluteError = absoluteError,
                Tolerance = input.Tolerance,
                IsConverged = isToleranceSatisfied,
                IsExactRoot = isExactRoot,
                Remark = isToleranceSatisfied ? "True" : "False"
            };

            iterations.Add(iteration);
            latestRoot = xNext;

            if (isExactRoot)
            {
                return new RegulaFalsiResult
                {
                    Iterations = iterations.AsReadOnly(),
                    Root = xNext,
                    InitialFX0 = initialFX0,
                    InitialFXa = initialFXa,
                    HasEvaluatedEndpoints = true,
                    HasValidSignChange = true,
                    HasConverged = true,
                    IsExactRoot = true,
                    StopReason = $"Exact root found at iteration {n} because f(xₙ₊₁) = 0."
                };
            }

            if (isToleranceSatisfied)
            {
                return new RegulaFalsiResult
                {
                    Iterations = iterations.AsReadOnly(),
                    Root = xNext,
                    InitialFX0 = initialFX0,
                    InitialFXa = initialFXa,
                    HasEvaluatedEndpoints = true,
                    HasValidSignChange = true,
                    HasConverged = true,
                    IsExactRoot = false,
                    StopReason = $"Stopping tolerance satisfied at iteration {n} (|xₙ₊₁ - xₙ| <= tolerance)."
                };
            }

            if (Math.Sign(fxn) * Math.Sign(fxNext) < 0)
            {
                xa = xNext;
                fxa = fxNext;
            }
            else
            {
                xn = xNext;
                fxn = fxNext;
            }
        }

        return new RegulaFalsiResult
        {
            Iterations = iterations.AsReadOnly(),
            Root = latestRoot,
            InitialFX0 = initialFX0,
            InitialFXa = initialFXa,
            HasEvaluatedEndpoints = true,
            HasValidSignChange = true,
            HasConverged = false,
            IsExactRoot = false,
            StopReason = $"Maximum iteration limit ({input.MaximumIterations}) reached before satisfying the absolute error tolerance."
        };
    }

    private static RegulaFalsiResult CreateErrorResult(string errorMessage)
    {
        return new RegulaFalsiResult
        {
            Iterations = Array.Empty<RegulaFalsiIteration>(),
            Root = double.NaN,
            InitialFX0 = double.NaN,
            InitialFXa = double.NaN,
            HasEvaluatedEndpoints = false,
            HasValidSignChange = false,
            HasConverged = false,
            IsExactRoot = false,
            StopReason = "Validation failed.",
            ErrorMessage = errorMessage
        };
    }
}