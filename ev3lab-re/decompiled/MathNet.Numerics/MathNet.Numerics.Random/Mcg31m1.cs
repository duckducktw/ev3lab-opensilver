using System;

namespace MathNet.Numerics.Random;

public class Mcg31m1 : AbstractRandomNumberGenerator
{
	private const ulong _modulus = 2147483647uL;

	private const ulong _multiplier = 1132489760uL;

	private const double _reciprocal = 4.656612875245797E-10;

	private ulong _xn;

	public Mcg31m1()
		: this((int)DateTime.Now.Ticks)
	{
	}

	public Mcg31m1(bool threadSafe)
		: this((int)DateTime.Now.Ticks, threadSafe)
	{
	}

	public Mcg31m1(int seed)
		: this(seed, Control.ThreadSafeRandomNumberGenerators)
	{
	}

	public Mcg31m1(int seed, bool threadSafe)
		: base(threadSafe)
	{
		if (seed == 0)
		{
			seed = 1;
		}
		_xn = (ulong)(uint)seed % 2147483647uL;
	}

	protected override double DoSample()
	{
		double result = (double)_xn * 4.656612875245797E-10;
		_xn = _xn * 1132489760 % int.MaxValue;
		return result;
	}
}
