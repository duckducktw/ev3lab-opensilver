using System;
using MathNet.Numerics.Properties;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics.Random;

public class Palf : AbstractRandomNumberGenerator
{
	private const int DefaultShortLag = 418;

	private const int DefaultLongLag = 1279;

	private const double IntToDoubleMultiplier = 4.656612873077393E-10;

	private readonly uint[] _x;

	private int _i;

	public int ShortLag { get; private set; }

	public int LongLag { get; private set; }

	public Palf()
		: this((int)DateTime.Now.Ticks)
	{
	}

	public Palf(bool threadSafe)
		: this((int)DateTime.Now.Ticks, threadSafe, 418, 1279)
	{
	}

	public Palf(int seed)
		: this(seed, Control.ThreadSafeRandomNumberGenerators, 418, 1279)
	{
	}

	public Palf(int seed, bool threadSafe, int shortLag, int longLag)
		: base(threadSafe)
	{
		if (shortLag < 1)
		{
			throw new ArgumentException(Resources.ArgumentMustBePositive, "shortLag");
		}
		if (longLag <= shortLag)
		{
			throw new ArgumentException("longLag");
		}
		if (seed == 0)
		{
			seed = 1;
		}
		ShortLag = shortLag;
		if (longLag % Control.NumberOfParallelWorkerThreads == 0)
		{
			LongLag = longLag;
		}
		else
		{
			LongLag = (longLag / Control.NumberOfParallelWorkerThreads + 1) * Control.NumberOfParallelWorkerThreads;
		}
		_x = new uint[LongLag];
		MersenneTwister mersenneTwister = new MersenneTwister(seed);
		for (int i = 0; i < LongLag; i++)
		{
			_x[i] = (uint)(mersenneTwister.NextDouble() * 4294967295.0);
		}
		_i = LongLag;
	}

	private void Fill()
	{
		CommonParallel.For(0, Control.NumberOfParallelWorkerThreads, (int index) =>
		{
			for (int i = index; i < ShortLag; i += Control.NumberOfParallelWorkerThreads)
			{
				_x[i] += _x[i + (LongLag - ShortLag)];
			}
			for (int j = ShortLag + index; j < LongLag; j += Control.NumberOfParallelWorkerThreads)
			{
				_x[j] += _x[j - ShortLag - index];
			}
		});
		_i = 0;
	}

	protected override double DoSample()
	{
		if (_i >= LongLag)
		{
			Fill();
		}
		uint num = _x[_i++];
		return (double)(int)(num >> 1) * 4.656612873077393E-10;
	}
}
