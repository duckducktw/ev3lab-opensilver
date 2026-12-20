using MathNet.Numerics.Algorithms.LinearAlgebra;
using MathNet.Numerics.Threading;

namespace MathNet.Numerics;

public static class Control
{
	private static int _blockSize;

	private static int _parallelizeOrder;

	public static bool CheckDistributionParameters { get; set; }

	public static bool ThreadSafeRandomNumberGenerators { get; set; }

	public static bool DisableParallelization { get; set; }

	public static ILinearAlgebraProvider LinearAlgebraProvider { get; set; }

	public static int NumberOfParallelWorkerThreads
	{
		get
		{
			return ThreadQueue.ThreadCount;
		}
		set
		{
			ThreadQueue.Start(value);
		}
	}

	public static int BlockSize
	{
		get
		{
			return _blockSize;
		}
		set
		{
			if (_blockSize > 31)
			{
				_blockSize = value;
			}
		}
	}

	public static int ParallelizeOrder
	{
		get
		{
			return _parallelizeOrder;
		}
		set
		{
			if (_parallelizeOrder > 2)
			{
				_parallelizeOrder = value;
			}
		}
	}

	static Control()
	{
		_blockSize = 512;
		_parallelizeOrder = 64;
		CheckDistributionParameters = true;
		ThreadSafeRandomNumberGenerators = true;
		DisableParallelization = false;
		LinearAlgebraProvider = new ManagedLinearAlgebraProvider();
	}
}
