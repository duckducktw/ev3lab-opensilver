namespace MathNet.Numerics.Distributions;

public struct MeanPrecisionPair(double m, double p)
{
	private double _mean = m;

	private double _precision = p;

	public double Mean
	{
		get
		{
			return _mean;
		}
		set
		{
			_mean = value;
		}
	}

	public double Precision
	{
		get
		{
			return _precision;
		}
		set
		{
			_precision = value;
		}
	}
}
