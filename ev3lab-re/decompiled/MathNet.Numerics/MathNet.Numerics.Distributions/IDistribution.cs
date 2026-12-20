using System;

namespace MathNet.Numerics.Distributions;

public interface IDistribution
{
	System.Random RandomSource { get; set; }

	double Mean { get; }

	double Variance { get; }

	double StdDev { get; }

	double Entropy { get; }

	double Skewness { get; }

	double CumulativeDistribution(double x);
}
