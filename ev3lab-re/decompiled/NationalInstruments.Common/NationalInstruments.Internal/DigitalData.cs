using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security;
using NationalInstruments.Restricted;

namespace NationalInstruments.Internal;

internal class DigitalData : ICloneable, ISerializable
{
	private const string DataKey = "Data";

	private const string TransitionsKey = "Transitions";

	private const string StoreMemoryCompressedKey = "StoreMemoryCompressed";

	private const string SampleCountKey = "SampleCount";

	private const string SignalCountKey = "SignalCount";

	private DigitalState[,] _data;

	private int[] _transitions;

	private bool _storeMemoryCompressed;

	private int _sampleCount;

	private int _signalCount;

	private int _signalIndexCount;

	public DigitalState this[int sample, int signal]
	{
		get
		{
			return _data[sample, _signalIndexCount - signal];
		}
		set
		{
			_data[sample, _signalIndexCount - signal] = value;
		}
	}

	public int SampleCount => _sampleCount;

	public int SignalCount => _signalCount;

	public ICollection DataCollection => _data;

	public DigitalData(int sampleCount, int signalCount)
	{
		_data = new DigitalState[sampleCount, signalCount];
		_transitions = new int[0];
		_storeMemoryCompressed = false;
		_sampleCount = sampleCount;
		_signalCount = signalCount;
		Init();
	}

	private void Init()
	{
		_signalIndexCount = _signalCount - 1;
	}

	private DigitalData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_data = (DigitalState[,])info.GetValue("Data", typeof(DigitalState[,]));
		_transitions = (int[])info.GetValue("Transitions", typeof(int[]));
		_storeMemoryCompressed = info.GetBoolean("StoreMemoryCompressed");
		_sampleCount = info.GetInt32("SampleCount");
		_signalCount = info.GetInt32("SignalCount");
		UnCompress();
		Init();
	}

	[SecurityCritical]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		Compress(out var _, out var _);
	}

	private void UnCompress()
	{
		if (_transitions.Length <= 0)
		{
			return;
		}
		int num = _transitions[_transitions.Length - 1] + 1;
		DigitalState[,] array = new DigitalState[num, SignalCount];
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			if (num2 + 1 < _transitions.Length && i >= _transitions[num2 + 1])
			{
				num2++;
			}
			Array.Copy(_data, num2 * SignalCount, array, i * SignalCount, SignalCount);
		}
		_data = array;
		_transitions = new int[0];
	}

	private bool SamplesEqual(int sampleIndex1, int sampleIndex2)
	{
		for (int i = 0; i < SignalCount; i++)
		{
			if (this[sampleIndex1, i] != this[sampleIndex2, i])
			{
				return false;
			}
		}
		return true;
	}

	private void Compress(out DigitalState[,] compressedData, out int[] transitions)
	{
		compressedData = _data;
		transitions = _transitions;
		if (transitions.Length != 0)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < SampleCount; i++)
		{
			list.Add(i);
			for (; i < SampleCount - 2 && SamplesEqual(i, i + 1); i++)
			{
			}
		}
		transitions = list.ToArray();
		compressedData = new DigitalState[transitions.Length, SignalCount];
		for (int j = 0; j < transitions.Length; j++)
		{
			Array.Copy(_data, transitions[j] * SignalCount, compressedData, j * SignalCount, SignalCount);
		}
	}

	public int FlopSignalIndex(int signalIndex)
	{
		return _signalIndexCount - signalIndex;
	}

	public void LoadData(DigitalState[,] data)
	{
		_data = data;
		_sampleCount = data.GetLength(0);
		_signalCount = data.GetLength(1);
		Init();
	}

	public DigitalState[,] GetData()
	{
		return _data;
	}

	public static void Copy(DigitalData sourceData, DigitalData destinationData, int sampleCount, int signalCount)
	{
		Copy(sourceData, 0, 0, destinationData, 0, 0, sampleCount, signalCount);
	}

	public static void Copy(DigitalData sourceData, int sourceSampleIndex, int sourceSignalIndex, DigitalData destinationData, int destinationSampleIndex, int destinationSignalIndex, int sampleCount, int signalCount)
	{
		sourceSignalIndex = sourceData.SignalCount - sourceSignalIndex - signalCount;
		destinationSignalIndex = destinationData.SignalCount - destinationSignalIndex - signalCount;
		for (int i = 0; i < sampleCount; i++)
		{
			int sourceIndex = sourceSampleIndex * sourceData.SignalCount + sourceSignalIndex;
			int destinationIndex = destinationSampleIndex * destinationData.SignalCount + destinationSignalIndex;
			Array.Copy(sourceData._data, sourceIndex, destinationData._data, destinationIndex, signalCount);
			sourceSampleIndex++;
			destinationSampleIndex++;
		}
	}

	public DigitalData Clone()
	{
		DigitalData digitalData = new DigitalData(SampleCount, SignalCount);
		Copy(this, digitalData, SampleCount, SignalCount);
		digitalData._transitions = _transitions;
		digitalData._storeMemoryCompressed = _storeMemoryCompressed;
		digitalData._sampleCount = _sampleCount;
		digitalData._signalCount = _signalCount;
		return digitalData;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}
}
