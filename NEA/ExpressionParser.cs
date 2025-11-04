using System;
using System.Collections.Generic;
using System.Threading;

namespace NEA
{
    public class ExpressionParser
    {
        public string[] StringToStringArray(string rpn)
        {
            string[] rpnasanarray = new string[rpn.Length];
            for (int i = 0; i < rpn.Length; i++)
            {
                rpnasanarray = rpn.Split(' ');
            }
            return rpnasanarray;
        }
        private static int getPrecendence(char ch)
        {
            if (ch == '+' || ch == '-')
            {
                return 1;
            }
            if (ch == '*' || ch == '/' || ch == '%')
            {
                return 2;
            }
            if (ch == '^' || ch == 'r')
            {
                return 3;
            }
            if (ch == 'c' || ch == 's' || ch == 't' || ch == 'l' || ch == 'n') // For future use with functions like cos, sin, tan, ln, log
            {
                return 4;
            }
            else
            {
                return -1;
            }
        }

        public static string[] InfixToRPN(string expression)
        {
            Stack<char> stack = new Stack<char>();
            string output = "";
            int i = 0;

            while (i < expression.Length)
            {
                char c = expression[i];

                if (Char.IsDigit(c) || c == '.')
                {
                    string number = "";
                    while (i < expression.Length && (Char.IsDigit(expression[i]) || expression[i] == '.'))
                    {
                        number += expression[i];
                        i++;
                    }
                    output += number + " ";
                    continue;
                }

                if (Char.IsLetter(c))
                {
                    output += c + " ";
                }
                else if (c == '(')
                {
                    stack.Push(c);
                }
                else if (c == ')')
                {
                    while (stack.Count > 0 && stack.Peek() != '(')
                    {
                        output += stack.Pop() + " ";
                    }
                    if (stack.Count > 0) stack.Pop();
                    else throw new InvalidOperationException("Mismatched parentheses.");
                }
                else if (getPrecendence(c) > 0) // It's an operator
                {
                    while (stack.Count > 0 && stack.Peek() != '(' && getPrecendence(c) <= getPrecendence(stack.Peek()))
                    {
                        output += stack.Pop() + " ";
                    }
                    stack.Push(c);
                }

                i++;
            }

            while (stack.Count > 0)
            {
                if (stack.Peek() == '(') throw new InvalidOperationException("Mismatched parentheses.");
                output += stack.Pop() + " ";
            }

            string[] OutputAsArray = new string[output.Length];
            ExpressionParser ConvertingStringToStringArray = new ExpressionParser();
            OutputAsArray = ConvertingStringToStringArray.StringToStringArray(output);
            return OutputAsArray;
        }

        public double evaluateRPN(string[] tokens, double xValue)
        {
            Stack<double> stack = new Stack<double>();

            foreach (string token in tokens)
            {
                if (string.IsNullOrWhiteSpace(token)) continue;

                if (double.TryParse(token, out double number))
                {
                    stack.Push(number);
                }
                else if (token.ToLower() == "x" || token.ToLower() == "t")
                {
                    stack.Push(xValue);
                }
                else if (token.ToLower() == "e")
                {
                    stack.Push(Math.E);
                }
                else if (token.ToLower() == "p")
                {
                    stack.Push(Math.PI);
                }
                else
                {
                    if (stack.Count < 2) throw new InvalidOperationException("Syntax error.");

                    double num2 = stack.Pop();
                    double num1 = stack.Pop();
                    double result = 0;

                    switch (token)
                    {
                        case "+": result = num1 + num2; break;
                        case "-": result = num1 - num2; break;
                        case "*": result = num1 * num2; break;
                        case "/":
                            if (num2 == 0) throw new DivideByZeroException("Division by zero.");
                            result = num1 / num2;
                            break;
                        case "^": result = Math.Pow(num1, num2); break;
                        case "%": result = num1 % num2; break;
                        case "c" : result = Math.Cos(num2); stack.Push(num1); break;
                        case "s" : result = Math.Sin(num2); stack.Push(num1); break;
                        case "t" : result = Math.Tan(num2); stack.Push(num1); break;
                        case "l" : result = Math.Log10(num2); stack.Push(num1); break;
                        case "n" : result = Math.Log(num2); stack.Push(num1); break;
                        case "r" : result = Math.Sqrt(num2); stack.Push(num1); break;
                        default: throw new InvalidOperationException($"Unknown operator: {token}");
                    }
                    stack.Push(result);
                }
            }
            if (stack.Count != 1) throw new InvalidOperationException("Expression is incomplete or malformed.");
            return stack.Pop();
        }
    }
}