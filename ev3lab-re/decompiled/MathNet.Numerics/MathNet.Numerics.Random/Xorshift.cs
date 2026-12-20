using System;

namespace MathNet.Numerics.Random;

public class Xorshift : AbstractRandomNumberGenerator
{
	private const uint YSeed = 362436069u;

	private const uint ZSeed = 77465321u;

	private const uint ASeed = 916905990u;

	private const uint CSeed = 13579u;

	private const double UlongToDoubleMultiplier = 2.3283064365386963E-10;

	private ulong _x;

	private ulong _y;

	private ulong _z;

	private ulong _c;

	private ulong _a;

	public Xorshift()
		: this((int)DateTime.Now.Ticks)
	{
	}

	public Xorshift(long a, long c, long x1, long x2)
		: this((int)DateTime.Now.Ticks, a, c, x1, x2)
	{
	}

	public Xorshift(bool threadSafe)
		: this((int)DateTime.Now.Ticks, threadSafe)
	{
	}

	public Xorshift(bool threadSafe, long a, long c, long x1, long x2)
		: this((int)DateTime.Now.Ticks, threadSafe, a, c, x1, x2)
	{
	}

	public Xorshift(int seed)
		: this(seed, Control.ThreadSafeRandomNumberGenerators)
	{
	}

	public Xorshift(int seed, long a, long c, long x1, long x2)
		: this(seed, Control.ThreadSafeRandomNumberGenerators, a, c, x1, x2)
	{
	}

	public Xorshift(int seed, bool threadSafe)
		: base(threadSafe)
	{
		if (seed == 0)
		{
			seed = 1;
		}
		_x = (uint)seed;
		_y = 362436069uL;
		_z = 77465321uL;
		_c = 13579uL;
		_a = 916905990uL;
	}

	public Xorshift(int seed, bool threadSafe, long a, long c, long x1, long x2)
		: base(threadSafe)
	{
		if (seed == 0)
		{
			seed = 1;
		}
		if (a > c)
		{
			throw new ArgumentException("a must be less than c", "a");
		}
		_x = (uint)seed;
		_y = (ulong)x1;
		_z = (ulong)x2;
		_a = (ulong)a;
		_c = (ulong)c;
	}

	protected override double DoSample()
	{
		ulong num = _a * _x + _c;
		_x = _y;
		_y = _z;
		_c = num >> 32;
		_z = num & 0xFFFFFFFFu;
		return (double)_z * 2.3283064365386963E-10;
	}
}
