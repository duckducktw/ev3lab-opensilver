using System;
using System.Numerics;
using MathNet.Numerics.NumberTheory;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.IntegralTransforms.Algorithms;

public class DiscreteFourierTransform
{
	private static void Radix2Reorder<T>(T[] samples)
	{
		int num = 0;
		for (int i = 0; i < samples.Length - 1; i++)
		{
			if (i < num)
			{
				T val = samples[i];
				samples[i] = samples[num];
				samples[num] = val;
			}
			int num2 = samples.Length;
			do
			{
				num2 >>= 1;
				num ^= num2;
			}
			while ((num & num2) == 0);
		}
	}

	private static void Radix2Step(Complex[] samples, int exponentSign, int levelSize, int k)
	{
		double num = (double)(exponentSign * k) * Math.PI / (double)levelSize;
		Complex complex = new Complex(Math.Cos(num), Math.Sin(num));
		int num2 = levelSize << 1;
		for (int i = k; i < samples.Length; i += num2)
		{
			Complex complex2 = samples[i];
			Complex complex3 = complex * samples[i + levelSize];
			ref Complex reference = ref samples[i];
			reference = complex2 + complex3;
			ref Complex reference2 = ref samples[i + levelSize];
			reference2 = complex2 - complex3;
		}
	}

	internal static void Radix2(Complex[] samples, int exponentSign)
	{
		if (!samples.Length.IsPowerOfTwo())
		{
			throw new ArgumentException(Resources.ArgumentPowerOfTwo);
		}
		Radix2Reorder(samples);
		for (int num = 1; num < samples.Length; num *= 2)
		{
			for (int i = 0; i < num; i++)
			{
				Radix2Step(samples, exponentSign, num, i);
			}
		}
	}

	internal static void Radix2Parallel(Complex[] samples, int exponentSign)
	{
		if (!samples.Length.IsPowerOfTwo())
		{
			throw new ArgumentException(Resources.ArgumentPowerOfTwo);
		}
		Radix2Reorder(samples);
		for (int num = 1; num < samples.Length; num *= 2)
		{
			int size = num;
			CommonParallel.For(0, size, (int index) =>
			{
				Radix2Step(samples, exponentSign, size, index);
			});
		}
	}

	public void Radix2Forward(Complex[] samples, FourierOptions options)
	{
		Radix2Parallel(samples, SignByOptions(options));
		ForwardScaleByOptions(options, samples);
	}

	public void Radix2Inverse(Complex[] samples, FourierOptions options)
	{
		Radix2Parallel(samples, -SignByOptions(options));
		InverseScaleByOptions(options, samples);
	}

	internal static Complex[] Naive(Complex[] samples, int exponentSign)
	{
		double w0 = (double)exponentSign * (Math.PI * 2.0) / (double)samples.Length;
		Complex[] spectrum = new Complex[samples.Length];
		CommonParallel.For(0, samples.Length, (int index) =>
		{
			double num = w0 * (double)index;
			Complex zero = Complex.Zero;
			for (int i = 0; i < samples.Length; i++)
			{
				double num2 = (double)i * num;
				zero += samples[i] * new Complex(Math.Cos(num2), Math.Sin(num2));
			}
			spectrum[index] = zero;
		});
		return spectrum;
	}

	public Complex[] NaiveForward(Complex[] timeSpace, FourierOptions options)
	{
		Complex[] array = Naive(timeSpace, SignByOptions(options));
		ForwardScaleByOptions(options, array);
		return array;
	}

	public Complex[] NaiveInverse(Complex[] frequencySpace, FourierOptions options)
	{
		Complex[] array = Naive(frequencySpace, -SignByOptions(options));
		InverseScaleByOptions(options, array);
		return array;
	}

	private static int SignByOptions(FourierOptions options)
	{
		if ((options & FourierOptions.InverseExponent) != FourierOptions.InverseExponent)
		{
			return -1;
		}
		return 1;
	}

	private static void ForwardScaleByOptions(FourierOptions options, Complex[] samples)
	{
		if ((options & FourierOptions.NoScaling) != FourierOptions.NoScaling && (options & FourierOptions.AsymmetricScaling) != FourierOptions.AsymmetricScaling)
		{
			double num = Math.Sqrt(1.0 / (double)samples.Length);
			for (int i = 0; i < samples.Length; i++)
			{
				samples[i] *= (Complex)num;
			}
		}
	}

	private static void InverseScaleByOptions(FourierOptions options, Complex[] samples)
	{
		if ((options & FourierOptions.NoScaling) != FourierOptions.NoScaling)
		{
			double num = 1.0 / (double)samples.Length;
			if ((options & FourierOptions.AsymmetricScaling) != FourierOptions.AsymmetricScaling)
			{
				num = Math.Sqrt(num);
			}
			for (int i = 0; i < samples.Length; i++)
			{
				samples[i] *= (Complex)num;
			}
		}
	}

	private static Complex[] BluesteinSequence(int n)
	{
		double num = Math.PI / (double)n;
		Complex[] array = new Complex[n];
		for (int i = 0; i < array.Length; i++)
		{
			double num2 = num * (double)(i * i);
			ref Complex reference = ref array[i];
			reference = new Complex(Math.Cos(num2), Math.Sin(num2));
		}
		return array;
	}

	private static void BluesteinConvolutionParallel(Complex[] samples)
	{
		int n = samples.Length;
		Complex[] sequence = BluesteinSequence(n);
		int m = ((n << 1) - 1).CeilingToPowerOfTwo();
		Complex[] b = new Complex[m];
		Complex[] a = new Complex[m];
		CommonParallel.Invoke(() =>
		{
			for (int i = 0; i < n; i++)
			{
				ref Complex reference2 = ref b[i];
				reference2 = sequence[i];
			}
			for (int j = m - n + 1; j < b.Length; j++)
			{
				ref Complex reference3 = ref b[j];
				reference3 = sequence[m - j];
			}
			Radix2(b, -1);
		}, () =>
		{
			for (int i = 0; i < samples.Length; i++)
			{
				ref Complex reference2 = ref a[i];
				reference2 = sequence[i].Conjugate() * samples[i];
			}
			Radix2(a, -1);
		});
		for (int num = 0; num < a.Length; num++)
		{
			a[num] *= b[num];
		}
		Radix2Parallel(a, 1);
		double num2 = 1.0 / (double)m;
		for (int num3 = 0; num3 < samples.Length; num3++)
		{
			ref Complex reference = ref samples[num3];
			reference = num2 * sequence[num3].Conjugate() * a[num3];
		}
	}

	private static void SwapRealImaginary(Complex[] samples)
	{
		for (int i = 0; i < samples.Length; i++)
		{
			ref Complex reference = ref samples[i];
			reference = new Complex(samples[i].Imaginary, samples[i].Real);
		}
	}

	internal static void Bluestein(Complex[] samples, int exponentSign)
	{
		int number = samples.Length;
		if (number.IsPowerOfTwo())
		{
			Radix2(samples, exponentSign);
			return;
		}
		if (exponentSign == 1)
		{
			SwapRealImaginary(samples);
		}
		BluesteinConvolutionParallel(samples);
		if (exponentSign == 1)
		{
			SwapRealImaginary(samples);
		}
	}

	public void BluesteinForward(Complex[] samples, FourierOptions options)
	{
		Bluestein(samples, SignByOptions(options));
		ForwardScaleByOptions(options, samples);
	}

	public void BluesteinInverse(Complex[] samples, FourierOptions options)
	{
		Bluestein(samples, -SignByOptions(options));
		InverseScaleByOptions(options, samples);
	}
}
