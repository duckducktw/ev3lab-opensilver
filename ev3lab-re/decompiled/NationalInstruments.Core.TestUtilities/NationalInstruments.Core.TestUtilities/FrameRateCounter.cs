using System;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Media;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NationalInstruments.Core.TestUtilities;

public class FrameRateCounter
{
	protected abstract class FrameCounterProvider
	{
		protected sealed class FrameCounterProviderLock : IDisposable
		{
			private FrameCounterProvider _owner;

			public FrameCounterProviderLock(FrameCounterProvider owner)
			{
				_owner = owner;
			}

			private void Dispose(bool disposing)
			{
				if (disposing && _owner != null)
				{
					_owner.StopFromLock();
					_owner = null;
				}
			}

			public void Dispose()
			{
				Dispose(disposing: true);
				GC.SuppressFinalize(this);
			}
		}

		public Stopwatch Stopwatch { get; private set; }

		public abstract IDisposable Start(FrameRateCounter counter);

		public abstract void Stop();

		public abstract void StopFromLock();

		public abstract long GetStartTime();

		public FrameCounterProvider()
		{
			Stopwatch = new Stopwatch();
		}

		protected void ProviderStopped(FrameRateCounter counter, long tickCount)
		{
			counter.ProviderStopped(tickCount);
		}

		protected void ProviderCountFrame(FrameRateCounter counter, long tickCount)
		{
			counter.ProviderCountFrame(tickCount);
		}
	}

	private class CompositionTargetRenderFrameCounterProvider : FrameCounterProvider, IDisposable
	{
		private FrameCounterProviderLock _counterLock;

		private FrameRateCounter _counter;

		private TimeSpan _lastRenderingTime = default;

		public override IDisposable Start(FrameRateCounter counter)
		{
			_lastRenderingTime = default;
			_counter = counter;
			CompositionTarget.Rendering += CompositionTarget_Rendering;
			_counterLock = new FrameCounterProviderLock(this);
			return _counterLock;
		}

		public override void Stop()
		{
			_counterLock.Dispose();
			_counterLock = null;
		}

		public override void StopFromLock()
		{
			CompositionTarget.Rendering -= CompositionTarget_Rendering;
			ProviderStopped(_counter, Stopwatch.ElapsedTicks);
		}

		private void CompositionTarget_Rendering(object sender, EventArgs e)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			RenderingEventArgs e2 = (RenderingEventArgs)e;
			if (e2.RenderingTime != _lastRenderingTime)
			{
				_lastRenderingTime = e2.RenderingTime;
				ProviderCountFrame(_counter, Stopwatch.ElapsedTicks);
			}
		}

		protected virtual void Dispose(bool disposing)
		{
			_counterLock.Dispose();
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		public override long GetStartTime()
		{
			return Stopwatch.ElapsedTicks;
		}
	}

	private const int NumFrameTimestamps = 1200;

	private static FrameRateCounter _instance;

	protected FrameCounterProvider _provider;

	private bool _isStarted;

	private int[] _rateBuckets;

	private long[] _frameTimestamps;

	private long _firstFrameTime;

	private long _lastFrameTime;

	private long _startTime;

	private int _totalFrames;

	private bool _firstFrame;

	private int _nextTimestampIndex;

	public static FrameRateCounter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new FrameRateCounter();
			}
			return _instance;
		}
	}

	public bool Wrapped { get; private set; }

	public int TotalFrames => _totalFrames;

	public bool SignalLowFrameRate { get; set; }

	public double FrameRate => ToFrameRate(TicksToMilliseconds(_lastFrameTime - _firstFrameTime), _totalFrames);

	public IDisposable StartFrameRateCounter(bool signalLowFrameRate)
	{
		_isStarted = true;
		Reset();
		SignalLowFrameRate = signalLowFrameRate;
		_provider.Stopwatch.Start();
		_startTime = _provider.GetStartTime();
		return _provider.Start(this);
	}

	public double StopFrameRateCounter(TestContext context, bool logFrameRate, bool logExtensiveInformation)
	{
		_isStarted = false;
		double num = 0.0;
		_provider.Stop();
		if (logFrameRate)
		{
			LogBasicRateInformation(context);
		}
		if (logExtensiveInformation)
		{
			LogFrames(context);
		}
		return FrameRate;
	}

	protected FrameRateCounter(FrameCounterProvider provider)
	{
		_provider = provider;
		Reset();
	}

	public void Reset()
	{
		_rateBuckets = new int[13];
		_frameTimestamps = new long[1200];
		_nextTimestampIndex = 0;
		Wrapped = false;
		_totalFrames = 0;
		_firstFrame = false;
		_provider.Stopwatch.Reset();
	}

	public double GetFrameRateForNumFrames(int numFrames)
	{
		return ToFrameRate(TicksToMilliseconds(_lastFrameTime - _firstFrameTime), numFrames);
	}

	public void LogBasicRateInformation()
	{
		LogBasicRateInformation(null);
	}

	private double TicksToMilliseconds(long ticks)
	{
		return (double)ticks * 1000.0 / (double)Stopwatch.Frequency;
	}

	public void LogBasicRateInformation(TestContext context)
	{
		double num = TicksToMilliseconds(_provider.Stopwatch.ElapsedTicks);
		UnitTestLogger.LogResult(context, "\nAverage FrameRate: " + FrameRate.ToString(CultureInfo.InvariantCulture) + " FPS\n");
		UnitTestLogger.LogResult(context, "Total FrameRate Log Duration: " + num + "ms");
		UnitTestLogger.LogResult(context, "Total Frames: " + _totalFrames);
		UnitTestLogger.LogResult(context, "Frames at 30fps would have been: " + num * 30.0 / 1000.0);
		double val = double.MaxValue;
		double val2 = 0.0;
		double val3 = 0.0;
		int val4 = 0;
		int num2 = 0;
		long num3 = 0L;
		for (int i = 1; i < _nextTimestampIndex; i++)
		{
			double num4 = TicksToMilliseconds(_frameTimestamps[i] - _frameTimestamps[i - 1]);
			val = Math.Min(num4, val);
			val2 = Math.Max(num4, val2);
			if (ToFrameRate(num4) < 30.0)
			{
				num2++;
				if (num2 == 1)
				{
					num3 = _frameTimestamps[i - 1];
				}
			}
			else if (num2 >= 1)
			{
				val3 = Math.Max(val3, TicksToMilliseconds(_frameTimestamps[i - 1] - num3));
				val4 = Math.Max(val4, num2);
				num2 = 0;
			}
		}
		if (num2 >= 1)
		{
			val3 = Math.Max(val3, TicksToMilliseconds(_frameTimestamps[_nextTimestampIndex - 1] - num3));
			val4 = Math.Max(val4, num2);
		}
		UnitTestLogger.LogResult(context, string.Empty);
		UnitTestLogger.LogResult(context, "Longest interval under 30: " + val3.ToString(CultureInfo.InvariantCulture) + " ms, in " + val4.ToString(CultureInfo.InvariantCulture) + " Frames");
		UnitTestLogger.LogResult(context, "Min Frame Time: " + val.ToString(CultureInfo.InvariantCulture) + " ms");
		UnitTestLogger.LogResult(context, "Max Frame Time: " + val2.ToString(CultureInfo.InvariantCulture) + " ms");
		UnitTestLogger.LogResult(context, string.Empty);
		int num5 = 0;
		int[] rateBuckets = _rateBuckets;
		foreach (int num6 in rateBuckets)
		{
			UnitTestLogger.LogResult(context, "Total Frames at " + num5.ToString(CultureInfo.InvariantCulture) + " FPS: " + num6.ToString(CultureInfo.InvariantCulture));
			num5 += 5;
		}
	}

	public void LogFrames()
	{
		LogFrames(null);
	}

	public void LogFrames(TestContext context)
	{
		UnitTestLogger.LogResult(context, "\nBEGIN PER FRAME TIMES\n");
		UnitTestLogger.LogResult(context, "FrameRate for last " + _nextTimestampIndex.ToString(CultureInfo.InvariantCulture) + " Frames");
		for (int i = 0; i < _nextTimestampIndex; i++)
		{
			double num = TicksToMilliseconds(_frameTimestamps[i] - _startTime);
			UnitTestLogger.LogResult(context, "Frame " + i.ToString(CultureInfo.InvariantCulture) + " Time: " + num.ToString(CultureInfo.InvariantCulture) + " ms");
		}
		UnitTestLogger.LogResult(context, "\nEND PER FRAME TIMES");
	}

	private double ToFrameRate(double ms)
	{
		return ToFrameRate(ms, 1);
	}

	private double ToFrameRate(double ms, int numFrames)
	{
		if (numFrames == 0)
		{
			return 0.0;
		}
		if (ms != 0.0)
		{
			return (double)numFrames * 1000.0 / ms;
		}
		return 60.0;
	}

	private void ProviderCountFrame(long tickCount)
	{
		_frameTimestamps[_nextTimestampIndex++] = tickCount;
		if (_nextTimestampIndex == 1200)
		{
			_nextTimestampIndex = 0;
			Wrapped = true;
		}
		if (!_firstFrame)
		{
			_firstFrame = true;
			_firstFrameTime = tickCount;
			_lastFrameTime = tickCount;
			return;
		}
		_totalFrames++;
		int num = (int)ToFrameRate(TicksToMilliseconds(tickCount - _lastFrameTime));
		if (num > 60)
		{
			num = 60;
		}
		if (num < 0)
		{
			num = 0;
		}
		num /= 5;
		if (SignalLowFrameRate && num < 3)
		{
			try
			{
				throw new InvalidOperationException("Frame Rate too slow: " + ToFrameRate(TicksToMilliseconds(tickCount - _lastFrameTime)).ToString(CultureInfo.InvariantCulture));
			}
			catch (InvalidOperationException)
			{
			}
		}
		_rateBuckets[num]++;
		_lastFrameTime = tickCount;
	}

	private void ProviderStopped(long tickCount)
	{
	}

	public FrameRateCounter()
	{
		_provider = new CompositionTargetRenderFrameCounterProvider();
		Reset();
	}
}
