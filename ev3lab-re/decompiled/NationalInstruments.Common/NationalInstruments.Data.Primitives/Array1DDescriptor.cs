using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct Array1DDescriptor<TData> : IOpMultiSample<TData[]>, IDataTypeDescriptor<TData[]>
{
	private static readonly ReadOnlyCollection<Type> _dimensionDataTypes = new Type[2]
	{
		typeof(int),
		typeof(TData)
	}.ToReadOnlyCollection();

	public TData[] GetDefaultValue()
	{
		return new TData[0];
	}

	public ReadOnlyCollection<Type> GetDimensionDataTypes(TData[] value, Trait decomposeOption)
	{
		value.GuardParam("value").NotNull();
		return _dimensionDataTypes;
	}

	public IList<IBuffer> Decompose(TData[] value, Trait decomposeOption)
	{
		value.GuardParam("value").NotNull();
		Buffer<int> buffer = SequenceBufferPool.CreateIntervalBuffer(value.Length, Unit.None, 0, 1);
		buffer.Traits.Add(IndexBufferTrait.Instance);
		Buffer<TData> buffer2 = BufferPool.Default.GetBuffer(value, Unit.None);
		return new IBuffer[2] { buffer, buffer2 };
	}

	public TData[] Compose(IList<IBuffer> dimensionValues, Trait composeOption)
	{
		dimensionValues.GuardParam("dimensionValues").NotNull().BufferTypesAndSizesMatch(_dimensionDataTypes);
		Buffer<TData> buffer = dimensionValues[1].AssertType<Buffer<TData>>(new string[0]);
		TData[] array = new TData[buffer.Size];
		buffer.CopyTo(array, 0);
		return array;
	}

	public override string ToString()
	{
		return GetType().GetDisplayName();
	}
}
