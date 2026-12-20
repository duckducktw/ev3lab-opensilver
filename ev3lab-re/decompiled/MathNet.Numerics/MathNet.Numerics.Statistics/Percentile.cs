using System;
using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Statistics;

public class Percentile
{
	private readonly List<double> _data;

	public PercentileMethod Method { get; set; }

	public Percentile(IEnumerable<double> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		if (data.Count() < 3)
		{
			throw new ArgumentException(string.Format(Resources.MustContainAtLeast, 3), "data");
		}
		_data = new List<double>(data);
		_data.Sort();
	}

	public double Compute(double percentile)
	{
		if (percentile < 0.0 || percentile > 100.0)
		{
			throw new ArgumentException("Percentile value must be between 0 and 100.");
		}
		if (percentile == 0.0)
		{
			return _data[0];
		}
		if (percentile == 1.0)
		{
			return _data[_data.Count - 1];
		}
		double result = double.NaN;
		switch (Method)
		{
		case PercentileMethod.Nist:
			result = Nist(percentile);
			break;
		case PercentileMethod.Nearest:
			result = Nearest(percentile);
			break;
		case PercentileMethod.Interpolation:
			result = Interpolation(percentile);
			break;
		case PercentileMethod.Excel:
			result = Excel(percentile);
			break;
		}
		return result;
	}

	public IList<double> Compute(IEnumerable<double> percentiles)
	{
		if (percentiles == null)
		{
			throw new ArgumentNullException("percentiles");
		}
		return percentiles.Select(Compute).ToList();
	}

	private double Nearest(double percentile)
	{
		int num = (int)Math.Round((double)_data.Count * percentile + 0.5, 0);
		return _data[num - 1];
	}

	private double Excel(double percentile)
	{
		double num = 1.0 + percentile * ((double)_data.Count - 1.0);
		int num2 = (int)num;
		double num3 = num - (double)num2;
		return _data[num2 - 1] + num3 * (_data[num2] - _data[num2 - 1]);
	}

	private double Interpolation(double percentile)
	{
		int num = (int)((double)_data.Count * percentile);
		double num2 = ((double)num - 0.5) / (double)_data.Count;
		return _data[num - 1] + (double)_data.Count * (percentile - num2) * (_data[num] - _data[num - 1]);
	}

	private double Nist(double percentile)
	{
		double num = percentile * ((double)_data.Count + 1.0);
		int num2 = (int)num;
		double num3 = num - (double)num2;
		return _data[num2 - 1] + num3 * (_data[num2] - _data[num2 - 1]);
	}
}
