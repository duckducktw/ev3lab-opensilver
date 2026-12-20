using System;

namespace MathNet.Numerics.Statistics.Mcmc;

public abstract class McmcSampler<T>
{
	private System.Random mRandomNumberGenerator;

	protected int mAccepts;

	protected int mSamples;

	public System.Random RandomSource
	{
		get
		{
			return mRandomNumberGenerator;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			mRandomNumberGenerator = value;
		}
	}

	public double AcceptanceRate => (double)mAccepts / (double)mSamples;

	protected McmcSampler()
	{
		mAccepts = 0;
		mSamples = 0;
		RandomSource = new System.Random();
	}

	public abstract T Sample();

	public virtual T[] Sample(int n)
	{
		T[] array = new T[n];
		for (int i = 0; i < n; i++)
		{
			array[i] = Sample();
		}
		return array;
	}
}
