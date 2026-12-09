using System;

namespace APRILSI.Functions.Services;

public interface IExpressionEvaluator
{
    Func<double, double> Parse(string expression);

    double Evaluate(string expression, double x);
}