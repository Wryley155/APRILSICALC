using System.Globalization;
using System.Text.RegularExpressions;

namespace APRILSI.Functions
{
    public static class EquationEvaluator
    {
        private enum TokenKind
        {
            Number,
            Variable,
            Constant,
            Function,
            Operator,
            LeftParen,
            RightParen
        }

        private readonly record struct Token(TokenKind Kind, string Text, double NumericValue = 0);

        private static readonly HashSet<string> SupportedFunctions = new(StringComparer.OrdinalIgnoreCase)
        {
            "sin", "cos", "tan", "asin", "acos", "atan",
            "sinh", "cosh", "tanh", "sqrt", "abs",
            "ln", "log", "log10", "exp"
        };

        public static string NormalizeEquation(string rawInput)
        {
            if (string.IsNullOrWhiteSpace(rawInput))
                return string.Empty;

            string cleaned = rawInput.Trim();
            cleaned = Regex.Replace(cleaned, @"^\s*(f\s*\(\s*x\s*\)|y)\s*=\s*", "", RegexOptions.IgnoreCase);
            cleaned = Regex.Replace(cleaned, @"\s*=\s*0\s*$", "");
            return cleaned.Trim();
        }

        public static double Evaluate(string expression, double xValue)
        {
            string normalized = NormalizeEquation(expression);
            if (string.IsNullOrWhiteSpace(normalized))
                throw new ArgumentException("Equation cannot be empty.");

            List<Token> tokens = Tokenize(normalized);
            List<Token> rpnQueue = ConvertToRpn(tokens);
            double result = ExecuteRpn(rpnQueue, xValue);

            if (double.IsNaN(result) || double.IsInfinity(result))
                throw new ArithmeticException($"Undefined mathematical result at x = {xValue:F6}.");

            return result;
        }

        private static List<Token> Tokenize(string expr)
        {
            var rawTokens = new List<Token>();
            int i = 0;

            while (i < expr.Length)
            {
                char c = expr[i];

                if (char.IsWhiteSpace(c))
                {
                    i++;
                    continue;
                }

                if (char.IsDigit(c) || c == '.')
                {
                    int start = i;
                    bool hasDot = false;
                    while (i < expr.Length && (char.IsDigit(expr[i]) || (expr[i] == '.' && !hasDot)))
                    {
                        if (expr[i] == '.') hasDot = true;
                        i++;
                    }

                    // Support scientific notation (e.g., 1e-4) without breaking e^x
                    if (i < expr.Length && (expr[i] == 'e' || expr[i] == 'E'))
                    {
                        int lookahead = i + 1;
                        if (lookahead < expr.Length && (expr[lookahead] == '+' || expr[lookahead] == '-'))
                            lookahead++;

                        if (lookahead < expr.Length && char.IsDigit(expr[lookahead]))
                        {
                            i = lookahead;
                            while (i < expr.Length && char.IsDigit(expr[i]))
                                i++;
                        }
                    }

                    string numStr = expr[start..i];
                    if (!double.TryParse(numStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
                        throw new FormatException($"Invalid numeric literal '{numStr}'.");

                    rawTokens.Add(new Token(TokenKind.Number, numStr, val));
                    continue;
                }

                if (char.IsLetter(c))
                {
                    int start = i;
                    while (i < expr.Length && (char.IsLetter(expr[i]) || char.IsDigit(expr[i])))
                        i++;

                    string ident = expr[start..i].ToLowerInvariant();
                    if (SupportedFunctions.Contains(ident))
                    {
                        rawTokens.Add(new Token(TokenKind.Function, ident));
                    }
                    else if (ident == "x")
                    {
                        rawTokens.Add(new Token(TokenKind.Variable, "x"));
                    }
                    else if (ident == "e")
                    {
                        rawTokens.Add(new Token(TokenKind.Constant, "e", Math.E));
                    }
                    else if (ident == "pi")
                    {
                        rawTokens.Add(new Token(TokenKind.Constant, "pi", Math.PI));
                    }
                    else
                    {
                        throw new FormatException($"Unrecognized symbol '{ident}'. Use 'x' as the variable.");
                    }
                    continue;
                }

                if (c == '(')
                {
                    rawTokens.Add(new Token(TokenKind.LeftParen, "("));
                    i++;
                    continue;
                }

                if (c == ')')
                {
                    rawTokens.Add(new Token(TokenKind.RightParen, ")"));
                    i++;
                    continue;
                }

                if (c is '+' or '-' or '*' or '/' or '^')
                {
                    bool isUnary = rawTokens.Count == 0 ||
                                   rawTokens[^1].Kind is TokenKind.Operator or TokenKind.LeftParen;

                    if (isUnary && c == '-')
                    {
                        rawTokens.Add(new Token(TokenKind.Operator, "NEG"));
                    }
                    else if (isUnary && c == '+')
                    {
                        // Ignore unary plus
                    }
                    else
                    {
                        rawTokens.Add(new Token(TokenKind.Operator, c.ToString()));
                    }
                    i++;
                    continue;
                }

                throw new FormatException($"Unexpected character '{c}' in equation.");
            }

            // Insert implicit multiplication (e.g., 2x -> 2 * x, 3(x+1) -> 3 * (x+1))
            var finalTokens = new List<Token>();
            for (int k = 0; k < rawTokens.Count; k++)
            {
                Token current = rawTokens[k];
                finalTokens.Add(current);

                if (k + 1 < rawTokens.Count)
                {
                    Token next = rawTokens[k + 1];
                    bool leftProducesValue = current.Kind is TokenKind.Number or TokenKind.Variable or TokenKind.Constant or TokenKind.RightParen;
                    bool rightStartsValue = next.Kind is TokenKind.Variable or TokenKind.Constant or TokenKind.Function or TokenKind.LeftParen;

                    if (leftProducesValue && rightStartsValue)
                    {
                        finalTokens.Add(new Token(TokenKind.Operator, "*"));
                    }
                }
            }

            return finalTokens;
        }

        private static List<Token> ConvertToRpn(List<Token> tokens)
        {
            var output = new List<Token>();
            var opStack = new Stack<Token>();

            foreach (Token token in tokens)
            {
                switch (token.Kind)
                {
                    case TokenKind.Number:
                    case TokenKind.Variable:
                    case TokenKind.Constant:
                        output.Add(token);
                        break;

                    case TokenKind.Function:
                        opStack.Push(token);
                        break;

                    case TokenKind.Operator:
                        while (opStack.Count > 0 && opStack.Peek().Kind == TokenKind.Operator)
                        {
                            Token top = opStack.Peek();
                            int p1 = GetPrecedence(token.Text);
                            int p2 = GetPrecedence(top.Text);
                            bool rightAssoc = token.Text is "^" or "NEG";

                            if ((!rightAssoc && p1 <= p2) || (rightAssoc && p1 < p2))
                            {
                                output.Add(opStack.Pop());
                            }
                            else
                            {
                                break;
                            }
                        }
                        opStack.Push(token);
                        break;

                    case TokenKind.LeftParen:
                        opStack.Push(token);
                        break;

                    case TokenKind.RightParen:
                        while (opStack.Count > 0 && opStack.Peek().Kind != TokenKind.LeftParen)
                        {
                            output.Add(opStack.Pop());
                        }
                        if (opStack.Count == 0)
                            throw new FormatException("Mismatched closing parenthesis ')'.");

                        opStack.Pop();

                        if (opStack.Count > 0 && opStack.Peek().Kind == TokenKind.Function)
                        {
                            output.Add(opStack.Pop());
                        }
                        break;
                }
            }

            while (opStack.Count > 0)
            {
                Token remaining = opStack.Pop();
                if (remaining.Kind is TokenKind.LeftParen or TokenKind.RightParen)
                    throw new FormatException("Mismatched opening parenthesis '('.");

                output.Add(remaining);
            }

            return output;
        }

        private static double ExecuteRpn(List<Token> rpn, double xValue)
        {
            var stack = new Stack<double>();

            foreach (Token token in rpn)
            {
                switch (token.Kind)
                {
                    case TokenKind.Number:
                    case TokenKind.Constant:
                        stack.Push(token.NumericValue);
                        break;

                    case TokenKind.Variable:
                        stack.Push(xValue);
                        break;

                    case TokenKind.Operator:
                        if (token.Text == "NEG")
                        {
                            if (stack.Count < 1) throw new FormatException("Invalid negation in expression.");
                            stack.Push(-stack.Pop());
                        }
                        else
                        {
                            if (stack.Count < 2) throw new FormatException($"Missing operand for '{token.Text}'.");
                            double b = stack.Pop();
                            double a = stack.Pop();

                            double res = token.Text switch
                            {
                                "+" => a + b,
                                "-" => a - b,
                                "*" => a * b,
                                "/" => Math.Abs(b) < 1e-15 ? throw new DivideByZeroException("Division by zero in equation.") : a / b,
                                "^" => Math.Pow(a, b),
                                _ => throw new InvalidOperationException($"Unsupported operator '{token.Text}'.")
                            };
                            stack.Push(res);
                        }
                        break;

                    case TokenKind.Function:
                        if (stack.Count < 1) throw new FormatException($"Missing argument for '{token.Text}()'.");
                        double arg = stack.Pop();
                        double fnRes = token.Text switch
                        {
                            "sin" => Math.Sin(arg),
                            "cos" => Math.Cos(arg),
                            "tan" => Math.Tan(arg),
                            "asin" => Math.Asin(arg),
                            "acos" => Math.Acos(arg),
                            "atan" => Math.Atan(arg),
                            "sinh" => Math.Sinh(arg),
                            "cosh" => Math.Cosh(arg),
                            "tanh" => Math.Tanh(arg),
                            "sqrt" => arg < 0 ? throw new ArithmeticException("Square root of negative number.") : Math.Sqrt(arg),
                            "abs" => Math.Abs(arg),
                            "ln" => arg <= 0 ? throw new ArithmeticException("Natural log requires positive input.") : Math.Log(arg),
                            "log" or "log10" => arg <= 0 ? throw new ArithmeticException("Logarithm requires positive input.") : Math.Log10(arg),
                            "exp" => Math.Exp(arg),
                            _ => throw new InvalidOperationException($"Unknown function '{token.Text}'.")
                        };
                        stack.Push(fnRes);
                        break;
                }
            }

            if (stack.Count != 1)
                throw new FormatException("Malformed mathematical expression.");

            return stack.Pop();
        }

        private static int GetPrecedence(string op) => op switch
        {
            "+" or "-" => 1,
            "*" or "/" => 2,
            "NEG" => 3,
            "^" => 4,
            _ => 0
        };
    }
}