using System;
using System.Collections.Generic;
using System.Text;

namespace QTest.Models
{
    public class Pair
    {
        public double RealValue { get; set; }

        public double ImaginaryValue { get; set; }

        public Pair(double realValue, double imaginaryValue)
        {
            RealValue = realValue;
            ImaginaryValue = imaginaryValue;
        }
    }
}
