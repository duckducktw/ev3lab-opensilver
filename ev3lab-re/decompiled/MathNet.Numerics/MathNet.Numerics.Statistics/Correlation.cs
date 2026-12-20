using System;
using System.Collections.Generic;

namespace MathNet.Numerics.Statistics;

public static class Correlation
{
	public static double Pearson(IEnumerable<double> dataA, IEnumerable<double> dataB)
	{
		int num = 0;
		double num2 = 0.0;
		double num3 = dataA.Mean();
		double num4 = dataB.Mean();
		double num5 = dataA.StandardDeviation();
		double num6 = dataB.StandardDeviation();
		IEnumerator<double> enumerator = dataA.GetEnumerator();
		IEnumerator<double> enumerator2 = dataB.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (!enumerator2.MoveNext())
			{
				throw new ArgumentOutOfRangeException("Datasets dataA and dataB need to have the same length.");
			}
			num++;
			num2 += (enumerator.Current - num3) * (enumerator2.Current - num4) / (num5 * num6);
		}
		if (enumerator2.MoveNext())
		{
			throw new ArgumentOutOfRangeException("Datasets dataA and dataB need to have the same length.");
		}
		return num2 / (double)(num - 1);
	}
}
