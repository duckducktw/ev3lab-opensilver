using System.Numerics;
using MathNet.Numerics.IntegralTransforms.Algorithms;

namespace MathNet.Numerics.IntegralTransforms;

public static class Transform
{
	private static readonly DiscreteFourierTransform _dft = new DiscreteFourierTransform();

	public static void FourierForward(Complex[] samples)
	{
		_dft.BluesteinForward(samples, FourierOptions.Default);
	}

	public static void FourierForward(Complex[] samples, FourierOptions options)
	{
		_dft.BluesteinForward(samples, options);
	}

	public static void FourierInverse(Complex[] samples)
	{
		_dft.BluesteinInverse(samples, FourierOptions.Default);
	}

	public static void FourierInverse(Complex[] samples, FourierOptions options)
	{
		_dft.BluesteinInverse(samples, options);
	}
}
