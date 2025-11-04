using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Collections.Generic;

namespace NEA 
{
    public class PolarPointGenerator
    {
        // This method should be refactored to use the _function field
        public List<PointF> GeneratePoints(IMathFunction function, int numberOfPoints, double thetaMin, double thetaMax)
        {
            List<PointF> ListOfPoints = new List<PointF>();
            double thetaStep = (thetaMax - thetaMin) / numberOfPoints;
            for (double theta = thetaMin; theta <= thetaMax; theta += thetaStep)
            {
                double r = function.Evaluate(theta);
                float x = (float)(r * Math.Cos(theta));
                float y = (float)(r * Math.Sin(theta));
                ListOfPoints.Add(new PointF(x, y));
            }
            return ListOfPoints;
        }

        private readonly IMathFunction _function;
        
        public PolarPointGenerator(IMathFunction functionToProcess)
        {
            _function = functionToProcess;
        }
    }
}