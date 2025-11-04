using System;
using System.Drawing;
using System.Collections.Generic;

namespace NEA 
{
    public struct Matrix2x2
    {
        public float M11, M12, M21, M22;
        public Matrix2x2(float m11, float m12, float m21,float m22)
        {
            M11 = m11; M12 = m12; M21 = m21; M22 = m22;
        }

        public static Matrix2x2 Identity => new Matrix2x2(1f, 0f, 0f, 1f);
        public PointF Transform(PointF p) 
        {
            float x = M11 * p.X + M12 * p.Y;
            float y = M21 * p.X + M22 * p.Y;
            return new PointF(x, y);
        }
        public static Matrix2x2 CreateRotation(double angle)
        {
            Matrix2x2 RotationMatrix = new Matrix2x2((float) Math.Cos(angle),(float) -(Math.Sin(angle)),(float) Math.Sin(angle),(float) Math.Cos(angle));
            return RotationMatrix;
        }
        public static Matrix2x2 CreateHorizontalShear(double shearfactor)
        {
            Matrix2x2 ShearedMatrix = new Matrix2x2(1, (float) shearfactor, 0, 1);
            return ShearedMatrix;
        }
        public static Matrix2x2 CreateVerticalShear(double shearfactor)
        {
            Matrix2x2 ShearedMatrix = new Matrix2x2(1, 0, (float) shearfactor, 1);
            return ShearedMatrix;
        }
        public static Matrix2x2 Create2DShear(double xshearfactor, double yshearfactor)
        {
            Matrix2x2 ShearedMatrix = new Matrix2x2(1, (float) xshearfactor,(float) yshearfactor, 1);
            return ShearedMatrix;
        }
    }

    class MatrixPointTransformation
    {
        public List<PointF> ApplyMatrixToPoints(List<PointF> ListOfPoints, Matrix2x2 matrix)
        {
            var result = new List<PointF>(ListOfPoints.Count);
            foreach (var point in ListOfPoints)
            {
                result.Add(matrix.Transform(point));
            }
            return result;
        }
    }
}