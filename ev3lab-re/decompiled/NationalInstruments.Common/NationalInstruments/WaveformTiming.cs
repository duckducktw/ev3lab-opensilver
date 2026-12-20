using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using NationalInstruments.Data;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

[TypeConverter(typeof(WaveformTimingConverter))]
public sealed class WaveformTiming : ISerializable
{
	private const string HasTimeStampKey = "HasTimeStamp";

	private const string TimeStampKey = "TimeStamp";

	private const string TimeOffsetKey = "TimeOffset";

	private const string SampleIntervalKey = "SampleInterval";

	private const string TimeStampsKey = "TimeStamps";

	private const string SampleIntervalModeKey = "SampleIntervalMode";

	private const WaveformSampleIntervalMode DefaultSampleIntervalMode = WaveformSampleIntervalMode.None;

	private static readonly DateTime DefaultTimeStamp = DateTime.MinValue;

	private static readonly TimeSpan DefaultTimeOffset = TimeSpan.Zero;

	private static readonly TimeSpan DefaultSampleInterval = TimeSpan.Zero;

	private static ArrayBufferPool ArrayBufferPool = new ArrayBufferPool();

	private bool _hasTimeStamp;

	private DateTime _timeStamp;

	private TimeSpan _timeOffset;

	private TimeSpan _sampleInterval;

	private DateTime[] _timeStamps;

	private WaveformSampleIntervalMode _sampleIntervalMode;

	public static readonly WaveformTiming Empty = new WaveformTiming();

	internal DateTime[] TimeStamps => _timeStamps;

	public bool HasTimeStamp => _hasTimeStamp;

	public DateTime TimeStamp
	{
		get
		{
			if (!_hasTimeStamp)
			{
				throw ExceptionBuilder.NoTimeStamp();
			}
			return _timeStamp;
		}
	}

	public DateTime StartTime
	{
		get
		{
			if (!_hasTimeStamp)
			{
				throw ExceptionBuilder.NoTimeStamp();
			}
			return _timeStamp + _timeOffset;
		}
	}

	public TimeSpan TimeOffset => _timeOffset;

	public WaveformSampleIntervalMode SampleIntervalMode => _sampleIntervalMode;

	public TimeSpan SampleInterval
	{
		get
		{
			if (_sampleIntervalMode != WaveformSampleIntervalMode.Regular)
			{
				throw ExceptionBuilder.NoSampleInterval();
			}
			return _sampleInterval;
		}
	}

	private WaveformTiming()
	{
		_hasTimeStamp = false;
		_timeStamp = DefaultTimeStamp;
		_timeOffset = DefaultTimeOffset;
		_sampleInterval = DefaultSampleInterval;
		_timeStamps = new DateTime[0];
		_sampleIntervalMode = WaveformSampleIntervalMode.None;
	}

	private WaveformTiming(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_hasTimeStamp = info.GetBoolean("HasTimeStamp");
		_timeStamp = info.GetDateTime("TimeStamp");
		_timeOffset = (TimeSpan)info.GetValue("TimeOffset", typeof(TimeSpan));
		_sampleInterval = (TimeSpan)info.GetValue("SampleInterval", typeof(TimeSpan));
		_timeStamps = (DateTime[])info.GetValue("TimeStamps", typeof(DateTime[]));
		_sampleIntervalMode = (WaveformSampleIntervalMode)info.GetValue("SampleIntervalMode", typeof(WaveformSampleIntervalMode));
	}

	[SecurityCritical]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
	}

	private static bool IsStartTimeValid(DateTime timeStamp, TimeSpan timeOffset)
	{
		TimeSpan timeSpan = DateTime.MinValue - timeStamp;
		TimeSpan timeSpan2 = DateTime.MaxValue - timeStamp;
		if (timeOffset >= timeSpan)
		{
			return timeOffset <= timeSpan2;
		}
		return false;
	}

	public static WaveformTiming CreateWithNoInterval(DateTime timeStamp)
	{
		WaveformTiming waveformTiming = new WaveformTiming();
		waveformTiming._hasTimeStamp = true;
		waveformTiming._timeStamp = timeStamp;
		waveformTiming._sampleIntervalMode = WaveformSampleIntervalMode.None;
		return waveformTiming;
	}

	public static WaveformTiming CreateWithNoInterval(TimeSpan timeOffset)
	{
		WaveformTiming waveformTiming = new WaveformTiming();
		waveformTiming._timeOffset = timeOffset;
		waveformTiming._sampleIntervalMode = WaveformSampleIntervalMode.None;
		return waveformTiming;
	}

	public static WaveformTiming CreateWithNoInterval(DateTime timeStamp, TimeSpan timeOffset)
	{
		if (!IsStartTimeValid(timeStamp, timeOffset))
		{
			throw ExceptionBuilder.InvalidStartTime();
		}
		WaveformTiming waveformTiming = CreateWithNoInterval(timeStamp);
		waveformTiming._timeOffset = timeOffset;
		return waveformTiming;
	}

	public static WaveformTiming CreateWithRegularInterval(TimeSpan sampleInterval)
	{
		if (sampleInterval.Ticks < 0)
		{
			throw ExceptionBuilder.NegativeSampleInterval("sampleInterval");
		}
		WaveformTiming waveformTiming = new WaveformTiming();
		waveformTiming._sampleInterval = sampleInterval;
		waveformTiming._sampleIntervalMode = WaveformSampleIntervalMode.Regular;
		return waveformTiming;
	}

	public static WaveformTiming CreateWithRegularInterval(TimeSpan sampleInterval, TimeSpan timeOffset)
	{
		if (sampleInterval.Ticks < 0)
		{
			throw ExceptionBuilder.NegativeSampleInterval("sampleInterval");
		}
		WaveformTiming waveformTiming = CreateWithRegularInterval(sampleInterval);
		waveformTiming._timeOffset = timeOffset;
		return waveformTiming;
	}

	public static WaveformTiming CreateWithRegularInterval(TimeSpan sampleInterval, DateTime timeStamp)
	{
		if (sampleInterval.Ticks < 0)
		{
			throw ExceptionBuilder.NegativeSampleInterval("sampleInterval");
		}
		WaveformTiming waveformTiming = CreateWithRegularInterval(sampleInterval);
		waveformTiming._hasTimeStamp = true;
		waveformTiming._timeStamp = timeStamp;
		return waveformTiming;
	}

	public static WaveformTiming CreateWithRegularInterval(TimeSpan sampleInterval, DateTime timeStamp, TimeSpan timeOffset)
	{
		if (sampleInterval.Ticks < 0)
		{
			throw ExceptionBuilder.NegativeSampleInterval("sampleInterval");
		}
		if (!IsStartTimeValid(timeStamp, timeOffset))
		{
			throw ExceptionBuilder.InvalidStartTime();
		}
		WaveformTiming waveformTiming = CreateWithRegularInterval(sampleInterval, timeStamp);
		waveformTiming._timeOffset = timeOffset;
		return waveformTiming;
	}

	private static bool ValidTimeStamps(DateTime[] timeStamps)
	{
		for (int i = 1; i < timeStamps.Length; i++)
		{
			if (timeStamps[i - 1] > timeStamps[i])
			{
				return false;
			}
		}
		return true;
	}

	public static WaveformTiming CreateWithIrregularInterval(DateTime[] timeStamps)
	{
		if (timeStamps == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("timeStamps");
		}
		if (!ValidTimeStamps(timeStamps))
		{
			throw ExceptionBuilder.AscendingOrder("timeStamps");
		}
		WaveformTiming waveformTiming = new WaveformTiming();
		DateTime[] array = new DateTime[timeStamps.Length];
		Array.Copy(timeStamps, array, timeStamps.Length);
		waveformTiming._timeStamps = array;
		waveformTiming._sampleIntervalMode = WaveformSampleIntervalMode.Irregular;
		return waveformTiming;
	}

	private bool CanGenerateTimeStamps(int sampleIndex, int count)
	{
		try
		{
			long num = checked(StartTime.Ticks + SampleInterval.Ticks * sampleIndex + SampleInterval.Ticks * count);
			DateTime maxValue = DateTime.MaxValue;
			if (num > maxValue.Ticks)
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	private DateTime[] GenerateTimeStamps(int sampleIndex, int count)
	{
		DateTime[] array = new DateTime[count];
		DateTime dateTime = new DateTime(StartTime.Ticks + SampleInterval.Ticks * sampleIndex);
		for (int i = 0; i < count; i++)
		{
			array[i] = dateTime;
			dateTime += SampleInterval;
		}
		return array;
	}

	public DateTime[] GetTimeStamps(int count)
	{
		DateTime[] array = new DateTime[0];
		if ((_sampleIntervalMode != WaveformSampleIntervalMode.Regular || !HasTimeStamp) && _sampleIntervalMode != WaveformSampleIntervalMode.Irregular)
		{
			throw ExceptionBuilder.CannotGenerateTimeStamps();
		}
		if (count < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("count");
		}
		if (_sampleIntervalMode == WaveformSampleIntervalMode.Regular && HasTimeStamp)
		{
			if (!CanGenerateTimeStamps(0, count))
			{
				throw ExceptionBuilder.SampleTimeStampOverflow();
			}
			array = GenerateTimeStamps(0, count);
		}
		else if (_sampleIntervalMode == WaveformSampleIntervalMode.Irregular)
		{
			if (count > _timeStamps.Length)
			{
				throw ExceptionBuilder.ArgumentGreaterThanLength("count");
			}
			array = new DateTime[count];
			Array.Copy(_timeStamps, 0, array, 0, array.Length);
		}
		return array;
	}

	public DateTime[] GetTimeStamps(int sampleIndex, int count)
	{
		DateTime[] array = new DateTime[0];
		if ((_sampleIntervalMode != WaveformSampleIntervalMode.Regular || !HasTimeStamp) && _sampleIntervalMode != WaveformSampleIntervalMode.Irregular)
		{
			throw ExceptionBuilder.CannotGenerateTimeStamps();
		}
		if (count < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("count");
		}
		if (sampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
		}
		if (_sampleIntervalMode == WaveformSampleIntervalMode.Regular && HasTimeStamp)
		{
			if (!CanGenerateTimeStamps(sampleIndex, count))
			{
				throw ExceptionBuilder.SampleTimeStampOverflow();
			}
			array = GenerateTimeStamps(sampleIndex, count);
		}
		else if (_sampleIntervalMode == WaveformSampleIntervalMode.Irregular)
		{
			if (sampleIndex + count > _timeStamps.Length)
			{
				throw ExceptionBuilder.ArrayCapacityOverflow("sampleIndex", "count", "time stamps");
			}
			array = new DateTime[count];
			Array.Copy(_timeStamps, sampleIndex, array, 0, array.Length);
		}
		return array;
	}

	public void GetTimeStamps(int sampleIndex, int count, DateTime[] buffer, int arrayIndex)
	{
		if (buffer == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("buffer");
		}
		if ((_sampleIntervalMode != WaveformSampleIntervalMode.Regular || !HasTimeStamp) && _sampleIntervalMode != WaveformSampleIntervalMode.Irregular)
		{
			throw ExceptionBuilder.CannotGenerateTimeStamps();
		}
		if (count < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("count");
		}
		if (sampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
		}
		if (_sampleIntervalMode == WaveformSampleIntervalMode.Regular && HasTimeStamp)
		{
			if (!CanGenerateTimeStamps(sampleIndex, count))
			{
				throw ExceptionBuilder.SampleTimeStampOverflow();
			}
			DateTime[] sourceArray = GenerateTimeStamps(sampleIndex, count);
			if (arrayIndex < 0)
			{
				throw ExceptionBuilder.ArgumentLessThanZero("arrayIndex");
			}
			if (arrayIndex + count > buffer.Length)
			{
				throw ExceptionBuilder.BufferOverflow("arrayIndex", "count", "buffer");
			}
			Array.Copy(sourceArray, 0, buffer, arrayIndex, count);
		}
		else if (_sampleIntervalMode == WaveformSampleIntervalMode.Irregular)
		{
			if (sampleIndex + count > _timeStamps.Length)
			{
				throw ExceptionBuilder.ArrayCapacityOverflow("sampleIndex", "count", "time stamps");
			}
			if (arrayIndex < 0)
			{
				throw ExceptionBuilder.ArgumentLessThanZero("arrayIndex");
			}
			if (arrayIndex + count > buffer.Length)
			{
				throw ExceptionBuilder.BufferOverflow("arrayIndex", "count", "buffer");
			}
			Array.Copy(_timeStamps, sampleIndex, buffer, arrayIndex, count);
		}
	}

	public Buffer<DateTime> GetBuffer(int count)
	{
		if (count < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("count");
		}
		if (_sampleIntervalMode == WaveformSampleIntervalMode.Regular && HasTimeStamp)
		{
			return SequenceBufferPool.CreateIntervalBuffer(count, Unit.None, StartTime, SampleInterval);
		}
		if (_sampleIntervalMode == WaveformSampleIntervalMode.Irregular)
		{
			if (count > _timeStamps.Length)
			{
				throw ExceptionBuilderBase.ArgumentOutOfRange("count");
			}
			Buffer<DateTime> buffer = ArrayBufferPool.GetBuffer(_timeStamps, Unit.None);
			if (count < buffer.Size)
			{
				return buffer.Slice(0, count);
			}
			return buffer;
		}
		throw ExceptionBuilder.CannotGenerateTimeStamps();
	}

	internal void AppendTiming(DateTime[] timeStamps)
	{
		if (timeStamps.Length > 0)
		{
			if (!ValidTimeStamps(timeStamps) || (_timeStamps.Length > 0 && timeStamps[0] < _timeStamps[_timeStamps.Length - 1]))
			{
				throw ExceptionBuilder.AscendingOrder("time stamps");
			}
			DateTime[] array = new DateTime[_timeStamps.Length + timeStamps.Length];
			Array.Copy(_timeStamps, array, _timeStamps.Length);
			Array.Copy(timeStamps, 0, array, _timeStamps.Length, timeStamps.Length);
			_timeStamps = array;
		}
	}

	internal DateTime GetIrregularTimeStamp(int sampleIndex)
	{
		return _timeStamps[sampleIndex];
	}

	internal bool IsEmpty()
	{
		bool result = true;
		if (_hasTimeStamp || _timeStamp != DefaultTimeStamp || _timeOffset != DefaultTimeOffset || _sampleInterval != DefaultSampleInterval || _timeStamps.Length != 0 || _sampleIntervalMode != WaveformSampleIntervalMode.None)
		{
			result = false;
		}
		return result;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is WaveformTiming waveformTiming))
		{
			return false;
		}
		if (_sampleInterval == waveformTiming._sampleInterval && _timeStamp == waveformTiming._timeStamp && _timeOffset == waveformTiming._timeOffset)
		{
			return AreTimeStampsEqual(waveformTiming);
		}
		return false;
	}

	private bool AreTimeStampsEqual(WaveformTiming timing)
	{
		if (_timeStamps.Length != timing._timeStamps.Length)
		{
			return false;
		}
		for (int i = 0; i < _timeStamps.Length; i++)
		{
			if (!_timeStamps[i].Equals(timing._timeStamps[i]))
			{
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override string ToString()
	{
		if (SampleIntervalMode == WaveformSampleIntervalMode.Regular)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}: SampleIntervalMode={1}, SampleInterval={2}", new object[3]
			{
				GetType().Name,
				SampleIntervalMode.ToString(),
				SampleInterval.ToString()
			});
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}: SampleIntervalMode={1}", new object[2]
		{
			GetType().Name,
			SampleIntervalMode.ToString()
		});
	}
}
