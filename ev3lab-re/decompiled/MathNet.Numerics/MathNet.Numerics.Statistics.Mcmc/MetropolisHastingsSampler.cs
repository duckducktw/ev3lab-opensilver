using System;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Statistics.Mcmc;

public class MetropolisHastingsSampler<T> : McmcSampler<T>
{
	private readonly DensityLn<T> mPdfLnP;

	private readonly TransitionKernelLn<T> mKrnlQ;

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

	public MetropolisHastingsSampler(T x0, DensityLn<T> pdfLnP, TransitionKernelLn<T> krnlQ, LocalProposalSampler<T> proposal)
		: this(x0, pdfLnP, krnlQ, proposal, 0)
	{
	}

	public MetropolisHastingsSampler(T x0, DensityLn<T> pdfLnP, TransitionKernelLn<T> krnlQ, LocalProposalSampler<T> proposal, int burnInterval)
	{
		mCurrent = x0;
		mCurrentDensityLn = pdfLnP(x0);
		mPdfLnP = pdfLnP;
		mKrnlQ = krnlQ;
		mProposal = proposal;
		BurnInterval = burnInterval;
		Burn(BurnInterval);
	}

	private void Burn(int n)
	{
		for (int i = 0; i < n; i++)
		{
			T val = mProposal(mCurrent);
			double num = mPdfLnP(val);
			double num2 = mKrnlQ(val, mCurrent);
			double num3 = mKrnlQ(mCurrent, val);
			mSamples++;
			double num4 = Math.Min(0.0, num + num3 - mCurrentDensityLn - num2);
			if (num4 == 0.0)
			{
				mCurrent = val;
				mCurrentDensityLn = num;
				mAccepts++;
			}
			else if (Bernoulli.Sample(RandomSource, Math.Exp(num4)) == 1)
			{
				mCurrent = val;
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
