using System;

namespace NEA 
{
    // This class acts as the bridge between the parser and the solver.
    public class ParsedFunction : IMathFunction
    {
        private readonly string[] _rpnExpression;
        private readonly ExpressionParser _parser;
        private readonly double _h = 1e-7;

        public ParsedFunction(string[] rpnExpression, ExpressionParser parser)
        {
            _rpnExpression = rpnExpression;
            _parser = parser;
        }

        public double Evaluate(double x)
        {
            return _parser.evaluateRPN(_rpnExpression, x);
        }

        public double EvaluateDerivative(double x)
        {
            double f_x_plus_h = this.Evaluate(x + _h);
            double f_x_minus_h = this.Evaluate(x - _h);
            double derivative = (f_x_plus_h - f_x_minus_h) / (2 * _h);
            
            if (Math.Abs(derivative) < 1e-12)
            {
                throw new DerivativeIsZeroException("Derivative is zero at x = " + x);
            }
            return derivative;
        }
    }
}