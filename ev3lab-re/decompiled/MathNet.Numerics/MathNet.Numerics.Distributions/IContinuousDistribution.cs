using System.Collections.Generic;

namespace MathNet.Numerics.Distributions;

public interface IContinuousDistribution : IDistribution
{
	double Mode { get; }

	double Median { get; }

	double Minimum { get; }

	double Maximum { get; }

	double Density(double x);

	double DensityLn(double x);

	double Sample();

	IEnumerable<double> Samples();
}
