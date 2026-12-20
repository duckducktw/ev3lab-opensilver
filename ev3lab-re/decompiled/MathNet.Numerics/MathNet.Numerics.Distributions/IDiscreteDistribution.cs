using System.Collections.Generic;

namespace MathNet.Numerics.Distributions;

public interface IDiscreteDistribution : IDistribution
{
	int Mode { get; }

	int Median { get; }

	int Minimum { get; }

	int Maximum { get; }

	double Probability(int k);

	double ProbabilityLn(int k);

	int Sample();

	IEnumerable<int> Samples();
}
