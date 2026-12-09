using System;
using System.Collections.Generic;
using System.Globalization;

namespace APRILSI.Functions.Services;

public sealed class ExpressionEvaluator : IExpressionEvaluator
{
    private static readonly HashSet<string> SupportedFunctions = new(StringComparer.OrdinalIgnoreCase)
    {
        "sin",
        "cos",
        "tan",
        "asin",
        "acos",
        "atan",
        "sqrt",
        "abs",
        "exp",
        "ln",
        "log",
        "log10",
        "pow"
    };

    private static readonly HashSet<string> SupportedSymbols = new(StringComparer.OrdinalIgnoreCase)
    {
        "x",
        "pi",
        "e"
    };

    public Func<double, double> Parse(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            throw new FormatException("Equation cannot be empty.");
        }

        List<Token> rawTokens = Tokenize(expression);
        List<Token> tokens = InsertImplicitMultiplication(rawTokens);
        Parser parser = new(tokens);
        ExprNode root = parser.ParseExpression();

        return x =>
        {
            if (!double.IsFinite(x))
            {
                throw new ArithmeticException("Cannot evaluate expression at a non-finite value of x.");
            }

            double result = root.Evaluate(x);
            if (!double.IsFinite(result))
            {
                throw new ArithmeticException("Expression evaluation produced a non-finite result (NaN or Infinity).");
            }

            return result;
        };
    }

    public double Evaluate(string expression, double x)
    {
        Func<double, double> compiled = Parse(expression);
        return compiled(x);
    }

    private static List<Token> Tokenize(string input)
    {
        List<Token> tokens = new();
        int i = 0;

        while (i < input.Length)
        {
            char c = input[i];

            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            if (char.IsDigit(c) || c == '.')
            {
                tokens.Add(ReadNumber(input, ref i));
                continue;
            }

            if (char.IsLetter(c) || c == '_')
            {
                tokens.Add(ReadIdentifier(input, ref i));
                continue;
            }

            switch (c)
            {
                case '+':
                    tokens.Add(new Token(TokenType.Plus, "+", i));
                    i++;
                    break;
                case '-':
                    tokens.Add(new Token(TokenType.Minus, "-", i));
                    i++;
                    break;
                case '*':
                    tokens.Add(new Token(TokenType.Multiply, "*", i));
                    i++;
                    break;
                case '/':
                    tokens.Add(new Token(TokenType.Divide, "/", i));
                    i++;
                    break;
                case '^':
                    tokens.Add(new Token(TokenType.Power, "^", i));
                    i++;
                    break;
                case '(':
                    tokens.Add(new Token(TokenType.LeftParen, "(", i));
                    i++;
                    break;
                case ')':
                    tokens.Add(new Token(TokenType.RightParen, ")", i));
                    i++;
                    break;
                case ',':
                    tokens.Add(new Token(TokenType.Comma, ",", i));
                    i++;
                    break;
                default:
                    throw new FormatException($"Invalid character '{c}' at position {i + 1}.");
            }
        }

        tokens.Add(new Token(TokenType.EndOfInput, string.Empty, input.Length));
        return tokens;
    }

    private static Token ReadNumber(string input, ref int index)
    {
        int start = index;
        bool hasDecimalPoint = false;
        bool hasDigits = false;

        while (index < input.Length)
        {
            char c = input[index];
            if (char.IsDigit(c))
            {
                hasDigits = true;
                index++;
            }
            else if (c == '.')
            {
                if (hasDecimalPoint)
                {
                    throw new FormatException($"Invalid numeric literal with multiple decimal points at position {index + 1}.");
                }

                hasDecimalPoint = true;
                index++;
            }
            else
            {
                break;
            }
        }

        if (!hasDigits)
        {
            throw new FormatException($"Invalid standalone decimal point at position {start + 1}.");
        }

        if (index < input.Length && (input[index] == 'e' || input[index] == 'E'))
        {
            int exponentStart = index;
            int probe = index + 1;

            if (probe < input.Length && (input[probe] == '+' || input[probe] == '-'))
            {
                probe++;
            }

            if (probe < input.Length && char.IsDigit(input[probe]))
            {
                index = probe;
                while (index < input.Length && char.IsDigit(input[index]))
                {
                    index++;
                }

                if (index < input.Length && input[index] == '.')
                {
                    throw new FormatException($"Invalid decimal point inside scientific notation exponent at position {index + 1}.");
                }
            }
            else
            {
                // Keep 'e' available as Euler's constant for implicit multiplication (e.g., 2e or 2exp(x)).
                index = exponentStart;
            }
        }

        string text = input[start..index];
        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) || !double.IsFinite(value))
        {
            throw new FormatException($"Invalid numeric value '{text}' at position {start + 1}.");
        }

        return new Token(TokenType.Number, text, start, value);
    }

    private static Token ReadIdentifier(string input, ref int index)
    {
        int start = index;
        while (index < input.Length && (char.IsLetterOrDigit(input[index]) || input[index] == '_'))
        {
            index++;
        }

        string text = input[start..index];
        return new Token(TokenType.Identifier, text, start);
    }

    private static List<Token> InsertImplicitMultiplication(List<Token> rawTokens)
    {
        List<Token> result = new(rawTokens.Count + 4);

        for (int i = 0; i < rawTokens.Count; i++)
        {
            Token current = rawTokens[i];
            if (result.Count > 0 && current.Type != TokenType.EndOfInput)
            {
                Token previous = result[^1];
                if (ShouldInsertMultiplication(previous, current))
                {
                    result.Add(new Token(TokenType.Multiply, "*", current.Position));
                }
            }

            result.Add(current);
        }

        return result;
    }

    private static bool ShouldInsertMultiplication(Token previous, Token current)
    {
        bool previousCanMultiply = previous.Type switch
        {
            TokenType.Number => true,
            TokenType.RightParen => true,
            TokenType.Identifier => SupportedSymbols.Contains(previous.Text),
            _ => false
        };

        if (!previousCanMultiply)
        {
            return false;
        }

        return current.Type switch
        {
            TokenType.LeftParen => true,
            TokenType.Identifier => true,
            TokenType.Number => previous.Type == TokenType.RightParen,
            _ => false
        };
    }

    private enum TokenType
    {
        Number,
        Identifier,
        Plus,
        Minus,
        Multiply,
        Divide,
        Power,
        LeftParen,
        RightParen,
        Comma,
        EndOfInput
    }

    private readonly struct Token
    {
        public Token(TokenType type, string text, int position, double numericValue = 0.0)
        {
            Type = type;
            Text = text;
            Position = position;
            NumericValue = numericValue;
        }

        public TokenType Type { get; }

        public string Text { get; }

        public int Position { get; }

        public double NumericValue { get; }
    }

    private sealed class Parser
    {
        private readonly List<Token> _tokens;
        private int _position;

        public Parser(List<Token> tokens)
        {
            _tokens = tokens;
        }

        private Token Current => _tokens[_position];

        public ExprNode ParseExpression()
        {
            ExprNode node = ParseAdditive();
            if (Current.Type != TokenType.EndOfInput)
            {
                throw new FormatException($"Unexpected token '{Current.Text}' at position {Current.Position + 1}.");
            }

            return node;
        }

        private ExprNode ParseAdditive()
        {
            ExprNode left = ParseMultiplicative();

            while (Current.Type == TokenType.Plus || Current.Type == TokenType.Minus)
            {
                Token op = Consume();
                ExprNode right = ParseMultiplicative();
                left = new BinaryNode(op.Type, left, right);
            }

            return left;
        }

        private ExprNode ParseMultiplicative()
        {
            ExprNode left = ParseUnary();

            while (Current.Type == TokenType.Multiply || Current.Type == TokenType.Divide)
            {
                Token op = Consume();
                ExprNode right = ParseUnary();
                left = new BinaryNode(op.Type, left, right);
            }

            return left;
        }

        private ExprNode ParseUnary()
        {
            if (Current.Type == TokenType.Plus)
            {
                Consume();
                return ParseUnary();
            }

            if (Current.Type == TokenType.Minus)
            {
                Consume();
                ExprNode operand = ParseUnary();
                return new UnaryNegateNode(operand);
            }

            return ParsePower();
        }

        private ExprNode ParsePower()
        {
            ExprNode baseNode = ParsePrimary();

            if (Current.Type == TokenType.Power)
            {
                Consume();
                // Right-associative and allows signed exponents such as 2^-3.
                ExprNode exponentNode = ParseUnary();
                return new BinaryNode(TokenType.Power, baseNode, exponentNode);
            }

            return baseNode;
        }

        private ExprNode ParsePrimary()
        {
            if (Current.Type == TokenType.Number)
            {
                Token token = Consume();
                return new ConstantNode(token.NumericValue);
            }

            if (Current.Type == TokenType.Identifier)
            {
                Token identifier = Consume();
                return ParseIdentifierOrFunction(identifier);
            }

            if (Current.Type == TokenType.LeftParen)
            {
                int openPosition = Current.Position;
                Consume();

                if (Current.Type == TokenType.RightParen)
                {
                    throw new FormatException($"Empty parentheses at position {openPosition + 1}.");
                }

                ExprNode inner = ParseAdditive();

                if (Current.Type != TokenType.RightParen)
                {
                    throw new FormatException($"Missing closing parenthesis ')' for '(' opened at position {openPosition + 1}.");
                }

                Consume();
                return inner;
            }

            if (Current.Type == TokenType.EndOfInput)
            {
                throw new FormatException("Unexpected end of expression. An operand was expected.");
            }

            throw new FormatException($"Unexpected token '{Current.Text}' at position {Current.Position + 1}.");
        }

        private ExprNode ParseIdentifierOrFunction(Token identifier)
        {
            string name = identifier.Text;

            if (SupportedFunctions.Contains(name))
            {
                if (Current.Type != TokenType.LeftParen)
                {
                    throw new FormatException($"Function '{name}' must be followed by parentheses at position {identifier.Position + 1}.");
                }

                int openPosition = Current.Position;
                Consume();

                if (Current.Type == TokenType.RightParen)
                {
                    throw new FormatException($"Function '{name}' requires at least one argument at position {openPosition + 1}.");
                }

                List<ExprNode> arguments = new();
                arguments.Add(ParseAdditive());

                while (Current.Type == TokenType.Comma)
                {
                    Consume();
                    arguments.Add(ParseAdditive());
                }

                if (Current.Type != TokenType.RightParen)
                {
                    throw new FormatException($"Missing closing parenthesis ')' for function '{name}' opened at position {openPosition + 1}.");
                }

                Consume();
                ValidateArgumentCount(name, arguments.Count, identifier.Position);
                return new FunctionNode(name.ToLowerInvariant(), arguments);
            }

            if (string.Equals(name, "x", StringComparison.OrdinalIgnoreCase))
            {
                return VariableNode.Instance;
            }

            if (string.Equals(name, "pi", StringComparison.OrdinalIgnoreCase))
            {
                return new ConstantNode(Math.PI);
            }

            if (string.Equals(name, "e", StringComparison.OrdinalIgnoreCase))
            {
                return new ConstantNode(Math.E);
            }

            throw new FormatException($"Unknown identifier '{name}' at position {identifier.Position + 1}.");
        }

        private static void ValidateArgumentCount(string functionName, int actualCount, int position)
        {
            int expectedCount = string.Equals(functionName, "pow", StringComparison.OrdinalIgnoreCase) ? 2 : 1;
            if (actualCount != expectedCount)
            {
                string plural = expectedCount == 1 ? "argument" : "arguments";
                throw new FormatException(
                    $"Function '{functionName}' expects {expectedCount} {plural}, but received {actualCount} at position {position + 1}.");
            }
        }

        private Token Consume()
        {
            Token token = _tokens[_position];
            _position++;
            return token;
        }
    }

    private abstract class ExprNode
    {
        public abstract double Evaluate(double x);
    }

    private sealed class ConstantNode : ExprNode
    {
        private readonly double _value;

        public ConstantNode(double value)
        {
            _value = value;
        }

        public override double Evaluate(double x) => _value;
    }

    private sealed class VariableNode : ExprNode
    {
        public static VariableNode Instance { get; } = new();

        private VariableNode()
        {
        }

        public override double Evaluate(double x) => x;
    }

    private sealed class UnaryNegateNode : ExprNode
    {
        private readonly ExprNode _operand;

        public UnaryNegateNode(ExprNode operand)
        {
            _operand = operand;
        }

        public override double Evaluate(double x) => -_operand.Evaluate(x);
    }

    private sealed class BinaryNode : ExprNode
    {
        private readonly TokenType _operator;
        private readonly ExprNode _left;
        private readonly ExprNode _right;

        public BinaryNode(TokenType op, ExprNode left, ExprNode right)
        {
            _operator = op;
            _left = left;
            _right = right;
        }

        public override double Evaluate(double x)
        {
            double leftValue = _left.Evaluate(x);
            double rightValue = _right.Evaluate(x);

            double result = _operator switch
            {
                TokenType.Plus => leftValue + rightValue,
                TokenType.Minus => leftValue - rightValue,
                TokenType.Multiply => leftValue * rightValue,
                TokenType.Divide => EvaluateDivision(leftValue, rightValue),
                TokenType.Power => EvaluatePower(leftValue, rightValue),
                _ => throw new InvalidOperationException($"Unsupported operator '{_operator}'.")
            };

            if (!double.IsFinite(result))
            {
                throw new ArithmeticException("Arithmetic operation produced a non-finite value.");
            }

            return result;
        }

        private static double EvaluateDivision(double numerator, double denominator)
        {
            if (denominator == 0.0)
            {
                throw new ArithmeticException("Division by zero encountered while evaluating f(x).");
            }

            return numerator / denominator;
        }

        private static double EvaluatePower(double baseValue, double exponentValue)
        {
            double result = Math.Pow(baseValue, exponentValue);
            if (!double.IsFinite(result))
            {
                throw new ArithmeticException($"Power operation ({baseValue}^{exponentValue}) is undefined or non-finite.");
            }

            return result;
        }
    }

    private sealed class FunctionNode : ExprNode
    {
        private readonly string _name;
        private readonly List<ExprNode> _arguments;

        public FunctionNode(string name, List<ExprNode> arguments)
        {
            _name = name;
            _arguments = arguments;
        }

        public override double Evaluate(double x)
        {
            double arg0 = _arguments[0].Evaluate(x);
            double result = _name switch
            {
                "sin" => Math.Sin(arg0),
                "cos" => Math.Cos(arg0),
                "tan" => Math.Tan(arg0),
                "asin" => EvaluateAsin(arg0),
                "acos" => EvaluateAcos(arg0),
                "atan" => Math.Atan(arg0),
                "sqrt" => EvaluateSqrt(arg0),
                "abs" => Math.Abs(arg0),
                "exp" => Math.Exp(arg0),
                "ln" or "log" => EvaluateLn(arg0, _name),
                "log10" => EvaluateLog10(arg0),
                "pow" => EvaluatePow(arg0, _arguments[1].Evaluate(x)),
                _ => throw new InvalidOperationException($"Unsupported function '{_name}'.")
            };

            if (!double.IsFinite(result))
            {
                throw new ArithmeticException($"Function '{_name}' produced a non-finite result.");
            }

            return result;
        }

        private static double EvaluateAsin(double value)
        {
            if (value < -1.0 || value > 1.0)
            {
                throw new ArithmeticException($"Domain error: asin({value}) requires an input between -1 and 1.");
            }

            return Math.Asin(value);
        }

        private static double EvaluateAcos(double value)
        {
            if (value < -1.0 || value > 1.0)
            {
                throw new ArithmeticException($"Domain error: acos({value}) requires an input between -1 and 1.");
            }

            return Math.Acos(value);
        }

        private static double EvaluateSqrt(double value)
        {
            if (value < 0.0)
            {
                throw new ArithmeticException($"Domain error: sqrt({value}) is undefined for negative numbers.");
            }

            return Math.Sqrt(value);
        }

        private static double EvaluateLn(double value, string functionName)
        {
            if (value <= 0.0)
            {
                throw new ArithmeticException($"Domain error: {functionName}({value}) requires a strictly positive input.");
            }

            return Math.Log(value);
        }

        private static double EvaluateLog10(double value)
        {
            if (value <= 0.0)
            {
                throw new ArithmeticException($"Domain error: log10({value}) requires a strictly positive input.");
            }

            return Math.Log10(value);
        }

        private static double EvaluatePow(double baseValue, double exponentValue)
        {
            double result = Math.Pow(baseValue, exponentValue);
            if (!double.IsFinite(result))
            {
                throw new ArithmeticException($"Domain error: pow({baseValue}, {exponentValue}) produced a non-finite result.");
            }

            return result;
        }
    }
}