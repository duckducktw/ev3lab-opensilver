using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Statistics;

public static class Statistics
{
	public static double Mean(this IEnumerable<double> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		double num = 0.0;
		ulong num2 = 0uL;
		foreach (double datum in data)
		{
			double num3 = datum;
			num += (num3 - num) / (double)(++num2);
		}
		return num;
	}

	public static double Mean(this IEnumerable<double?> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		double num = 0.0;
		ulong num2 = 0uL;
		foreach (double? datum in data)
		{
			if (datum.HasValue)
			{
				num += (datum.Value - num) / (double)(++num2);
			}
		}
		return num;
	}

	public static double Variance(this IEnumerable<double> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		double num = 0.0;
		double num2 = 0.0;
		ulong num3 = 0uL;
		IEnumerator<double> enumerator = data.GetEnumerator();
		if (enumerator.MoveNext())
		{
			num3++;
			num2 = enumerator.Current;
		}
		while (enumerator.MoveNext())
		{
			num3++;
			double current = enumerator.Current;
			num2 += current;
			double num4 = (double)num3 * current - num2;
			num += num4 * num4 / (double)(num3 * (num3 - 1));
		}
		return num / (double)(num3 - 1);
	}

	public static double Variance(this IEnumerable<double?> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		double num = 0.0;
		double num2 = 0.0;
		ulong num3 = 0uL;
		IEnumerator<double?> enumerator = data.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.HasValue)
			{
				num3++;
				num2 = enumerator.Current.Value;
				break;
			}
		}
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.HasValue)
			{
				num3++;
				double value = enumerator.Current.Value;
				num2 += value;
				double num4 = (double)num3 * value - num2;
				num += num4 * num4 / (double)(num3 * (num3 - 1));
			}
		}
		return num / (double)(num3 - 1);
	}

	public static double PopulationVariance(this IEnumerable<double> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		double num = 0.0;
		double num2 = 0.0;
		ulong num3 = 0uL;
		IEnumerator<double> enumerator = data.GetEnumerator();
		if (enumerator.MoveNext())
		{
			num3++;
			num2 = enumerator.Current;
		}
		while (enumerator.MoveNext())
		{
			num3++;
			double current = enumerator.Current;
			num2 += current;
			double num4 = (double)num3 * current - num2;
			num += num4 * num4 / (double)(num3 * (num3 - 1));
		}
		return num / (double)num3;
	}

	public static double PopulationVariance(this IEnumerable<double?> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		double num = 0.0;
		double num2 = 0.0;
		ulong num3 = 0uL;
		IEnumerator<double?> enumerator = data.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.HasValue)
			{
				num3++;
				num2 = enumerator.Current.Value;
				break;
			}
		}
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.HasValue)
			{
				num3++;
				double value = enumerator.Current.Value;
				num2 += value;
				double num4 = (double)num3 * value - num2;
				num += num4 * num4 / (double)(num3 * (num3 - 1));
			}
		}
		return num / (double)num3;
	}

	public static double StandardDeviation(this IEnumerable<double> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		return Math.Sqrt(data.Variance());
	}

	public static double StandardDeviation(this IEnumerable<double?> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		return Math.Sqrt(data.Variance());
	}

	public static double PopulationStandardDeviation(this IEnumerable<double> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		return Math.Sqrt(data.PopulationVariance());
	}

	public static double PopulationStandardDeviation(this IEnumerable<double?> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		return Math.Sqrt(data.PopulationVariance());
	}

	public static double Minimum(this IEnumerable<double?> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		double num = double.MaxValue;
		ulong num2 = 0uL;
		foreach (double? datum in data)
		{
			if (datum.HasValue)
			{
				num = Math.Min(num, datum.Value);
				num2++;
			}
		}
		if (num2 == 0)
		{
			throw new ArgumentException(Resources.CollectionEmpty, "data");
		}
		return num;
	}

	public static double Maximum(this IEnumerable<double?> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		double num = double.MinValue;
		ulong num2 = 0uL;
		foreach (double? datum in data)
		{
			if (datum.HasValue)
			{
				num = Math.Max(num, datum.Value);
				num2++;
			}
		}
		if (num2 == 0)
		{
			throw new ArgumentException(Resources.CollectionEmpty, "data");
		}
		return num;
	}

	public static double Minimum(this IEnumerable<double> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		double num = double.MaxValue;
		ulong num2 = 0uL;
		foreach (double datum in data)
		{
			double val = datum;
			num = Math.Min(num, val);
			num2++;
		}
		if (num2 == 0)
		{
			throw new ArgumentException(Resources.CollectionEmpty, "data");
		}
		return num;
	}

	public static double Maximum(this IEnumerable<double> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		double num = double.MinValue;
		ulong num2 = 0uL;
		foreach (double datum in data)
		{
			double val = datum;
			num = Math.Max(num, val);
			num2++;
		}
		if (num2 == 0)
		{
			throw new ArgumentException(Resources.CollectionEmpty, "data");
		}
		return num;
	}

	public static double Median(this IEnumerable<double> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		List<double> list = new List<double>(data);
		int num = list.Count / 2 + 1;
		if (list.Count % 2 == 0)
		{
			double num2 = OrderSelect(list, 0, list.Count - 1, num - 1);
			double num3 = OrderSelect(list, 0, list.Count - 1, num);
			return (num2 + num3) / 2.0;
		}
		return OrderSelect(list, 0, list.Count - 1, num);
	}

	public static double Median(this IEnumerable<double?> data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		List<double> list = new List<double>();
		foreach (double? datum in data)
		{
			if (datum.HasValue)
			{
				list.Add(datum.Value);
			}
		}
		if (list.Count == 0)
		{
			throw new ArgumentException(Resources.CollectionEmpty, "data");
		}
		return list.Median();
	}

	public static double OrderStatistic(IEnumerable<double> samples, int order)
	{
		if (order == 1)
		{
			return samples.Minimum();
		}
		List<double> list = new List<double>(samples);
		if (order < 1 || order > list.Count)
		{
			throw new ArgumentOutOfRangeException("order", Resources.ArgumentInIntervalXYInclusive);
		}
		if (order == list.Count)
		{
			return list.Maximum();
		}
		return OrderSelect(list, 0, list.Count - 1, order);
	}

	private static double OrderSelect(IList<double> samples, int left, int right, int order)
	{
		double num;
		while (true)
		{
			if (left == right)
			{
				return samples[left];
			}
			num = samples[right];
			int num2 = left - 1;
			for (int i = left; i <= right - 1; i++)
			{
				if (samples[i] <= num)
				{
					num2++;
					Sorting.Swap(samples, num2, i);
				}
			}
			Sorting.Swap(samples, num2 + 1, right);
			if (order == num2 - left + 2)
			{
				break;
			}
			if (order < num2 - left + 2)
			{
				right = num2;
				continue;
			}
			order = order - num2 + left - 2;
			left = num2 + 2;
		}
		return num;
	}
}
