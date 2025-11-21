#pragma warning disable 1591
using System;
using Microsoft.Quantum.Core;
using Microsoft.Quantum.Primitive;
using Microsoft.Quantum.Simulation.Core;

[assembly: CallableDeclaration("{\"Kind\":{\"Case\":\"Operation\"},\"QualifiedName\":{\"Namespace\":\"Quantum.QTest\",\"Name\":\"Add\"},\"SourceFile\":\"C:/Users/z003j5jv.AD001/source/repos/QTest/QTest/Operation.qs\",\"Position\":{\"Item1\":7,\"Item2\":1},\"SymbolRange\":{\"Item1\":{\"Line\":1,\"Column\":11},\"Item2\":{\"Line\":1,\"Column\":14}},\"ArgumentTuple\":{\"Case\":\"QsTuple\",\"Fields\":[[{\"Case\":\"QsTupleItem\",\"Fields\":[{\"VariableName\":{\"Case\":\"ValidName\",\"Fields\":[\"a\"]},\"Type\":{\"Case\":\"Int\"},\"IsMutable\":false,\"HasLocalQuantumDependency\":false,\"Position\":{\"Case\":\"Null\"},\"Range\":{\"Item1\":{\"Line\":1,\"Column\":15},\"Item2\":{\"Line\":1,\"Column\":16}}}]},{\"Case\":\"QsTupleItem\",\"Fields\":[{\"VariableName\":{\"Case\":\"ValidName\",\"Fields\":[\"b\"]},\"Type\":{\"Case\":\"Int\"},\"IsMutable\":false,\"HasLocalQuantumDependency\":false,\"Position\":{\"Case\":\"Null\"},\"Range\":{\"Item1\":{\"Line\":1,\"Column\":23},\"Item2\":{\"Line\":1,\"Column\":24}}}]}]]},\"Signature\":{\"TypeParameters\":[],\"ArgumentType\":{\"Case\":\"TupleType\",\"Fields\":[[{\"Case\":\"Int\"},{\"Case\":\"Int\"}]]},\"ReturnType\":{\"Case\":\"Int\"},\"SupportedFunctors\":[]},\"Documentation\":[]}")]
[assembly: SpecializationDeclaration("{\"Kind\":{\"Case\":\"QsBody\"},\"Parent\":{\"Namespace\":\"Quantum.QTest\",\"Name\":\"Add\"},\"SourceFile\":\"C:/Users/z003j5jv.AD001/source/repos/QTest/QTest/Operation.qs\",\"Position\":{\"Item1\":9,\"Item2\":2},\"HeaderRange\":{\"Item1\":{\"Line\":1,\"Column\":1},\"Item2\":{\"Line\":1,\"Column\":5}},\"Documentation\":[]}")]
[assembly: CallableDeclaration("{\"Kind\":{\"Case\":\"Operation\"},\"QualifiedName\":{\"Namespace\":\"Quantum.QTest\",\"Name\":\"QuantumNDft\"},\"SourceFile\":\"C:/Users/z003j5jv.AD001/source/repos/QTest/QTest/Operation.qs\",\"Position\":{\"Item1\":14,\"Item2\":1},\"SymbolRange\":{\"Item1\":{\"Line\":1,\"Column\":11},\"Item2\":{\"Line\":1,\"Column\":22}},\"ArgumentTuple\":{\"Case\":\"QsTuple\",\"Fields\":[[{\"Case\":\"QsTupleItem\",\"Fields\":[{\"VariableName\":{\"Case\":\"ValidName\",\"Fields\":[\"input_real\"]},\"Type\":{\"Case\":\"ArrayType\",\"Fields\":[{\"Case\":\"Double\"}]},\"IsMutable\":false,\"HasLocalQuantumDependency\":false,\"Position\":{\"Case\":\"Null\"},\"Range\":{\"Item1\":{\"Line\":1,\"Column\":23},\"Item2\":{\"Line\":1,\"Column\":33}}}]},{\"Case\":\"QsTupleItem\",\"Fields\":[{\"VariableName\":{\"Case\":\"ValidName\",\"Fields\":[\"input_imag\"]},\"Type\":{\"Case\":\"ArrayType\",\"Fields\":[{\"Case\":\"Double\"}]},\"IsMutable\":false,\"HasLocalQuantumDependency\":false,\"Position\":{\"Case\":\"Null\"},\"Range\":{\"Item1\":{\"Line\":1,\"Column\":45},\"Item2\":{\"Line\":1,\"Column\":55}}}]},{\"Case\":\"QsTupleItem\",\"Fields\":[{\"VariableName\":{\"Case\":\"ValidName\",\"Fields\":[\"m\"]},\"Type\":{\"Case\":\"Int\"},\"IsMutable\":false,\"HasLocalQuantumDependency\":false,\"Position\":{\"Case\":\"Null\"},\"Range\":{\"Item1\":{\"Line\":1,\"Column\":67},\"Item2\":{\"Line\":1,\"Column\":68}}}]},{\"Case\":\"QsTupleItem\",\"Fields\":[{\"VariableName\":{\"Case\":\"ValidName\",\"Fields\":[\"N\"]},\"Type\":{\"Case\":\"Int\"},\"IsMutable\":false,\"HasLocalQuantumDependency\":false,\"Position\":{\"Case\":\"Null\"},\"Range\":{\"Item1\":{\"Line\":1,\"Column\":75},\"Item2\":{\"Line\":1,\"Column\":76}}}]}]]},\"Signature\":{\"TypeParameters\":[],\"ArgumentType\":{\"Case\":\"TupleType\",\"Fields\":[[{\"Case\":\"ArrayType\",\"Fields\":[{\"Case\":\"Double\"}]},{\"Case\":\"ArrayType\",\"Fields\":[{\"Case\":\"Double\"}]},{\"Case\":\"Int\"},{\"Case\":\"Int\"}]]},\"ReturnType\":{\"Case\":\"TupleType\",\"Fields\":[[{\"Case\":\"ArrayType\",\"Fields\":[{\"Case\":\"Double\"}]},{\"Case\":\"ArrayType\",\"Fields\":[{\"Case\":\"Double\"}]}]]},\"SupportedFunctors\":[]},\"Documentation\":[]}")]
[assembly: SpecializationDeclaration("{\"Kind\":{\"Case\":\"QsBody\"},\"Parent\":{\"Namespace\":\"Quantum.QTest\",\"Name\":\"QuantumNDft\"},\"SourceFile\":\"C:/Users/z003j5jv.AD001/source/repos/QTest/QTest/Operation.qs\",\"Position\":{\"Item1\":16,\"Item2\":2},\"HeaderRange\":{\"Item1\":{\"Line\":1,\"Column\":1},\"Item2\":{\"Line\":1,\"Column\":5}},\"Documentation\":[]}")]
#line hidden
namespace Quantum.QTest
{
    public class Add : Operation<(Int64,Int64), Int64>, ICallable
    {
        public Add(IOperationFactory m) : base(m)
        {
        }

        public class In : QTuple<(Int64,Int64)>, IApplyData
        {
            public In((Int64,Int64) data) : base(data)
            {
            }

            System.Collections.Generic.IEnumerable<Qubit> IApplyData.Qubits => null;
        }

        String ICallable.Name => "Add";
        String ICallable.FullName => "Quantum.QTest.Add";
        public override Func<(Int64,Int64), Int64> Body => (__in__) =>
        {
            var (a,b) = __in__;
#line 11 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
            return (a + b);
        }

        ;
        public override void Init()
        {
        }

        public override IApplyData __dataIn((Int64,Int64) data) => new In(data);
        public override IApplyData __dataOut(Int64 data) => new QTuple<Int64>(data);
        public static System.Threading.Tasks.Task<Int64> Run(IOperationFactory __m__, Int64 a, Int64 b)
        {
            return __m__.Run<Add, (Int64,Int64), Int64>((a, b));
        }
    }

    public class QuantumNDft : Operation<(QArray<Double>,QArray<Double>,Int64,Int64), (QArray<Double>,QArray<Double>)>, ICallable
    {
        public QuantumNDft(IOperationFactory m) : base(m)
        {
        }

        public class In : QTuple<(QArray<Double>,QArray<Double>,Int64,Int64)>, IApplyData
        {
            public In((QArray<Double>,QArray<Double>,Int64,Int64) data) : base(data)
            {
            }

            System.Collections.Generic.IEnumerable<Qubit> IApplyData.Qubits => null;
        }

        public class Out : QTuple<(QArray<Double>,QArray<Double>)>, IApplyData
        {
            public Out((QArray<Double>,QArray<Double>) data) : base(data)
            {
            }

            System.Collections.Generic.IEnumerable<Qubit> IApplyData.Qubits => null;
        }

        String ICallable.Name => "QuantumNDft";
        String ICallable.FullName => "Quantum.QTest.QuantumNDft";
        protected ICallable<Int64, Double> MicrosoftQuantumExtensionsConvertToDouble
        {
            get;
            set;
        }

        protected ICallable<Double, Double> MicrosoftQuantumExtensionsMathCos
        {
            get;
            set;
        }

        protected ICallable<Double, Double> MicrosoftQuantumExtensionsMathSin
        {
            get;
            set;
        }

        public override Func<(QArray<Double>,QArray<Double>,Int64,Int64), (QArray<Double>,QArray<Double>)> Body => (__in__) =>
        {
            var (input_real,input_imag,m,N) = __in__;
#line 18 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
            var sumX = 0D;
#line 19 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
            var sumX2 = 0D;
#line 20 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
            var sumY = 0D;
#line 21 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
            var sumY2 = 0D;
#line 22 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
            var output_real = new QArray<Double>((m * N));
#line 23 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
            var output_imag = new QArray<Double>((m * N));
#line 24 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
            foreach (var x in new Range(0L, (m - 1L)))
#line hidden
            {
#line 26 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                foreach (var y in new Range(0L, (N - 1L)))
#line hidden
                {
#line 28 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                    foreach (var u in new Range(0L, (m - 1L)))
#line hidden
                    {
#line 30 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                        foreach (var v in new Range(0L, (N - 1L)))
#line hidden
                        {
#line 32 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                            var mainArguments = (((u * x) / m) + ((v * y) / N));
#line 33 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                            var factor = new QArray<Double>(1L);
#line 34 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                            factor[0L] = ((2D * 3.14D) * MicrosoftQuantumExtensionsConvertToDouble.Apply(mainArguments));
#line 35 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                            var cos_factor = MicrosoftQuantumExtensionsMathCos.Apply(factor[0L]);
#line 36 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                            var sin_factor = MicrosoftQuantumExtensionsMathSin.Apply(factor[0L]);
#line 38 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                            sumX = ((sumX + (input_real[((N * u) + v)] * cos_factor)) - (input_imag[((N * u) + v)] * sin_factor));
#line 39 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                            sumY = (sumY + ((input_real[((N * u) + v)] * sin_factor) + (input_imag[((N * u) + v)] * cos_factor)));
                        }

#line 42 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                        sumX2 = (sumX2 + sumX);
#line 43 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                        sumY2 = (sumY2 + sumY);
#line 44 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                        sumX = 0D;
#line 45 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                        sumY = 0D;
                    }

#line 48 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                    output_real[((N * x) + y)] = sumX2;
#line 49 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                    output_imag[((N * x) + y)] = sumY2;
#line 50 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                    sumX2 = 0D;
#line 51 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
                    sumY2 = 0D;
                }
            }

#line 55 "C:\\Users\\z003j5jv.AD001\\source\\repos\\QTest\\QTest\\Operation.qs"
            return (output_real?.Copy(), output_imag?.Copy());
        }

        ;
        public override void Init()
        {
            this.MicrosoftQuantumExtensionsConvertToDouble = this.Factory.Get<ICallable<Int64, Double>>(typeof(Microsoft.Quantum.Extensions.Convert.ToDouble));
            this.MicrosoftQuantumExtensionsMathCos = this.Factory.Get<ICallable<Double, Double>>(typeof(Microsoft.Quantum.Extensions.Math.Cos));
            this.MicrosoftQuantumExtensionsMathSin = this.Factory.Get<ICallable<Double, Double>>(typeof(Microsoft.Quantum.Extensions.Math.Sin));
        }

        public override IApplyData __dataIn((QArray<Double>,QArray<Double>,Int64,Int64) data) => new In(data);
        public override IApplyData __dataOut((QArray<Double>,QArray<Double>) data) => new Out(data);
        public static System.Threading.Tasks.Task<(QArray<Double>,QArray<Double>)> Run(IOperationFactory __m__, QArray<Double> input_real, QArray<Double> input_imag, Int64 m, Int64 N)
        {
            return __m__.Run<QuantumNDft, (QArray<Double>,QArray<Double>,Int64,Int64), (QArray<Double>,QArray<Double>)>((input_real, input_imag, m, N));
        }
    }
}