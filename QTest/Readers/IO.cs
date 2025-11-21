using Microsoft.Quantum.Simulation.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace QTest
{
    public class IO : IIO
    {
        private int sample_per_spoke = 11934720;
        private const string kdata_slice10Q = "D:/Brasov/kdata_slice10Q.txt";
        private const string progressCheck = "D:/Brasov/progressCheck.txt";

        public void ReadFromFile(QArray<Double> real, QArray<Double> imaginary)
        {
            var reader = new StreamReader(File.OpenRead(kdata_slice10Q));
            int pozition = 0;
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(' ');
                MapLineToFloat(real, imaginary, values, pozition);
                pozition++;
            }

            reader.Close();
        }

        public void WriteToFile(QArray<Double> real, QArray<Double> imag, int M, int N, string filename)
        {
            var writer = new StreamWriter(File.OpenWrite(filename));
            for (int i = 0; i < M; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    writer.WriteLine(string.Format("{0} {1}", real[i * N + j], imag[i * N + j]));
                }
            }

            writer.Close();
        }

        private void MapLineToFloat(QArray<Double> real, QArray<Double> imaginary, string[] values, int pozition)
        {
            float realActualValue;
            float.TryParse(values[0], out realActualValue);
            real[pozition] = realActualValue;
            float imaginaryActualValue;
            float.TryParse(values[1], out imaginaryActualValue);
            imaginary[pozition] = imaginaryActualValue;
        }

        public void Save(QArray<Double> real, QArray<Double> imag, int M, int N)
        {
            //write data for checkpoint operation
            WriteToFile(real, imag, M, N, progressCheck);
        }
    }
}
