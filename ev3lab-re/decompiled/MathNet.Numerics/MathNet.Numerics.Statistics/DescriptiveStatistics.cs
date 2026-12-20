using System;
using System.Collections.Generic;

namespace MathNet.Numerics.Statistics;

public class DescriptiveStatistics
{
	public int Count { get; private set; }

	public double Mean { get; private set; }

	public double Variance { get; private set; }

	public double StandardDeviation { get; private set; }

	public double Skewness { get; private set; }

	public double Median { get; private set; }

	public double Kurtosis { get; private set; }

	public double Maximum { get; private set; }

	public double Minimum { get; private set; }

	public DescriptiveStatistics(IEnumerable<double> data)
		: this(data, increasedAccuracy: false)
	{
	}

	public DescriptiveStatistics(IEnumerable<double?> data)
		: this(data, increasedAccuracy: false)
	{
	}

	public DescriptiveStatistics(IEnumerable<double> data, bool increasedAccuracy)
	{
		if (increasedAccuracy)
		{
			ComputeHA(data);
		}
		else
		{
			Compute(data);
		}
		Median = data.Median();
	}

	public DescriptiveStatistics(IEnumerable<double?> data, bool increasedAccuracy)
	{
		if (increasedAccuracy)
		{
			ComputeHA(data);
		}
		else
		{
			Compute(data);
		}
		Median = data.Median();
	}

	private void Compute(IEnumerable<double> data)
	{
		Mean = data.Mean();
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = double.PositiveInfinity;
		double num6 = double.NegativeInfinity;
		int num7 = 0;
		foreach (double datum in data)
		{
			double num8 = datum;
			double num9 = num8 - Mean;
			num2 += num9;
			double num10 = num9 * num9;
			num += num10;
			num10 *= num9;
			num3 += num10;
			num10 *= num9;
			num4 += num10;
			if (num5 > num8)
			{
				num5 = num8;
			}
			if (num6 < num8)
			{
				num6 = num8;
			}
			num7++;
		}
		Count = num7;
		Minimum = num5;
		Maximum = num6;
		Variance = (num - num2 * num2 / (double)num7) / (double)(num7 - 1);
		StandardDeviation = Math.Sqrt(Variance);
		if (Variance != 0.0)
		{
			if (num7 > 2)
			{
				Skewness = (double)num7 / (double)((num7 - 1) * (num7 - 2)) * (num3 / (Variance * StandardDeviation));
			}
			if (num7 > 3)
			{
				Kurtosis = (double)num7 * (double)(num7 + 1) / (double)((num7 - 1) * (num7 - 2) * (num7 - 3)) * (num4 / (Variance * Variance)) - 3.0 * (double)(num7 - 1) * (double)(num7 - 1) / (double)((num7 - 2) * (num7 - 3));
			}
		}
	}

	private void Compute(IEnumerable<double?> data)
	{
		Mean = data.Mean();
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = double.PositiveInfinity;
		double num6 = double.NegativeInfinity;
		int num7 = 0;
		foreach (double? datum in data)
		{
			if (datum.HasValue)
			{
				double num8 = datum.Value - Mean;
				double num9 = num8 * num8;
				num2 += num8;
				num += num9;
				num9 *= num8;
				num3 += num9;
				num9 *= num8;
				num4 += num9;
				if (num5 > datum)
				{
					num5 = datum.Value;
				}
				if (num6 < datum)
				{
					num6 = datum.Value;
				}
				num7++;
			}
		}
		Count = num7;
		if (num7 <= 0)
		{
			return;
		}
		Minimum = num5;
		Maximum = num6;
		Variance = (num - num2 * num2 / (double)num7) / (double)(num7 - 1);
		StandardDeviation = Math.Sqrt(Variance);
		if (Variance != 0.0)
		{
			if (num7 > 2)
			{
				Skewness = (double)num7 / (double)((num7 - 1) * (num7 - 2)) * (num3 / (Variance * StandardDeviation));
			}
			if (num7 > 3)
			{
				Kurtosis = (double)num7 * (double)(num7 + 1) / (double)((num7 - 1) * (num7 - 2) * (num7 - 3)) * (num4 / (Variance * Variance)) - 3.0 * (double)(num7 - 1) * (double)(num7 - 1) / (double)((num7 - 2) * (num7 - 3));
			}
		}
	}

	private void ComputeHA(IEnumerable<double> data)
	{
		Mean = data.Mean();
		decimal num = (decimal)Mean;
		decimal num2 = 0m;
		decimal num3 = 0m;
		decimal num4 = 0m;
		decimal num5 = 0m;
		decimal num6 = decimal.MaxValue;
		decimal num7 = decimal.MinValue;
		int num8 = 0;
		foreach (double datum in data)
		{
			decimal num9 = (decimal)datum;
			decimal num10 = num9 - num;
			decimal num11 = num10 * num10;
			num3 += num10;
			num2 += num11;
			num11 *= num10;
			num4 += num11;
			num11 *= num10;
			num5 += num11;
			if (num6 > num9)
			{
				num6 = num9;
			}
			if (num7 < num9)
			{
				num7 = num9;
			}
			num8++;
		}
		Count = num8;
		Minimum = (double)num6;
		Maximum = (double)num7;
		Variance = (double)(num2 - num3 * num3 / (decimal)num8) / (double)(num8 - 1);
		StandardDeviation = Math.Sqrt(Variance);
		if (Variance != 0.0)
		{
			if (num8 > 2)
			{
				Skewness = (double)num8 / (double)((num8 - 1) * (num8 - 2)) * ((double)num4 / (Variance * StandardDeviation));
			}
			if (num8 > 3)
			{
				Kurtosis = (double)num8 * (double)(num8 + 1) / (double)((num8 - 1) * (num8 - 2) * (num8 - 3)) * ((double)num5 / (Variance * Variance)) - 3.0 * (double)(num8 - 1) * (double)(num8 - 1) / (double)((num8 - 2) * (num8 - 3));
			}
		}
	}

	private void ComputeHA(IEnumerable<double?> data)
	{
		Mean = data.Mean();
		decimal num = (decimal)Mean;
		decimal num2 = 0m;
		decimal num3 = 0m;
		decimal num4 = 0m;
		decimal num5 = 0m;
		decimal num6 = decimal.MaxValue;
		decimal num7 = decimal.MinValue;
		int num8 = 0;
		foreach (double? datum in data)
		{
			decimal? num9 = (decimal?)datum;
			if (num9.HasValue)
			{
				decimal num10 = num9.Value - num;
				decimal num11 = num10 * num10;
				num3 += num10;
				num2 += num11;
				num11 *= num10;
				num4 += num11;
				num11 *= num10;
				num5 += num11;
				decimal value = num6;
				decimal? num12 = num9;
				if ((decimal?)value > num12)
				{
					num6 = num9.Value;
				}
				decimal value2 = num7;
				decimal? num13 = num9;
				if ((decimal?)value2 < num13)
				{
					num7 = num9.Value;
				}
				num8++;
			}
		}
		Count = num8;
		if (num8 <= 0)
		{
			return;
		}
		Minimum = (double)num6;
		Maximum = (double)num7;
		Variance = (double)(num2 - num3 * num3 / (decimal)num8) / (double)(num8 - 1);
		StandardDeviation = Math.Sqrt(Variance);
		if (Variance != 0.0)
		{
			if (num8 > 2)
			{
				Skewness = (double)num8 / (double)((num8 - 1) * (num8 - 2)) * ((double)num4 / (Variance * StandardDeviation));
			}
			if (num8 > 3)
			{
				Kurtosis = (double)num8 * (double)(num8 + 1) / (double)((num8 - 1) * (num8 - 2) * (num8 - 3)) * ((double)num5 / (Variance * Variance)) - 3.0 * (double)(num8 - 1) * (double)(num8 - 1) / (double)((num8 - 2) * (num8 - 3));
			}
		}
	}
}
