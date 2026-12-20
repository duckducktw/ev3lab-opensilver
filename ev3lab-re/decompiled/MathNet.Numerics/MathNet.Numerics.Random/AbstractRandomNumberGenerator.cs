using System;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Random;

public abstract class AbstractRandomNumberGenerator : System.Random
{
	private delegate double SampleMethod();

	private readonly SampleMethod _sampleMethod;

	private readonly object _lock = new object();

	protected AbstractRandomNumberGenerator()
		: this(Control.ThreadSafeRandomNumberGenerators)
	{
	}

	protected AbstractRandomNumberGenerator(bool threadSafe)
	{
		_sampleMethod = (threadSafe ? new SampleMethod(ThreadSafeSample) : new SampleMethod(DoSample));
	}

	public double[] NextDouble(int n)
	{
		if (n < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive);
		}
		double[] array = new double[n];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Sample();
		}
		return array;
	}

	public override int Next()
	{
		return (int)(Sample() * 2147483647.0);
	}

	public override int Next(int maxValue)
	{
		if (maxValue <= 0)
		{
			throw new ArgumentOutOfRangeException(Resources.ArgumentMustBePositive);
		}
		return (int)(Sample() * (double)maxValue);
	}

	public override int Next(int minValue, int maxValue)
	{
		if (minValue > maxValue)
		{
			throw new ArgumentOutOfRangeException(Resources.ArgumentMinValueGreaterThanMaxValue);
		}
		return (int)(Sample() * (double)(maxValue - minValue)) + minValue;
	}

	public override void NextBytes(byte[] buffer)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		for (int i = 0; i < buffer.Length; i++)
		{
			buffer[i] = (byte)(Next() % 256);
		}
	}

	protected override double Sample()
	{
		return _sampleMethod();
	}

	private double ThreadSafeSample()
	{
		lock (_lock)
		{
			return DoSample();
		}
	}

	protected abstract double DoSample();
}
