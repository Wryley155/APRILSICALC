using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using APRILSI.Commands;
using APRILSI.Converters;
using APRILSI.Functions.Entities;
using APRILSI.Functions.Services;

namespace APRILSI.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private const string DefaultEquation = "x^3 - x - 2";
    private const string DefaultX0 = "1";
    private const string DefaultXa = "2";
    private const int DefaultDecimalPlaces = 6;
    private const string DefaultTolerance = "0.000001";
    private const string DefaultMaximumIterations = "50";

    private readonly IRegulaFalsiService _regulaFalsiService;

    private string _equation = DefaultEquation;
    private string _x0 = DefaultX0;
    private string _xa = DefaultXa;
    private int _decimalPlaces = DefaultDecimalPlaces;
    private string _tolerance = DefaultTolerance;
    private string _maximumIterations = DefaultMaximumIterations;

    private double? _approximateRoot;
    private double? _initialFX0;
    private double? _initialFXa;
    private bool _hasResult;
    private bool _hasError;
    private string _errorMessage = string.Empty;
    private bool _hasConverged;
    private bool _isExactRoot;
    private bool _hasSignChangeInfo;
    private bool _hasValidSignChange;
    private string _resultStatus = string.Empty;
    private string _stopReason = string.Empty;
    private int _iterationCount;

    public MainViewModel()
        : this(new RegulaFalsiService(new ExpressionEvaluator()))
    {
    }

    public MainViewModel(IRegulaFalsiService regulaFalsiService)
    {
        _regulaFalsiService = regulaFalsiService ?? throw new ArgumentNullException(nameof(regulaFalsiService));
        Iterations = new ObservableCollection<RegulaFalsiIteration>();
        DecimalPlaceOptions = Enumerable.Range(0, 13).ToArray();

        CalculateCommand = new RelayCommand(ExecuteCalculate);
        ResetCommand = new RelayCommand(ExecuteReset);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public IReadOnlyList<int> DecimalPlaceOptions { get; }

    public ObservableCollection<RegulaFalsiIteration> Iterations { get; }

    public ICommand CalculateCommand { get; }

    public ICommand ResetCommand { get; }

    public string Equation
    {
        get => _equation;
        set => SetProperty(ref _equation, value);
    }

    public string X0
    {
        get => _x0;
        set => SetProperty(ref _x0, value);
    }

    public string Xa
    {
        get => _xa;
        set => SetProperty(ref _xa, value);
    }

    public int DecimalPlaces
    {
        get => _decimalPlaces;
        set
        {
            int clamped = Math.Clamp(value, 0, 12);
            if (SetProperty(ref _decimalPlaces, clamped))
            {
                RaiseFormattedPropertiesChanged();
            }
        }
    }

    public string Tolerance
    {
        get => _tolerance;
        set => SetProperty(ref _tolerance, value);
    }

    public string MaximumIterations
    {
        get => _maximumIterations;
        set => SetProperty(ref _maximumIterations, value);
    }

    public double? ApproximateRoot
    {
        get => _approximateRoot;
        private set
        {
            if (SetProperty(ref _approximateRoot, value))
            {
                OnPropertyChanged(nameof(FormattedApproximateRoot));
            }
        }
    }

    public string FormattedApproximateRoot =>
        ApproximateRoot.HasValue && double.IsFinite(ApproximateRoot.Value)
            ? DecimalFormatConverter.FormatNumber(ApproximateRoot.Value, DecimalPlaces)
            : "—";

    public double? InitialFX0
    {
        get => _initialFX0;
        private set
        {
            if (SetProperty(ref _initialFX0, value))
            {
                OnPropertyChanged(nameof(FormattedInitialFX0));
                OnPropertyChanged(nameof(FormattedInitialProduct));
                OnPropertyChanged(nameof(SignChangeConditionExpression));
            }
        }
    }

    public double? InitialFXa
    {
        get => _initialFXa;
        private set
        {
            if (SetProperty(ref _initialFXa, value))
            {
                OnPropertyChanged(nameof(FormattedInitialFXa));
                OnPropertyChanged(nameof(FormattedInitialProduct));
                OnPropertyChanged(nameof(SignChangeConditionExpression));
            }
        }
    }

    public string FormattedInitialFX0 =>
        InitialFX0.HasValue && double.IsFinite(InitialFX0.Value)
            ? DecimalFormatConverter.FormatNumber(InitialFX0.Value, DecimalPlaces)
            : "—";

    public string FormattedInitialFXa =>
        InitialFXa.HasValue && double.IsFinite(InitialFXa.Value)
            ? DecimalFormatConverter.FormatNumber(InitialFXa.Value, DecimalPlaces)
            : "—";

    public string FormattedInitialProduct
    {
        get
        {
            if (!InitialFX0.HasValue || !InitialFXa.HasValue)
            {
                return "—";
            }

            double product = InitialFX0.Value * InitialFXa.Value;
            return double.IsFinite(product)
                ? DecimalFormatConverter.FormatNumber(product, DecimalPlaces)
                : "Overflow";
        }
    }

    public string SignChangeConditionExpression
    {
        get
        {
            if (!HasSignChangeInfo || !InitialFX0.HasValue || !InitialFXa.HasValue)
            {
                return string.Empty;
            }

            string relation = HasValidSignChange ? "<= 0" : "> 0";
            return $"f(X₀) × f(Xₐ) = {FormattedInitialProduct} {relation}";
        }
    }

    public string SignChangeExplanation =>
        !HasSignChangeInfo
            ? string.Empty
            : HasValidSignChange
                ? "Sign change confirmed: the interval [X₀, Xₐ] brackets a real root."
                : "No sign change detected: f(X₀) and f(Xₐ) share the same sign, so this interval does not guarantee a bracketed root.";

    public bool HasResult
    {
        get => _hasResult;
        private set => SetProperty(ref _hasResult, value);
    }

    public bool HasError
    {
        get => _hasError;
        private set => SetProperty(ref _hasError, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public bool HasConverged
    {
        get => _hasConverged;
        private set => SetProperty(ref _hasConverged, value);
    }

    public bool IsExactRoot
    {
        get => _isExactRoot;
        private set => SetProperty(ref _isExactRoot, value);
    }

    public bool HasSignChangeInfo
    {
        get => _hasSignChangeInfo;
        private set
        {
            if (SetProperty(ref _hasSignChangeInfo, value))
            {
                OnPropertyChanged(nameof(SignChangeConditionExpression));
                OnPropertyChanged(nameof(SignChangeExplanation));
            }
        }
    }

    public bool HasValidSignChange
    {
        get => _hasValidSignChange;
        private set
        {
            if (SetProperty(ref _hasValidSignChange, value))
            {
                OnPropertyChanged(nameof(SignChangeConditionExpression));
                OnPropertyChanged(nameof(SignChangeExplanation));
            }
        }
    }

    public string ResultStatus
    {
        get => _resultStatus;
        private set => SetProperty(ref _resultStatus, value);
    }

    public string StopReason
    {
        get => _stopReason;
        private set => SetProperty(ref _stopReason, value);
    }

    public int IterationCount
    {
        get => _iterationCount;
        private set
        {
            if (SetProperty(ref _iterationCount, value))
            {
                OnPropertyChanged(nameof(HasIterations));
            }
        }
    }

    public bool HasIterations => IterationCount > 0;

    public string PrecisionLabel => $"{DecimalPlaces} {(DecimalPlaces == 1 ? "decimal place" : "decimal places")}";

    private void ExecuteCalculate()
    {
        try
        {
            ClearOutputState();

            if (string.IsNullOrWhiteSpace(Equation))
            {
                SetValidationError("Please enter a valid equation f(x) before calculating.");
                return;
            }

            if (!TryParseFiniteDouble(X0, out double parsedX0))
            {
                SetValidationError("Initial boundary X₀ must be a valid finite number.");
                return;
            }

            if (!TryParseFiniteDouble(Xa, out double parsedXa))
            {
                SetValidationError("Initial boundary Xₐ must be a valid finite number.");
                return;
            }

            if (!TryParseFiniteDouble(Tolerance, out double parsedTolerance) || parsedTolerance <= 0.0)
            {
                SetValidationError("Absolute error tolerance must be a finite number greater than zero (e.g., 0.000001 or 1e-6).");
                return;
            }

            if (!int.TryParse(MaximumIterations?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedMaxIterations) ||
                parsedMaxIterations < 1 || parsedMaxIterations > 500)
            {
                SetValidationError("Maximum iterations must be a whole number between 1 and 500.");
                return;
            }

            if (DecimalPlaces < 0 || DecimalPlaces > 12)
            {
                SetValidationError("Decimal places must be between 0 and 12.");
                return;
            }

            RegulaFalsiInput input = new()
            {
                Equation = Equation.Trim(),
                X0 = parsedX0,
                Xa = parsedXa,
                DecimalPlaces = DecimalPlaces,
                Tolerance = parsedTolerance,
                MaximumIterations = parsedMaxIterations
            };

            RegulaFalsiResult result = _regulaFalsiService.Calculate(input);
            ApplyCalculationResult(result);
        }
        catch (Exception ex)
        {
            SetValidationError($"Unable to complete the calculation: {ex.Message}");
        }
    }

    private void ExecuteReset()
    {
        Equation = DefaultEquation;
        X0 = DefaultX0;
        Xa = DefaultXa;
        DecimalPlaces = DefaultDecimalPlaces;
        Tolerance = DefaultTolerance;
        MaximumIterations = DefaultMaximumIterations;

        ClearOutputState();
    }

    private void ApplyCalculationResult(RegulaFalsiResult result)
    {
        Iterations.Clear();
        foreach (RegulaFalsiIteration iteration in result.Iterations)
        {
            Iterations.Add(iteration);
        }

        IterationCount = Iterations.Count;

        if (result.HasEvaluatedEndpoints)
        {
            InitialFX0 = result.InitialFX0;
            InitialFXa = result.InitialFXa;
            HasValidSignChange = result.HasValidSignChange;
            HasSignChangeInfo = true;
        }
        else
        {
            InitialFX0 = null;
            InitialFXa = null;
            HasValidSignChange = false;
            HasSignChangeInfo = false;
        }

        if (!result.IsSuccess)
        {
            HasError = true;
            ErrorMessage = result.ErrorMessage ?? "An unexpected validation error occurred.";
            StopReason = result.StopReason;
            HasConverged = false;
            IsExactRoot = false;
            HasResult = false;
            ApproximateRoot = null;
            ResultStatus = string.Empty;
            return;
        }

        HasError = false;
        ErrorMessage = string.Empty;
        ApproximateRoot = result.Root;
        HasConverged = result.HasConverged;
        IsExactRoot = result.IsExactRoot;
        StopReason = result.StopReason;

        if (result.IsExactRoot)
        {
            ResultStatus = "Exact Root Found";
        }
        else if (result.HasConverged)
        {
            ResultStatus = "Converged";
        }
        else
        {
            ResultStatus = "Maximum Iteration Limit Reached";
        }

        HasResult = true;
    }

    private void ClearOutputState()
    {
        Iterations.Clear();
        IterationCount = 0;
        ApproximateRoot = null;
        InitialFX0 = null;
        InitialFXa = null;
        HasResult = false;
        HasError = false;
        ErrorMessage = string.Empty;
        HasConverged = false;
        IsExactRoot = false;
        HasSignChangeInfo = false;
        HasValidSignChange = false;
        ResultStatus = string.Empty;
        StopReason = string.Empty;
    }

    private void SetValidationError(string message)
    {
        HasError = true;
        ErrorMessage = message;
        HasResult = false;
    }

    private void RaiseFormattedPropertiesChanged()
    {
        OnPropertyChanged(nameof(FormattedApproximateRoot));
        OnPropertyChanged(nameof(FormattedInitialFX0));
        OnPropertyChanged(nameof(FormattedInitialFXa));
        OnPropertyChanged(nameof(FormattedInitialProduct));
        OnPropertyChanged(nameof(SignChangeConditionExpression));
        OnPropertyChanged(nameof(PrecisionLabel));
    }

    private static bool TryParseFiniteDouble(string? text, out double value)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            value = double.NaN;
            return false;
        }

        return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value) &&
               double.IsFinite(value);
    }

    private bool SetProperty<T>(ref T field, T newValue, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, newValue))
        {
            return false;
        }

        field = newValue;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}