using System;
using System.Collections.Generic;
using MathNet.Numerics.Distributions;

namespace MathNet.Numerics.Signals;

public static class SignalGenerator
{
	public static T[] ChebyshevNodesFirstKind<T>(Func<double, T> function, double intervalBegin, double intervalEnd, int sampleCount)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		if (sampleCount < 1)
		{
			throw new ArgumentOutOfRangeException("sampleCount");
		}
		double num = 0.5 * (intervalBegin + intervalEnd);
		double num2 = 0.5 * (intervalEnd - intervalBegin);
		double num3 = Math.PI / (double)(2 * sampleCount);
		T[] array = new T[sampleCount];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = function(num + num2 * Math.Cos((double)(2 * i + 1) * num3));
		}
		return array;
	}

	public static T[] ChebyshevNodesSecondKind<T>(Func<double, T> function, double intervalBegin, double intervalEnd, int sampleCount)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		if (sampleCount < 1)
		{
			throw new ArgumentOutOfRangeException("sampleCount");
		}
		double num = 0.5 * (intervalBegin + intervalEnd);
		double num2 = 0.5 * (intervalEnd - intervalBegin);
		double num3 = Math.PI / (double)(sampleCount + 1);
		T[] array = new T[sampleCount];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = function(num + num2 * Math.Cos((double)(i + 1) * num3));
		}
		return array;
	}

	public static T[] EquidistantInterval<T>(Func<double, T> function, double intervalBegin, double intervalEnd, int sampleCount)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		if (sampleCount < 0)
		{
			throw new ArgumentOutOfRangeException("sampleCount");
		}
		switch (sampleCount)
		{
		case 0:
			return new T[0];
		case 1:
			return new T[1] { function(0.5 * (intervalBegin + intervalEnd)) };
		default:
		{
			T[] array = new T[sampleCount];
			double num = (intervalEnd - intervalBegin) / (double)(sampleCount - 1);
			double num2 = intervalBegin;
			for (int i = 0; i < array.Length - 1; i++)
			{
				array[i] = function(num2);
				num2 += num;
			}
			array[^1] = function(intervalEnd);
			return array;
		}
		}
	}

	public static T[] EquidistantInterval<T>(Func<double, T> function, double intervalBegin, double intervalEnd, int sampleCount, out double[] samplePoints)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		if (sampleCount < 0)
		{
			throw new ArgumentOutOfRangeException("sampleCount");
		}
		switch (sampleCount)
		{
		case 0:
			samplePoints = new double[0];
			return new T[0];
		case 1:
			samplePoints = new double[1] { 0.5 * (intervalBegin + intervalEnd) };
			return new T[1] { function(samplePoints[0]) };
		default:
		{
			T[] array = new T[sampleCount];
			samplePoints = new double[sampleCount];
			double num = (intervalEnd - intervalBegin) / (double)(sampleCount - 1);
			double num2 = intervalBegin;
			for (int i = 0; i < array.Length - 1; i++)
			{
				samplePoints[i] = num2;
				array[i] = function(num2);
				num2 += num;
			}
			samplePoints[samplePoints.Length - 1] = intervalEnd;
			array[^1] = function(intervalEnd);
			return array;
		}
		}
	}

	public static T[] EquidistantPeriodic<T>(Func<double, T> function, double periodLength, double periodOffset, int sampleCount)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		if (sampleCount < 1)
		{
			throw new ArgumentOutOfRangeException("sampleCount");
		}
		T[] array = new T[sampleCount];
		double num = periodLength / (double)sampleCount;
		double num2 = periodOffset;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = function(num2);
			num2 += num;
		}
		return array;
	}

	public static T[] EquidistantPeriodic<T>(Func<double, T> function, double periodLength, double periodOffset, int sampleCount, out double[] samplePoints)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		if (sampleCount < 1)
		{
			throw new ArgumentOutOfRangeException("sampleCount");
		}
		T[] array = new T[sampleCount];
		samplePoints = new double[sampleCount];
		double num = periodLength / (double)sampleCount;
		double num2 = periodOffset;
		for (int i = 0; i < array.Length; i++)
		{
			samplePoints[i] = num2;
			array[i] = function(num2);
			num2 += num;
		}
		return array;
	}

	public static T[] EquidistantStartingAt<T>(Func<double, T> function, double start, double step, int sampleCount)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		if (sampleCount < 0)
		{
			throw new ArgumentOutOfRangeException("sampleCount");
		}
		T[] array = new T[sampleCount];
		double num = start;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = function(num);
			num += step;
		}
		return array;
	}

	public static T[] EquidistantStartingAt<T>(Func<double, T> function, double start, double step, int sampleCount, out double[] samplePoints)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		if (sampleCount < 0)
		{
			throw new ArgumentOutOfRangeException("sampleCount");
		}
		T[] array = new T[sampleCount];
		samplePoints = new double[sampleCount];
		double num = start;
		for (int i = 0; i < array.Length; i++)
		{
			samplePoints[i] = num;
			array[i] = function(num);
			num += step;
		}
		return array;
	}

	public static IEnumerable<T> EquidistantContinuous<T>(Func<double, T> function, double start, double step)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		double current = start;
		while (true)
		{
			yield return function(current);
			current += step;
		}
	}

	public static Func<int, T> EquidistantToFunction<T>(Func<double, T> function, double start, double step)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		return (int k) => function(start + (double)k * step);
	}

	public static T[] Random<T>(Func<double, T> function, IContinuousDistribution distribution, int sampleCount)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		if (object.ReferenceEquals(distribution, null))
		{
			throw new ArgumentNullException("distribution");
		}
		if (sampleCount < 0)
		{
			throw new ArgumentOutOfRangeException("sampleCount");
		}
		T[] array = new T[sampleCount];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = function(distribution.Sample());
		}
		return array;
	}

	public static T[] Random<T>(Func<double, T> function, IContinuousDistribution distribution, int sampleCount, out double[] samplePoints)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		if (object.ReferenceEquals(distribution, null))
		{
			throw new ArgumentNullException("distribution");
		}
		if (sampleCount < 0)
		{
			throw new ArgumentOutOfRangeException("sampleCount");
		}
		T[] array = new T[sampleCount];
		samplePoints = new double[sampleCount];
		for (int i = 0; i < array.Length; i++)
		{
			double num = distribution.Sample();
			samplePoints[i] = num;
			array[i] = function(num);
		}
		return array;
	}

	public static T[] Random<T>(Func<double, double, T> function, IContinuousDistribution distribution, int sampleCount)
	{
		if (object.ReferenceEquals(function, null))
		{
			throw new ArgumentNullException("function");
		}
		if (object.ReferenceEquals(distribution, null))
		{
			throw new ArgumentNullException("distribution");
		}
		if (sampleCount < 0)
		{
			throw new ArgumentOutOfRangeException("sampleCount");
		}
		T[] array = new T[sampleCount];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = function(distribution.Sample(), distribution.Sample());
		}
		return array;
	}
}
