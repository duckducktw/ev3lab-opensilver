using System;

namespace MathNet.Numerics.Random;

public class MersenneTwister : AbstractRandomNumberGenerator, IDisposable
{
	private const uint _lower_mask = 2147483647u;

	private const int _m = 397;

	private const uint _matrix_a = 2567483615u;

	private const int _n = 624;

	private const double _reciprocal = 2.3283064370807974E-10;

	private const uint _upper_mask = 2147483648u;

	private static readonly uint[] _mag01 = new uint[2] { 0u, 2567483615u };

	private readonly uint[] _mt = new uint[624];

	private int mti = 625;

	public MersenneTwister()
		: this((int)DateTime.Now.Ticks)
	{
	}

	public MersenneTwister(bool threadSafe)
		: this((int)DateTime.Now.Ticks, threadSafe)
	{
	}

	public MersenneTwister(int seed)
		: this(seed, Control.ThreadSafeRandomNumberGenerators)
	{
	}

	public MersenneTwister(int seed, bool threadSafe)
		: base(threadSafe)
	{
		init_genrand((uint)seed);
	}

	private void init_genrand(uint s)
	{
		_mt[0] = s & 0xFFFFFFFFu;
		for (mti = 1; mti < 624; mti++)
		{
			_mt[mti] = 1812433253 * (_mt[mti - 1] ^ (_mt[mti - 1] >> 30)) + (uint)mti;
			_mt[mti] &= uint.MaxValue;
		}
	}

	private uint genrand_int32()
	{
		uint num;
		if (mti >= 624)
		{
			if (mti == 625)
			{
				init_genrand(5489u);
			}
			int i;
			for (i = 0; i < 227; i++)
			{
				num = (_mt[i] & 0x80000000u) | (_mt[i + 1] & 0x7FFFFFFF);
				_mt[i] = _mt[i + 397] ^ (num >> 1) ^ _mag01[num & 1];
			}
			for (; i < 623; i++)
			{
				num = (_mt[i] & 0x80000000u) | (_mt[i + 1] & 0x7FFFFFFF);
				_mt[i] = _mt[i + -227] ^ (num >> 1) ^ _mag01[num & 1];
			}
			num = (_mt[623] & 0x80000000u) | (_mt[0] & 0x7FFFFFFF);
			_mt[623] = _mt[396] ^ (num >> 1) ^ _mag01[num & 1];
			mti = 0;
		}
		num = _mt[mti++];
		num ^= num >> 11;
		num ^= (num << 7) & 0x9D2C5680u;
		num ^= (num << 15) & 0xEFC60000u;
		return num ^ (num >> 18);
	}

	protected override double DoSample()
	{
		return (double)genrand_int32() * 2.3283064370807974E-10;
	}

	public void Dispose()
	{
	}
}
