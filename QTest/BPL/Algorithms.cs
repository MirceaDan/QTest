using Microsoft.Quantum.Simulation.Core;
using QTest.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace QTest.BPL
{
    public class Algorithms : IAlgorithms
    {
        public void MinMax(QArray<Double> real, QArray<Double> imag, int size, ref double minR, ref double maxR, ref double minI, ref double maxI, int MF)
        {
            minI = minR = real[0];
            maxI = maxR = imag[0];
            for (int i = 0; i < size; i++)
            {
                if (i == size)
                {
                    break;
                }

                if (real[i] * MF * MF < minR * MF * MF)
                {
                    minR = real[i];
                }

                if (real[i] * MF * MF > maxR * MF * MF)
                {
                    maxR = real[i];
                }

                if (imag[i] * MF * MF < minI * MF * MF)
                {
                    minI = imag[i];
                }

                if (imag[i] * MF * MF > maxI * MF * MF)
                {
                    maxI = imag[i];
                }
            }
        }

        public int FindCentralPoint(QArray<Double> real, QArray<Double> imag, int size)
        {
            int centralPointIndex = 0;
            for (int i = 0; i < size; i++)
            {
                if (Math.Sqrt(real[i] * real[i] + imag[i] * imag[i]) 
                    < Math.Sqrt(real[centralPointIndex] * real[centralPointIndex] + imag[centralPointIndex] * imag[centralPointIndex]))
                {
                    centralPointIndex = i;
                }
            }

            return centralPointIndex;
        }

        public void Interpolate(int MultiplicationFactor, int M, int N, Pair[,] image)
        {

            int degree = MultiplicationFactor == 100000 ? 1 : MultiplicationFactor == 200000 ? 2 : MultiplicationFactor == 300000 ? 3 : MultiplicationFactor == 400000 ? 4 : 0;
            for (int i = degree; i < M - degree; i++)
            {
                for (int j = degree; j < N - degree; j++)
                {
                    if (image[i, j].RealValue == 0.00 && image[i, j].ImaginaryValue == 0.00)
                    {
                        double realAverage = 0, imaginaryAverage = 0;
                        for (int k = i - degree; k <= i + degree; k++)
                        {
                            for (int l = j - degree; l <= j + degree; l++)
                            {
                                if (i != j)
                                {
                                    realAverage += image[k, l].RealValue;
                                    imaginaryAverage += image[k, l].ImaginaryValue;
                                }
                            }
                        }

                        image[i, j] = new Pair(realAverage / (2 ^ (2 * degree + 1)), imaginaryAverage / (2 ^ (2 * degree + 1)));
                    }
                }
            }
        }

        public void ConvertTo2DArray(int M, int N, QArray<Double> real, QArray<Double> imaginary, Pair[,] image)
        {
            for (int i = 0; i < M; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    real[N * i + j] = image[i, j].RealValue;
                    imaginary[N * i + j] = image[i, j].ImaginaryValue;
                }
            }
        }
    }
}
