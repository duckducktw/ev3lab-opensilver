using System;

namespace MathNet.Numerics.Random;

public class Mcg59 : AbstractRandomNumberGenerator
{
	private const double _reciprocal = 1.734723475976807E-18;

	private const ulong _modulus = 576460752303423488uL;

	private const ulong _multiplier = 302875106592253uL;

	private ulong _xn;

	public Mcg59()
		: this((int)DateTime.Now.Ticks)
	{
	}

	public Mcg59(bool threadSafe)
		: this((int)DateTime.Now.Ticks, threadSafe)
	{
	}

	public Mcg59(int seed)
		: this(seed, Control.ThreadSafeRandomNumberGenerators)
	{
	}

	public Mcg59(int seed, bool threadSafe)
		: base(threadSafe)
	{
		if (seed == 0)
		{
			seed = 1;
		}
		_xn = (ulong)(uint)seed % 576460752303423488uL;
	}

	protected override double DoSample()
	{
		double result = (double)_xn * 1.734723475976807E-18;
		_xn = _xn * 302875106592253L % 576460752303423488L;
		return result;
	}
}
