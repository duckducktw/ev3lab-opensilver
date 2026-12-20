using System;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Statistics.Mcmc;

public class MetropolisSampler<T> : McmcSampler<T>
{
	private readonly DensityLn<T> mPdfLnP;

	private readonly LocalProposalSampler<T> mProposal;

	private T mCurrent;

	private double mCurrentDensityLn;

	private int mBurnInterval;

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

	public MetropolisSampler(T x0, DensityLn<T> pdfLnP, LocalProposalSampler<T> proposal)
		: this(x0, pdfLnP, proposal, 0)
	{
	}

	public MetropolisSampler(T x0, DensityLn<T> pdfLnP, LocalProposalSampler<T> proposal, int burnInterval)
	{
		mCurrent = x0;
		mCurrentDensityLn = pdfLnP(x0);
		mPdfLnP = pdfLnP;
		mProposal = proposal;
		BurnInterval = burnInterval;
		Burn(BurnInterval);
	}

	private void Burn(int n)
	{
		for (int i = 0; i < n; i++)
		{
			T sample = mProposal(mCurrent);
			double num = mPdfLnP(sample);
			mSamples++;
			double num2 = Math.Min(0.0, num - mCurrentDensityLn);
			if (num2 == 0.0)
			{
				mCurrent = sample;
				mCurrentDensityLn = num;
				mAccepts++;
			}
			else if (Bernoulli.Sample(RandomSource, Math.Exp(num2)) == 1)
			{
				mCurrent = sample;
				mCurrentDensityLn = num;
				mAccepts++;
			}
		}
	}

	public override T Sample()
	{
		Burn(BurnInterval + 1);
		return mCurrent;
	}
}
