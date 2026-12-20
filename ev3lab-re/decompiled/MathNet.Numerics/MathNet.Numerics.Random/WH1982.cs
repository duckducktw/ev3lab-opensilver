using System;

namespace MathNet.Numerics.Random;

public class WH1982 : AbstractRandomNumberGenerator
{
	private const uint _modx = 30269u;

	private const double _modx_recip = 3.3037100664045725E-05;

	private const uint _mody = 30307u;

	private const double _mody_recip = 3.2995677566238825E-05;

	private const uint _modz = 30323u;

	private const double _modz_recip = 3.297826732183491E-05;

	private uint _xn;

	private uint _yn = 1u;

	private uint _zn = 1u;

	public WH1982()
		: this((int)DateTime.Now.Ticks)
	{
	}

	public WH1982(bool threadSafe)
		: this((int)DateTime.Now.Ticks, threadSafe)
	{
	}

	public WH1982(int seed)
		: this(seed, Control.ThreadSafeRandomNumberGenerators)
	{
	}

	public WH1982(int seed, bool threadSafe)
		: base(threadSafe)
	{
		if (seed == 0)
		{
			seed = 1;
		}
		_xn = (uint)seed % 30269u;
	}

	protected override double DoSample()
	{
		_xn = 171 * _xn % 30269;
		_yn = 172 * _yn % 30307;
		_zn = 170 * _zn % 30323;
		double num = (double)_xn * 3.3037100664045725E-05 + (double)_yn * 3.2995677566238825E-05 + (double)_zn * 3.297826732183491E-05;
		return num - (double)(int)num;
	}
}
