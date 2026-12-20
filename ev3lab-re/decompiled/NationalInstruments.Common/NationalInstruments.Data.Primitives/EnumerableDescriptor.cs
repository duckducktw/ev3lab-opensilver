using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct EnumerableDescriptor<TEnumerable, TData> : IOpMultiSample<TEnumerable>, IDataTypeDescriptor<TEnumerable> where TEnumerable : IEnumerable<TData>
{
	private static readonly ReadOnlyCollection<Type> _dimensionDataTypes = new Type[2]
	{
		typeof(int),
		typeof(TData)
	}.ToReadOnlyCollection();

	private static Func<Buffer<TData>, object> _getCollection;

	public TEnumerable GetDefaultValue()
	{
		using Buffer<int> buffer = BufferPool.GetEmptyBuffer<int>();
		using Buffer<TData> buffer2 = BufferPool.GetEmptyBuffer<TData>();
		return Compose(new IBuffer[2] { buffer, buffer2 }, null);
	}

	public ReadOnlyCollection<Type> GetDimensionDataTypes(TEnumerable value, Trait decomposeOption)
	{
		value.GuardParam("value").Satisfies(!object.ReferenceEquals(value, null), GuardExceptions.CreateArgumentNullException, " ", new object[0]);
		return _dimensionDataTypes;
	}

	public IList<IBuffer> Decompose(TEnumerable value, Trait decomposeOption)
	{
		value.GuardParam("value").Satisfies(!object.ReferenceEquals(value, null), GuardExceptions.CreateArgumentNullException, " ", new object[0]);
		TData[] array = value.ToArray();
		Buffer<int> buffer = SequenceBufferPool.CreateIntervalBuffer(array.Length, Unit.None, 0, 1);
		buffer.Traits.Add(IndexBufferTrait.Instance);
		Buffer<TData> buffer2 = BufferPool.Default.GetBuffer(array, Unit.None);
		return new IBuffer[2] { buffer, buffer2 };
	}

	public TEnumerable Compose(IList<IBuffer> dimensionValues, Trait composeOption)
	{
		dimensionValues.GuardParam("dimensionValues").NotNull().BufferTypesAndSizesMatch(_dimensionDataTypes);
		if (_getCollection == null)
		{
			_getCollection = CommonDescriptorOperations.GetCollectionComposer<TData, TEnumerable>();
		}
		Buffer<TData> arg = dimensionValues[1].AssertType<Buffer<TData>>(new string[0]);
		return (TEnumerable)_getCollection(arg);
	}

	public override string ToString()
	{
		return GetType().GetDisplayName();
	}
}
