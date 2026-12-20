using System;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Statistics.Mcmc;

public class UnivariateSliceSampler : McmcSampler<double>
{
	private readonly DensityLn<double> mPdfLnP;

	private double mCurrent;

	private double mCurrentDensityLn;

	private int mBurnInterval;

	private double mScale;

	public int BurnInterval
	{
		get
		{
			return mBurnInterval;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException(Resources.ArgumentNotNegative);
			}
			mBurnInterval = value;
		}
	}

	public double Scale
	{
		get
		{
			return mScale;
		}
		set
		{
			if (value <= 0.0)
			{
				throw new ArgumentOutOfRangeException(Resources.ArgumentPositive);
			}
			mScale = value;
		}
	}

	public UnivariateSliceSampler(double x0, DensityLn<double> pdfLnP, double scale)
		: this(x0, pdfLnP, 0, scale)
	{
	}

	public UnivariateSliceSampler(double x0, DensityLn<double> pdfLnP, int burnInterval, double scale)
	{
		mCurrent = x0;
		mCurrentDensityLn = pdfLnP(x0);
		mPdfLnP = pdfLnP;
		Scale = scale;
		BurnInterval = burnInterval;
		Burn(BurnInterval);
	}

	private void Burn(int n)
	{
		for (int i = 0; i < n; i++)
		{
			double num = mCurrent;
			double num2 = mCurrent;
			double num3 = mCurrent;
			double num4 = Math.Log(RandomSource.NextDouble()) + mCurrentDensityLn;
			double num5 = RandomSource.NextDouble();
			num = mCurrent - num5 * Scale;
			num2 = mCurrent + (1.0 - num5) * Scale;
			while (mPdfLnP(num) > num4)
			{
				num -= Scale;
			}
			for (; mPdfLnP(num2) > num4; num2 += Scale)
			{
			}
			while (true)
			{
				num3 = RandomSource.NextDouble() * (num2 - num) + num;
				mCurrentDensityLn = mPdfLnP(num3);
				if (mCurrentDensityLn > num4)
				{
					break;
				}
				if (num3 > mCurrent)
				{
					num2 = num3;
				}
				else
				{
					num = num3;
				}
			}
			mCurrent = num3;
			mAccepts++;
			mSamples++;
		}
	}

	public override double Sample()
	{
		Burn(BurnInterval + 1);
		return mCurrent;
	}
}
