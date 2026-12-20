using System;
using System.Security.Cryptography;

namespace MathNet.Numerics.Random;

public class SystemCryptoRandomNumberGenerator : AbstractRandomNumberGenerator
{
	private const double mReciprocal = 2.3283064370807974E-10;

	private readonly RandomNumberGenerator mRandom;

	public SystemCryptoRandomNumberGenerator()
		: this(new RNGCryptoServiceProvider(), Control.ThreadSafeRandomNumberGenerators)
	{
		mRandom = new RNGCryptoServiceProvider();
	}

	public SystemCryptoRandomNumberGenerator(RandomNumberGenerator rng)
		: this(rng, Control.ThreadSafeRandomNumberGenerators)
	{
	}

	public SystemCryptoRandomNumberGenerator(bool threadSafe)
		: this(new RNGCryptoServiceProvider(), threadSafe)
	{
	}

	public SystemCryptoRandomNumberGenerator(RandomNumberGenerator rng, bool threadSafe)
		: base(threadSafe)
	{
		if (rng == null)
		{
			throw new ArgumentNullException("rng");
		}
		mRandom = rng;
	}

	protected override double DoSample()
	{
		byte[] array = new byte[4];
		mRandom.GetBytes(array);
		return (double)BitConverter.ToUInt32(array, 0) * 2.3283064370807974E-10;
	}
}
