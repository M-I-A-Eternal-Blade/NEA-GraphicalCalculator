using System;
using System.Collections;
using System.Drawing;
using System.Reflection.Emit;
using System.Collections.Generic;

namespace NEA 
{
    public class ParametricPointGenerator
    {
        private readonly string[] _rpnExpressionX;

        private readonly string[] _rpnExpressionY;
        private readonly ExpressionParser _parser;

        public ParametricPointGenerator(string[] _rpnX, string[] _rpnY, ExpressionParser parser)
        {
            _rpnExpressionX = _rpnX;
            _rpnExpressionY = _rpnY;
            _parser = parser;
        }
        public List<PointF> GeneratePointsForParametric(double tMin, double tMax, int numberOfSteps)
        {
            List<PointF> ListOfPoints =  new List<PointF>();
            double tStep = (tMax - tMin) / (double)numberOfSteps;
            double x, y;
            for (double t = tMin; t <= tMax; t += tStep)
            {
                x = _parser.evaluateRPN(_rpnExpressionX, t);
                y = _parser.evaluateRPN(_rpnExpressionY, t);
                ListOfPoints.Add(new PointF((float)x, (float)y));
            }
            return ListOfPoints;
        }
    }
}