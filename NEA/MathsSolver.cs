using System;
using System.Threading;

namespace NEA 
{
    public class MathsSolver
    {
        public string[] TangentFinder(IMathFunction function, double x)
        {
            double gradient = function.EvaluateDerivative(x);
            double y_at_x = function.Evaluate(x);
            double yIntercept = y_at_x - gradient * x;

            string tangentInfix = $"{Math.Round(gradient, 6)} * x + {Math.Round(yIntercept, 6)}";

            return ExpressionParser.InfixToRPN(tangentInfix);
        }

        public double NewtonRaphsonMethod(IMathFunction function, double initialGuess, double tolerance, int maxIterations)
        {
            double x = initialGuess;
            for (int i = 0; i < maxIterations; i++)
            {
                double y = function.Evaluate(x);
                if (Math.Abs(y) <= tolerance)
                {
                    return Math.Round(x, 10); // Converged successfully
                }

                double yPrime = function.EvaluateDerivative(x);
                if (Math.Abs(yPrime) < 1e-12)
                {
                    throw new DerivativeIsZeroException("Derivative is zero. Cannot continue.");
                }

                x = x - (y / yPrime);
            }
            throw new Exception("Method failed to converge within maximum iterations.");
        }

        public double TrapeziumRule(IMathFunction function, int b, int a, int n)
        {
            double newb = Convert.ToDouble(b);
            double newa = Convert.ToDouble(a);
            double newn = Convert.ToDouble(n);
            double h = (newb - newa) / newn;

            double trapeziaArea = function.Evaluate(a) + function.Evaluate(b);

            for (double i = 1; i < n; i++)
            {
                double x = a + (i * h);
                double y = function.Evaluate(x);
                trapeziaArea += (2 * y);
            }

            trapeziaArea *= (h / 2);
            return trapeziaArea;
        }
        public double SimpsonsRule(IMathFunction function, int b, int a, int n)
        {
            if (n % 2 != 0)
            {
                throw new ArgumentException("n must be even for Simpson's Rule.");
            }

            double newb = Convert.ToDouble(b);
            double newa = Convert.ToDouble(a);
            double newn = Convert.ToDouble(n);
            double h = (newb - newa) / newn;

            double simpsonsArea = function.Evaluate(a) + function.Evaluate(b);

            for (int i = 1; i < n; i++)
            {
                double x = a + (i * h);
                double y = function.Evaluate(x);
                if (i % 2 == 0)
                {
                    simpsonsArea += (2 * y);
                }
                else
                {
                    simpsonsArea += (4 * y);
                }
            }

            simpsonsArea *= (h / 3);
            return simpsonsArea;
        }

        public double MidpointRule(IMathFunction function, int b, int a, int n)
        {
            double newb = Convert.ToDouble(b);
            double newa = Convert.ToDouble(a);
            double newn = Convert.ToDouble(n);
            double h = (newb - newa) / newn;

            double midpointArea = 0.0;

            for (int i = 0; i < n; i++)
            {
                double x_i = a + (i * h);
                double x_i1 = a + ((i + 1) * h);
                double midpoint = (x_i + x_i1) / 2;
                double y = function.Evaluate(midpoint);
                midpointArea += y;
            }

            midpointArea *= h;
            return midpointArea;
        }
    }
}