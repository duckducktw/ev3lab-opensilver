using System;

namespace MathNet.Numerics.Random;

public class WH2006 : AbstractRandomNumberGenerator
{
	private const uint _modw = 2147483123u;

	private const double _modw_recip = 4.656614011489952E-10;

	private const uint _modx = 2147483579u;

	private const double _modx_recip = 4.656613022697298E-10;

	private const uint _mody = 2147483543u;

	private const double _mody_recip = 4.65661310075986E-10;

	private const uint _modz = 2147483423u;

	private const double _modz_recip = 4.656613360968421E-10;

	private ulong _wn = 1uL;

	private ulong _xn;

	private ulong _yn = 1uL;

	private ulong _zn = 1uL;

	public WH2006()
		: this((int)DateTime.Now.Ticks)
	{
	}

	public WH2006(bool threadSafe)
		: this((int)DateTime.Now.Ticks, threadSafe)
	{
	}

	public WH2006(int seed)
		: this(seed, Control.ThreadSafeRandomNumberGenerators)
	{
	}

	public WH2006(int seed, bool threadSafe)
		: base(threadSafe)
	{
		if (seed == 0)
		{
			seed = 1;
		}
		_xn = (uint)seed % 2147483579u;
	}

	protected override double DoSample()
	{
		_xn = 11600 * _xn % 2147483579;
		_yn = 47003 * _yn % 2147483543;
		_zn = 23000 * _zn % 2147483423;
		_wn = 33000 * _wn % 2147483123;
		double num = (double)_xn * 4.656613022697298E-10 + (double)_yn * 4.65661310075986E-10 + (double)_zn * 4.656613360968421E-10 + (double)_wn * 4.656614011489952E-10;
		return num - (double)(int)num;
	}
}
