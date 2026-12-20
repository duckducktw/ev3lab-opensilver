using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Text.RegularExpressions;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public sealed class DigitalWaveform : IServiceProvider, ISerializable, ICloneable
{
	private class InternalStorageService : IDigitalWaveformService
	{
		private DigitalWaveform _waveform;

		public event DigitalWaveformChangedEventHandler Changed;

		public InternalStorageService(DigitalWaveform waveform)
		{
			_waveform = waveform;
		}

		public void OnChanged(DigitalWaveformChangedEventArgs e)
		{
			if (Changed != null)
			{
				Changed(this, e);
			}
		}

		public void LoadData(DigitalState[,] data)
		{
			_waveform._digitalData.LoadData(data);
			_waveform.InitCollections();
		}

		public DigitalState[,] GetData()
		{
			return _waveform._digitalData.GetData();
		}
	}

	private const string DigitalDataKey = "DigitalData";

	private const string ExtendedPropertiesKey = "ExtendedProperties";

	private const string TimingKey = "Timing";

	private const string PrecisionTimingKey = "PrecisionTiming";

	private const string IsPrecisionTimingInitializedKey = "IsPrecisionTimingInitialized";

	private const byte AllLinesMask8 = byte.MaxValue;

	private const ushort AllLinesMask16 = ushort.MaxValue;

	private const uint AllLinesMask32 = uint.MaxValue;

	internal const string ExtendedPropertiesSignalNames = "NI_LineNames";

	internal const string ExtendedPropertiesChannelName = "NI_ChannelName";

	private const string DefaultWaveformName = "";

	private const string DefaultSignalName = "";

	private const bool DefaultSignalsDirty = true;

	private static readonly string[] DefaultSignalNames = new string[0];

	private static readonly Regex SignalStringSplitter = new Regex(",\\s*");

	private DigitalData _digitalData;

	private DigitalWaveformSignalCollection _signals;

	private DigitalWaveformSampleCollection _samples;

	private WaveformTiming _timing;

	private ExtendedPropertyDictionary _extendedProperties;

	private InternalStorageService _waveformService;

	private string[] _signalNames;

	private bool _signalsDirty;

	internal DigitalData DigitalData => _digitalData;

	internal ICollection DataCollection => _digitalData.DataCollection;

	public DigitalWaveformSignalCollection Signals => _signals;

	public DigitalWaveformSampleCollection Samples => _samples;

	public WaveformTiming Timing
	{
		get
		{
			return _timing;
		}
		set
		{
			if (value == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("value");
			}
			if (value.SampleIntervalMode == WaveformSampleIntervalMode.Irregular)
			{
				throw ExceptionBuilder.IrregularTimingNotSupported();
			}
			if (!AllTimeStampsValid(value))
			{
				throw ExceptionBuilder.SampleTimeStampOverflow();
			}
			if (_timing != value)
			{
				_timing = value;
				OnChanged(new DigitalWaveformChangedEventArgs(this, DigitalChangeType.Timing));
			}
		}
	}

	public ExtendedPropertyDictionary ExtendedProperties => _extendedProperties;

	public string ChannelName
	{
		get
		{
			string result = string.Empty;
			if (ExtendedProperties["NI_ChannelName"] is string)
			{
				result = ((!(ExtendedProperties["NI_ChannelName"] is string text)) ? string.Empty : text);
			}
			return result;
		}
		set
		{
			if (value == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("value");
			}
			if (ExtendedProperties["NI_ChannelName"] is string)
			{
				string text = ExtendedProperties["NI_ChannelName"] as string;
				if (text != value)
				{
					ExtendedProperties["NI_ChannelName"] = value;
					OnChanged(new DigitalWaveformChangedEventArgs(this, DigitalChangeType.Label));
				}
				return;
			}
			ExtendedProperties["NI_ChannelName"] = "";
			string text2 = ExtendedProperties["NI_ChannelName"] as string;
			if (text2 != value)
			{
				ExtendedProperties["NI_ChannelName"] = value;
				OnChanged(new DigitalWaveformChangedEventArgs(this, DigitalChangeType.Label));
			}
		}
	}

	public DigitalWaveform(int sampleCount, int signalCount)
	{
		if (sampleCount < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
		}
		if (signalCount < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("signalCount");
		}
		_digitalData = new DigitalData(sampleCount, signalCount);
		_timing = WaveformTiming.Empty;
		_extendedProperties = new ExtendedPropertyDictionary();
		_signalNames = DefaultSignalNames;
		_signalsDirty = true;
		PopulateSignalsExtendedProperties(signalCount);
		ExtendedProperties["NI_ChannelName"] = "";
		ExtendedProperties.ValueChanged += OnExtendedPropertiesChangeed;
		InitCollections();
	}

	public DigitalWaveform(int sampleCount, int signalCount, DigitalState defaultValue)
		: this(sampleCount, signalCount)
	{
		if (!Enum.IsDefined(typeof(DigitalState), defaultValue))
		{
			throw ExceptionBuilderBase.InvalidEnumArgument("defaultValue", (int)defaultValue, typeof(DigitalState));
		}
		for (int i = 0; i < sampleCount; i++)
		{
			for (int j = 0; j < signalCount; j++)
			{
				_digitalData[i, j] = defaultValue;
			}
		}
	}

	internal void PopulateSignalsExtendedProperties(int signalCount)
	{
		string[] array = new string[signalCount];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = "";
		}
		ExtendedProperties["NI_LineNames"] = JoinSignals(array);
	}

	internal string JoinSignals(string[] signalNames)
	{
		return string.Join(", ", signalNames);
	}

	internal string[] GetSignalNames()
	{
		if (_signalsDirty)
		{
			CacheSignalLineNames();
		}
		return _signalNames;
	}

	private void CacheSignalLineNames()
	{
		_signalsDirty = false;
		_signalNames = new string[0];
		if (ExtendedProperties["NI_LineNames"] is string)
		{
			string input = ExtendedProperties["NI_LineNames"] as string;
			_signalNames = SignalStringSplitter.Split(input);
		}
	}

	private void OnExtendedPropertiesChangeed(object sender, ExtendedPropertyChangedEventArgs args)
	{
		if (args.Key == "NI_LineNames")
		{
			_signalsDirty = true;
			OnChanged(new DigitalWaveformChangedEventArgs(this, DigitalChangeType.Label));
		}
	}

	private void InitCollections()
	{
		_signals = new DigitalWaveformSignalCollection(this);
		_samples = new DigitalWaveformSampleCollection(this);
		_waveformService = new InternalStorageService(this);
	}

	private DigitalWaveform(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_digitalData = (DigitalData)info.GetValue("DigitalData", typeof(DigitalData));
		_timing = (WaveformTiming)info.GetValue("Timing", typeof(WaveformTiming));
		_extendedProperties = (ExtendedPropertyDictionary)info.GetValue("ExtendedProperties", typeof(ExtendedPropertyDictionary));
		_signalNames = DefaultSignalNames;
		_signalsDirty = true;
		ExtendedProperties.ValueChanged += OnExtendedPropertiesChangeed;
		InitCollections();
	}

	[SecurityCritical]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
	}

	public DigitalWaveform Clone()
	{
		DigitalWaveform digitalWaveform = new DigitalWaveform(Samples.Count, Signals.Count);
		digitalWaveform._digitalData = _digitalData.Clone();
		digitalWaveform._timing = _timing;
		digitalWaveform._extendedProperties = _extendedProperties.Clone();
		return digitalWaveform;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	internal int FlopSignalIndex(int signalIndex)
	{
		return _digitalData.FlopSignalIndex(signalIndex);
	}

	internal void OnChanged(DigitalWaveformChangedEventArgs e)
	{
		_waveformService.OnChanged(e);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}: SampleCount={1},SignalCount={2}", new object[3]
		{
			GetType().Name,
			Samples.Count,
			Signals.Count
		});
	}

	public static void CopyStates(DigitalWaveform sourceWaveform, DigitalWaveform destinationWaveform, int sampleCount, int signalCount)
	{
		CopyStates(sourceWaveform, 0, 0, destinationWaveform, 0, 0, sampleCount, signalCount);
	}

	public static void CopyStates(DigitalWaveform sourceWaveform, int sourceSampleIndex, int sourceSignalIndex, DigitalWaveform destinationWaveform, int destinationSampleIndex, int destinationSignalIndex, int sampleCount, int signalCount)
	{
		if (sourceWaveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("sourceWaveform");
		}
		if (destinationWaveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("destinationWaveform");
		}
		if (sourceSampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sourceSampleIndex");
		}
		if (sourceSignalIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sourceSignalIndex");
		}
		if (destinationSampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("destinationSampleIndex");
		}
		if (destinationSignalIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("destinationSignalIndex");
		}
		if (sampleCount < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
		}
		if (signalCount < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("signalCount");
		}
		if (sourceSampleIndex + sampleCount > sourceWaveform.Samples.Count)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("sourceSampleIndex", "sampleCount", "samples", "sourceWaveform");
		}
		if (destinationSampleIndex + sampleCount > destinationWaveform.Samples.Count)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("destinationSampleIndex", "sampleCount", "samples", "destinationWaveform");
		}
		if (sourceSignalIndex + signalCount > sourceWaveform.Signals.Count)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("sourceSignalIndex", "signalCount", "signals", "sourceWaveform");
		}
		if (destinationSignalIndex + signalCount > destinationWaveform.Signals.Count)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("destinationSignalIndex", "signalCount", "signals", "destinationWaveform");
		}
		DigitalData.Copy(sourceWaveform._digitalData, sourceSampleIndex, sourceSignalIndex, destinationWaveform._digitalData, destinationSampleIndex, destinationSignalIndex, sampleCount, signalCount);
	}

	public DigitalWaveformTestResult Test(DigitalWaveform expectedWaveform)
	{
		if (expectedWaveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("expectedWaveform");
		}
		int sampleCount = ((Samples.Count >= expectedWaveform.Samples.Count) ? expectedWaveform.Samples.Count : Samples.Count);
		return Test(0, expectedWaveform, 0, sampleCount);
	}

	public DigitalWaveformTestResult Test(int startSample, DigitalWaveform expectedWaveform, int expectedStartSample, int sampleCount)
	{
		if (expectedWaveform == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("expectedWaveform");
		}
		if (startSample < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("startSample");
		}
		if (expectedStartSample < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("expectedStartSample");
		}
		if (sampleCount < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleCount");
		}
		if (Signals.Count != expectedWaveform.Signals.Count)
		{
			throw ExceptionBuilder.SignalCountNotEqual();
		}
		if (startSample + sampleCount > Samples.Count)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("startSample", "sampleCount", "samples", "this waveform");
		}
		if (expectedStartSample + sampleCount > expectedWaveform.Samples.Count)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("expectedStartSample", "sampleCount", "samples", "expectedWaveform");
		}
		List<DigitalWaveformFailure> list = new List<DigitalWaveformFailure>();
		for (int i = 0; i < sampleCount; i++)
		{
			for (int j = 0; j < Signals.Count; j++)
			{
				DigitalState digitalState = Samples[startSample].States[j];
				DigitalState digitalState2 = expectedWaveform.Samples[expectedStartSample].States[j];
				if (DigitalStateUtility.Test(digitalState, digitalState2))
				{
					list.Add(new DigitalWaveformFailure(startSample, expectedStartSample, j, digitalState, digitalState2));
				}
			}
			startSample++;
			expectedStartSample++;
		}
		return new DigitalWaveformTestResult(list.ToArray());
	}

	public static DigitalWaveform[] FromPorts(byte[,] samples)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		int length = samples.GetLength(0);
		byte[] array = new byte[length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = byte.MaxValue;
		}
		return FromPorts(samples, array);
	}

	public static DigitalWaveform[] FromPorts(byte[,] samples, byte[] masks)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		if (masks == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("masks");
		}
		int length = samples.GetLength(0);
		int length2 = samples.GetLength(1);
		if (length != masks.Length)
		{
			throw ExceptionBuilder.WaveformMaskNotEqual();
		}
		DigitalWaveform[] array = new DigitalWaveform[length];
		byte[] array2 = new byte[length2];
		for (int i = 0; i < length; i++)
		{
			Buffer.BlockCopy(samples, i * length2 * Marshal.SizeOf(typeof(byte)), array2, 0, length2 * Marshal.SizeOf(typeof(byte)));
			array[i] = FromPort(array2, masks[i]);
		}
		return array;
	}

	public static DigitalWaveform FromPort(byte[] samples)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		return FromPort(samples, byte.MaxValue);
	}

	public static DigitalWaveform FromPort(byte[] samples, byte mask)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		int[] maskIndices = GetMaskIndices(mask, Marshal.SizeOf(typeof(byte)));
		return ToWaveformFromPort(samples, maskIndices);
	}

	public static DigitalWaveform[] FromPorts(short[,] samples)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		int length = samples.GetLength(0);
		short[] array = new short[length];
		ushort num = ushort.MaxValue;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (short)num;
		}
		return FromPorts(samples, array);
	}

	public static DigitalWaveform[] FromPorts(short[,] samples, short[] masks)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		if (masks == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("masks");
		}
		int length = samples.GetLength(0);
		int length2 = samples.GetLength(1);
		if (length != masks.Length)
		{
			throw ExceptionBuilder.WaveformMaskNotEqual();
		}
		DigitalWaveform[] array = new DigitalWaveform[length];
		short[] array2 = new short[length2];
		for (int i = 0; i < length; i++)
		{
			Buffer.BlockCopy(samples, i * length2 * Marshal.SizeOf(typeof(short)), array2, 0, length2 * Marshal.SizeOf(typeof(short)));
			array[i] = FromPort(array2, masks[i]);
		}
		return array;
	}

	public static DigitalWaveform FromPort(short[] samples)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		int[] maskIndices = GetMaskIndices(65535u, Marshal.SizeOf(typeof(ushort)));
		return ToWaveformFromPort(samples, maskIndices);
	}

	public static DigitalWaveform FromPort(short[] samples, short mask)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		int[] maskIndices = GetMaskIndices((uint)mask, Marshal.SizeOf(typeof(ushort)));
		return ToWaveformFromPort(samples, maskIndices);
	}

	[CLSCompliant(false)]
	public static DigitalWaveform[] FromPorts(ushort[,] samples)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		int length = samples.GetLength(0);
		ushort[] array = new ushort[length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = ushort.MaxValue;
		}
		return FromPorts(samples, array);
	}

	[CLSCompliant(false)]
	public static DigitalWaveform[] FromPorts(ushort[,] samples, ushort[] masks)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		if (masks == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("masks");
		}
		int length = samples.GetLength(0);
		int length2 = samples.GetLength(1);
		if (length != masks.Length)
		{
			throw ExceptionBuilder.WaveformMaskNotEqual();
		}
		DigitalWaveform[] array = new DigitalWaveform[length];
		ushort[] array2 = new ushort[length2];
		for (int i = 0; i < length; i++)
		{
			Buffer.BlockCopy(samples, i * length2 * Marshal.SizeOf(typeof(ushort)), array2, 0, length2 * Marshal.SizeOf(typeof(ushort)));
			array[i] = FromPort(array2, masks[i]);
		}
		return array;
	}

	[CLSCompliant(false)]
	public static DigitalWaveform FromPort(ushort[] samples)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		return FromPort(samples, ushort.MaxValue);
	}

	[CLSCompliant(false)]
	public static DigitalWaveform FromPort(ushort[] samples, ushort mask)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		int[] maskIndices = GetMaskIndices(mask, Marshal.SizeOf(typeof(ushort)));
		return ToWaveformFromPort(samples, maskIndices);
	}

	public static DigitalWaveform[] FromPorts(int[,] samples)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		int length = samples.GetLength(0);
		int[] array = new int[length];
		uint num = uint.MaxValue;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (int)num;
		}
		return FromPorts(samples, array);
	}

	public static DigitalWaveform[] FromPorts(int[,] samples, int[] masks)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		if (masks == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("masks");
		}
		int length = samples.GetLength(0);
		int length2 = samples.GetLength(1);
		if (length != masks.Length)
		{
			throw ExceptionBuilder.WaveformMaskNotEqual();
		}
		DigitalWaveform[] array = new DigitalWaveform[length];
		int[] array2 = new int[length2];
		for (int i = 0; i < length; i++)
		{
			Buffer.BlockCopy(samples, i * length2 * Marshal.SizeOf(typeof(int)), array2, 0, length2 * Marshal.SizeOf(typeof(int)));
			array[i] = FromPort(array2, masks[i]);
		}
		return array;
	}

	public static DigitalWaveform FromPort(int[] samples)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		int[] maskIndices = GetMaskIndices(uint.MaxValue, Marshal.SizeOf(typeof(uint)));
		return ToWaveformFromPort(samples, maskIndices);
	}

	public static DigitalWaveform FromPort(int[] samples, int mask)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		int[] maskIndices = GetMaskIndices((uint)mask, Marshal.SizeOf(typeof(uint)));
		return ToWaveformFromPort(samples, maskIndices);
	}

	[CLSCompliant(false)]
	public static DigitalWaveform[] FromPorts(uint[,] samples)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		int length = samples.GetLength(0);
		uint[] array = new uint[length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = uint.MaxValue;
		}
		return FromPorts(samples, array);
	}

	[CLSCompliant(false)]
	public static DigitalWaveform[] FromPorts(uint[,] samples, uint[] masks)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		if (masks == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("masks");
		}
		int length = samples.GetLength(0);
		int length2 = samples.GetLength(1);
		if (length != masks.Length)
		{
			throw ExceptionBuilder.WaveformMaskNotEqual();
		}
		DigitalWaveform[] array = new DigitalWaveform[length];
		uint[] array2 = new uint[length2];
		for (int i = 0; i < length; i++)
		{
			Buffer.BlockCopy(samples, i * length2 * Marshal.SizeOf(typeof(uint)), array2, 0, length2 * Marshal.SizeOf(typeof(uint)));
			array[i] = FromPort(array2, masks[i]);
		}
		return array;
	}

	[CLSCompliant(false)]
	public static DigitalWaveform FromPort(uint[] samples)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		return FromPort(samples, uint.MaxValue);
	}

	[CLSCompliant(false)]
	public static DigitalWaveform FromPort(uint[] samples, uint mask)
	{
		if (samples == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("samples");
		}
		int[] maskIndices = GetMaskIndices(mask, Marshal.SizeOf(typeof(uint)));
		return ToWaveformFromPort(samples, maskIndices);
	}

	private static int[] GetMaskIndices(uint mask, int byteCount)
	{
		List<int> list = new List<int>();
		int num = byteCount * 8;
		for (int i = 0; i < num; i++)
		{
			if (((mask >> i) & 1) == 1)
			{
				list.Add(i);
			}
		}
		return list.ToArray();
	}

	private static DigitalWaveform ToWaveformFromPort(Array sampleArray, int[] indices)
	{
		DigitalWaveform digitalWaveform = new DigitalWaveform(sampleArray.Length, indices.Length);
		for (int i = 0; i < digitalWaveform.Signals.Count; i++)
		{
			long num = 1L << indices[i];
			for (int j = 0; j < digitalWaveform.Samples.Count; j++)
			{
				long num2 = (long)DataConverter.Convert(sampleArray.GetValue(j), typeof(long));
				if ((num & num2) == num)
				{
					digitalWaveform.Samples[j].States[i] = DigitalState.ForceUp;
				}
				else
				{
					digitalWaveform.Samples[j].States[i] = DigitalState.ForceDown;
				}
			}
		}
		return digitalWaveform;
	}

	private bool AllTimeStampsValid(WaveformTiming timing)
	{
		if (timing.HasTimeStamp && timing.SampleIntervalMode == WaveformSampleIntervalMode.Regular)
		{
			try
			{
				long num = checked(timing.StartTime.Ticks + timing.SampleInterval.Ticks * Samples.Count);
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
		}
		return true;
	}

	public DateTime[] GetTimeStamps()
	{
		if (Timing.SampleIntervalMode != WaveformSampleIntervalMode.Regular || !Timing.HasTimeStamp)
		{
			throw ExceptionBuilder.CannotGenerateDigitalTimeStamps();
		}
		return Timing.GetTimeStamps(Samples.Count);
	}

	public DateTime[] GetTimeStamps(int sampleIndex, int count)
	{
		if (Timing.SampleIntervalMode != WaveformSampleIntervalMode.Regular || !Timing.HasTimeStamp)
		{
			throw ExceptionBuilder.CannotGenerateDigitalTimeStamps();
		}
		if (count < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("count");
		}
		if (sampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
		}
		if (sampleIndex + count > Samples.Count)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("sampleIndex", "count", "samples", "this waveform");
		}
		return Timing.GetTimeStamps(sampleIndex, count);
	}

	public void GetTimeStamps(int sampleIndex, int count, DateTime[] buffer, int arrayIndex)
	{
		if (buffer == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("buffer");
		}
		if (Timing.SampleIntervalMode != WaveformSampleIntervalMode.Regular || !Timing.HasTimeStamp)
		{
			throw ExceptionBuilder.CannotGenerateDigitalTimeStamps();
		}
		if (count < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("count");
		}
		if (sampleIndex < 0)
		{
			throw ExceptionBuilder.ArgumentLessThanZero("sampleIndex");
		}
		if (sampleIndex + count > Samples.Count)
		{
			throw ExceptionBuilder.ArrayCapacityOverflow("sampleIndex", "count", "samples", "this waveform");
		}
		Timing.GetTimeStamps(sampleIndex, count, buffer, arrayIndex);
	}

	object IServiceProvider.GetService(Type service)
	{
		if ((object)service == typeof(IDigitalWaveformService))
		{
			return _waveformService;
		}
		return null;
	}
}
