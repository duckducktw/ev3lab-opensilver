using System;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Statistics.Mcmc;

public class RejectionSampler<T> : McmcSampler<T>
{
	private readonly Density<T> mPdfP;

	private readonly Density<T> mPdfQ;

	private readonly GlobalProposalSampler<T> mProposal;

	public RejectionSampler(Density<T> pdfP, Density<T> pdfQ, GlobalProposalSampler<T> proposal)
	{
		mPdfP = pdfP;
		mPdfQ = pdfQ;
		mProposal = proposal;
	}

	public override T Sample()
	{
		T val;
		double num2;
		double num3;
		do
		{
			val = mProposal();
			double num = mPdfQ(val);
			num2 = mPdfP(val);
			num3 = RandomSource.NextDouble() * num;
			mSamples++;
			if (num < num2)
			{
				throw new ArgumentOutOfRangeException(Resources.ProposalDistributionNoUpperBound);
			}
		}
		while (!(num3 < num2));
		mAccepts++;
		return val;
	}
}
