using System;

namespace NEA 
{
    public class DerivativeIsZeroException : Exception
    {
        public DerivativeIsZeroException(string message) : base(message)
        {
            
        }
    }
}