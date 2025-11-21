using Microsoft.Quantum.Simulation.Simulators;
using QTest.BPL;
using QTest.Models;
using System;
using System.Collections.Generic;
using Quantum.QTest;
using Microsoft.Quantum.Simulation.Core;
using System.Threading;

namespace QTest
{
    public class QFTController
    {
        private IIO IO;
        private IAlgorithms A;
        private const int MN = 11934720;//total number of complex elements
        private const int MultiplicationFactor = 100000;
        public QFTController() : this(new IO(), new Algorithms()) { }

        private QFTController(IIO IO, IAlgorithms A)
        {
            this.IO = IO;
            this.A = A;
        }

        public void NdftFwd()
        {

            //FORWARD NDFT
            QArray<Double> real, imaginary, real_output, imaginary_output;
            double minR = 0, minI = 0, maxR = 0, maxI = 0;
            real = new QArray<Double>(MN);
            imaginary = new QArray<Double>(MN);
            IO.ReadFromFile(real, imaginary);

            //get image size
            A.MinMax(real, imaginary, MN, ref minR, ref maxR, ref minI, ref maxI, MultiplicationFactor);

            //reconstruct grid and set points on grid
            int M = Convert.ToInt32(maxR * MultiplicationFactor - minR * MultiplicationFactor);
            int N = Convert.ToInt32(maxI * MultiplicationFactor - minI * MultiplicationFactor);
            var MN2 = M * N;
            var image = new Pair[M, N];
            int OOY = N / 2;
            int OOX = M / 2;

            int centralPointIndex = A.FindCentralPoint(real, imaginary, MN);
            var centralPoint = new Pair(real[centralPointIndex], imaginary[centralPointIndex]);

            //initialize grid with 0
            for (int i = 0; i < M; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    image[i,j] = new Pair(0, 0);
                }
            }

            //assign points to grid
            for (int i = 0; i < MN; i++)
            {
                int rea = ((int)(real[i] * MultiplicationFactor) - Convert.ToInt32(minR * MultiplicationFactor));
                int imaginar = ((int)(imaginary[i] * MultiplicationFactor) - Convert.ToInt32(minI * MultiplicationFactor));
                image[rea, imaginar] = new Pair(real[i], imaginary[i]);
            }

            //interpolate
            A.Interpolate(MultiplicationFactor, M, N, image);

            //convert grid to 2D array
            real_output = new QArray<Double>(MN2);
            imaginary_output = new QArray<Double>(MN2);
            A.ConvertTo2DArray(M, N, imaginary_output, imaginary_output, image);

            //apply 2D QFT
            using (var sim = new QuantumSimulator())
            {
                //cannot yet apply https://docs.microsoft.com/en-us/qsharp/api/canon/microsoft.quantum.canon.qft?view=qsharp-preview
                //issue : unknown how to map a complex number to a qubit
            }

            //save progress
            IO.Save(real_output, imaginary_output, M, N);

            //apply 2D NDFT
            using (var sim = new QuantumSimulator())
            {
                //CudaDft(real_output, imaginary_output, real, imaginary, M, N, false, nDevices);
                var watch = System.Diagnostics.Stopwatch.StartNew();

                var estimator = new ResourcesEstimator();
                var simulator = new ToffoliSimulator(qubitCount: 1000000);

                var result = QuantumNDft.Run(estimator, real_output, imaginary_output, M, N);
                while (!result.IsCompleted)
                { }

                Console.WriteLine(estimator.ToTSV());
                watch.Stop();
                var elapsedMs = watch.ElapsedMilliseconds;

                IO.Save(result.Result.Item1, result.Result.Item2, M, N);

                //var (real_output1, imaginary_output1) = result;
                //var res = Add.Run(sim, 20, 10).Result;
                //Console.WriteLine(res);
            }
        }
    }
}
