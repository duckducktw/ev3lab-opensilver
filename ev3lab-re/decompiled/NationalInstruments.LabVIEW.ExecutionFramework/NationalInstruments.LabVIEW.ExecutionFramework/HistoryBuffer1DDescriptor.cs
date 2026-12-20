using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.Restricted;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct HistoryBuffer1DDescriptor<THistoryBuffer, TData> : IOpMultiSample<THistoryBuffer>, IDataTypeDescriptor<THistoryBuffer> where THistoryBuffer : IHistoryBuffer<TData>
{
	private static readonly ReadOnlyCollection<Type> _dimensionDataTypes = new Type[2]
	{
		typeof(double),
		typeof(TData)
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
		int count = ((IHistoryBuffer)value).Count;
		double[] array = new double[count];
		TData[] array2 = new TData[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = value.TotalCount - count + i;
			array2[i] = value[i];
		}
		Buffer<double> buffer = BufferPool.Default.GetBuffer(array, Unit.None);
		buffer.Traits.Add(IndexBufferTrait.Instance);
		Buffer<TData> buffer2 = BufferPool.Default.GetBuffer(array2, Unit.None);
		return new IBuffer[2] { buffer, buffer2 };
	}

	public THistoryBuffer Compose(IList<IBuffer> dimensionValues, Trait decomposeOption)
	{
		throw new NotImplementedException();
	}

	public IValueObserver<THistoryBuffer> GetValueObserver(THistoryBuffer value)
	{
		return null;
	}
}
