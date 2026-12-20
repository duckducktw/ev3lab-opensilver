using System;

namespace MathNet.Numerics.Threading;

public static class CommonParallel
{
	public static void For(int fromInclusive, int toExclusive, Action<int> body)
	{
		Parallel.For(fromInclusive, toExclusive, body);
	}

	public static void Invoke(params Action[] actions)
	{
		if (!Control.DisableParallelization)
		{
			_ = Control.NumberOfParallelWorkerThreads;
		}
		Parallel.Invoke(actions);
	}

	public static double Select(int fromInclusive, int toExclusive, Func<int, double, double> body, Func<double, double, double> localFinally)
	{
		double ret = 0.0;
		object syncLock = new object();
		Parallel.For(fromInclusive, toExclusive, () => 0.0, (int i, double localData) => localData += body(i, localData), (double localResult) =>
		{
			lock (syncLock)
			{
				ret = localFinally(ret, localResult);
			}
		});
		return ret;
	}

	public static float Select(int fromInclusive, int toExclusive, Func<int, float, float> body, Func<float, float, float> localFinally)
	{
		float ret = 0f;
		object syncLock = new object();
		Parallel.For(fromInclusive, toExclusive, () => 0f, (int i, float localData) => localData += body(i, localData), (float localResult) =>
		{
			lock (syncLock)
			{
				ret = localFinally(ret, localResult);
			}
		});
		return ret;
	}
}
