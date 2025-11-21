using Microsoft.Quantum.Simulation.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace QTest
{
    public interface IIO
    {
        void ReadFromFile(QArray<Double> real, QArray<Double> imaginary);
        void WriteToFile(QArray<Double> real, QArray<Double> imag, int M, int N, string filename);

        void Save(QArray<Double> real, QArray<Double> imag, int M, int N);
    }
}
