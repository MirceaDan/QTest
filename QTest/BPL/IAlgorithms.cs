using Microsoft.Quantum.Simulation.Core;
using QTest.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QTest.BPL
{
    public interface IAlgorithms
    {
        void MinMax(QArray<Double> real, QArray<Double> imag, int size, ref double minR, ref double maxR, ref double minI, ref double maxI, int MF);

        int FindCentralPoint(QArray<Double> real, QArray<Double> imag, int size);

        void Interpolate(int MultiplicationFactor, int M, int N, Pair[,] image);

        void ConvertTo2DArray(int M, int N, QArray<Double> real, QArray<Double> imaginary, Pair[,] image);
    }
}
