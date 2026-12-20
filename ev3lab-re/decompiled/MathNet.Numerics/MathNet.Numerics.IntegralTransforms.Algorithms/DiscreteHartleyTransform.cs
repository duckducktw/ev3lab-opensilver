using System;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.IntegralTransforms.Algorithms;

public class DiscreteHartleyTransform
{
	internal static double[] Naive(double[] samples)
	{
		double w0 = Math.PI * 2.0 / (double)samples.Length;
		double[] spectrum = new double[samples.Length];
		CommonParallel.For(0, samples.Length, (int index) =>
		{
			double num = w0 * (double)index;
			double num2 = 0.0;
			for (int i = 0; i < samples.Length; i++)
			{
				double num3 = (double)i * num;
				num2 += samples[i] * 1.4142135623730951 * Math.Cos(num3 - Math.PI / 4.0);
			}
			spectrum[index] = num2;
		});
		return spectrum;
	}

	public double[] NaiveForward(double[] timeSpace, HartleyOptions options)
	{
		double[] array = Naive(timeSpace);
		ForwardScaleByOptions(options, array);
		return array;
	}

	public double[] NaiveInverse(double[] frequencySpace, HartleyOptions options)
	{
		double[] array = Naive(frequencySpace);
		InverseScaleByOptions(options, array);
		return array;
	}

	private static void ForwardScaleByOptions(HartleyOptions options, double[] samples)
	{
		if ((options & HartleyOptions.NoScaling) != HartleyOptions.NoScaling && (options & HartleyOptions.AsymmetricScaling) != HartleyOptions.AsymmetricScaling)
		{
			double num = Math.Sqrt(1.0 / (double)samples.Length);
			for (int i = 0; i < samples.Length; i++)
			{
				samples[i] *= num;
			}
		}
	}

	private static void InverseScaleByOptions(HartleyOptions options, double[] samples)
	{
		if ((options & HartleyOptions.NoScaling) != HartleyOptions.NoScaling)
		{
			double num = 1.0 / (double)samples.Length;
			if ((options & HartleyOptions.AsymmetricScaling) != HartleyOptions.AsymmetricScaling)
			{
				num = Math.Sqrt(num);
			}
			for (int i = 0; i < samples.Length; i++)
			{
				samples[i] *= num;
			}
		}
	}
}
