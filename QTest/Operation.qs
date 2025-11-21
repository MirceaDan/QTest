namespace Quantum.QTest
{
    open Microsoft.Quantum.Primitive;
    open Microsoft.Quantum.Canon;
	open Microsoft.Quantum.Extensions.Math;
	open Microsoft.Quantum.Extensions.Convert;
	
	operation Add(a: Int, b:Int):(Int)
	{
		body (...) {
			return (a+b);
		}
	}

	operation QuantumNDft(input_real: Double[], input_imag: Double[], m: Int, N:Int) : (Double[], Double[])
	{
		body (...) {
		mutable sumX = 0.0;
		mutable sumX2 = 0.0;
		mutable sumY = 0.0;
		mutable sumY2 = 0.0;
		mutable output_real = new Double[m*N];
		mutable output_imag = new Double[m*N];
		for(x in 0 .. m-1)
		{
			for(y in 0 .. N-1)
			{
				for (u in 0 .. m-1)
				{
					for (v in 0..N-1)
					{
						let mainArguments = u * x / m + v*y / N;
						mutable factor = new Double[1];
						set factor[0] = 2.0 * 3.14 * ToDouble(mainArguments);
						let cos_factor = Cos(factor[0]);
						let sin_factor = Sin(factor[0]);

						set sumX = sumX + input_real[N*u+v] * cos_factor - input_imag[N*u+v] * sin_factor;
						set sumY = sumY + ((input_real[N*u+v] * sin_factor) + (input_imag[N*u+v] * cos_factor));
					}

					set sumX2 = sumX2 + sumX;
					set sumY2 = sumY2 + sumY;
					set sumX = 0.0;
					set sumY = 0.0;
				}

				set output_real[N*x + y] = sumX2;
				set output_imag[N*x + y] = sumY2;
				set sumX2 = 0.0;
				set sumY2 = 0.0;			
			}
		}

		return (output_real, output_imag);
		}
	}


}
