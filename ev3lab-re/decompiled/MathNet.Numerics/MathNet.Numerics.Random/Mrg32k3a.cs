using System;

namespace MathNet.Numerics.Random;

public class Mrg32k3a : AbstractRandomNumberGenerator
{
	private const double _a12 = 1403580.0;

	private const double _a13 = 810728.0;

	private const double _a21 = 527612.0;

	private const double _a23 = 1370589.0;

	private const double _modulus1 = 4294967087.0;

	private const double _modulus2 = 4294944443.0;

	private const double _reciprocal = 2.328306549837829E-10;

	private double _xn1 = 1.0;

	private double _xn2 = 1.0;

	private double _xn3;

	private double _yn1 = 1.0;

	private double _yn2 = 1.0;

	private double _yn3 = 1.0;

	public Mrg32k3a()
		: this((int)DateTime.Now.Ticks)
	{
	}

	public Mrg32k3a(bool threadSafe)
		: this((int)DateTime.Now.Ticks, threadSafe)
	{
	}

	public Mrg32k3a(int seed)
		: this(seed, Control.ThreadSafeRandomNumberGenerators)
	{
	}

	public Mrg32k3a(int seed, bool threadSafe)
		: base(threadSafe)
	{
		if (seed == 0)
		{
			seed = 1;
		}
		_xn3 = (uint)seed;
	}

	protected override double DoSample()
	{
		double num = 1403580.0 * _xn2 - 810728.0 * _xn3;
		double num2 = (long)(num / 4294967087.0);
		num -= num2 * 4294967087.0;
		if (num < 0.0)
		{
			num += 4294967087.0;
		}
		double num3 = 527612.0 * _yn1 - 1370589.0 * _yn3;
		num2 = (long)(num3 / 4294944443.0);
		num3 -= num2 * 4294944443.0;
		if (num3 < 0.0)
		{
			num3 += 4294944443.0;
		}
		_xn3 = _xn2;
		_xn2 = _xn1;
		_xn1 = num;
		_yn3 = _yn2;
		_yn2 = _yn1;
		_yn1 = num3;
		if (num <= num3)
		{
			return (num - num3 + 4294967087.0) * 2.328306549837829E-10;
		}
		return (num - num3) * 2.328306549837829E-10;
	}
}
