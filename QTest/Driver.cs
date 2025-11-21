
using Microsoft.Quantum.Simulation.Core;
using Microsoft.Quantum.Simulation.Simulators;
using QTest;
using System;

namespace Quantum.QTest
{
    public class Driver
    {
        public static void Main(string[] args)
        {
            printMenu();
            string option = string.Empty;
            QFTController controller = new QFTController();
            while(!option.Equals(0))
            {
                option = Console.ReadLine();
                if (option.Equals("1"))
                {
                    controller.NdftFwd();
                }
                else if (option.Equals("2"))
                {
                    //NdftBwd();
                }
                else if(option.Equals("0"))
                {
                    break;
                }

                printMenu();
            }


            using (var sim=new QuantumSimulator())
            {
                var res = Add.Run(sim, 20, 10).Result;
                Console.WriteLine(res);
            }

            //ResourcesEstimator estimator = new ResourcesEstimator();
            //QuantumDft.Run(estimator).Wait();
            //Console.WriteLine(estimator.ToTSV());

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static void printMenu()
        {
            Console.WriteLine("Enter 1 for forward Ndft");
            Console.WriteLine("Enter 2 for reverse Ndft");
            Console.WriteLine("Enter 0 to exit");
        }
}
}