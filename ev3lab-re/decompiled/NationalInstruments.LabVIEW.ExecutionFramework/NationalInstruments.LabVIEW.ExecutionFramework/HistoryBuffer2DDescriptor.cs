using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.Restricted;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct HistoryBuffer2DDescriptor<THistoryBuffer, TData> : IOpMultiSample<THistoryBuffer>, IDataTypeDescriptor<THistoryBuffer> where THistoryBuffer : I2DHistoryBuffer<TData>
{
	private static readonly ReadOnlyCollection<Type> _dimensionDataTypes = new Type[2]
	{
		typeof(double),
		typeof(HistoryBuffer<TData>)
	}.ToReadOnlyCollection();

	public THistoryBuffer GetDefaultValue()
	{
		int num = 0;
		return (THistoryBuffer)Activator.CreateInstance(typeof(THistoryBuffer), num);
	}

	public ReadOnlyCollection<Type> GetDimensionDataTypes(THistoryBuffer value, Trait decomposeOption)
	{
		return _dimensionDataTypes;
	}

	public IList<IBuffer> Decompose(THistoryBuffer value, Trait decomposeOption)
	{
		int width = value.Width;
		double[] samples = new double[width];
		HistoryBuffer<TData>[] array = new HistoryBuffer<TData>[width];
		int i;
		for (i = 0; i < width; i++)
		{
			HistoryBuffer<TData> historyBuffer = new HistoryBuffer<TData>(value.Capacity);
			historyBuffer.Append(Enumerable.Range(0, value.Count).Select((int xVal) =>
			{
				ref THistoryBuffer reference = ref value;
				int index = i;
				return reference[xVal, index];
			}));
			array[i] = historyBuffer;
		}
		Buffer<double> buffer = BufferPool.Default.GetBuffer(samples, Unit.None);
		buffer.Traits.Add(IndexBufferTrait.Instance);
		Buffer<HistoryBuffer<TData>> buffer2 = BufferPool.Default.GetBuffer(array, Unit.None);
		return new IBuffer[2] { buffer, buffer2 };
	}

	public THistoryBuffer Compose(IList<IBuffer> dimensionValues, Trait composeOption)
	{
		throw new NotImplementedException();
	}

	public IValueObserver<THistoryBuffer> GetValueObserver(THistoryBuffer value)
	{
		return null;
	}
}
