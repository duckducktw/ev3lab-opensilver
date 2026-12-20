using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.InteropServices;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct ObservableCollectionDescriptor<TCollection, TData> : IOpObservable<TCollection>, IOpMultiSample<TCollection>, IDataTypeDescriptor<TCollection> where TCollection : class, INotifyCollectionChanged, IList<TData>
{
	private static readonly ReadOnlyCollection<Type> _dimensionDataTypes = new Type[2]
	{
		typeof(int),
		typeof(TData)
	}.ToReadOnlyCollection();

	private static Func<Buffer<TData>, object> _getCollection;

	public TCollection GetDefaultValue()
	{
		using Buffer<int> buffer = BufferPool.GetEmptyBuffer<int>();
		using Buffer<TData> buffer2 = BufferPool.GetEmptyBuffer<TData>();
		return Compose(new IBuffer[2] { buffer, buffer2 }, null);
	}

	public ReadOnlyCollection<Type> GetDimensionDataTypes(TCollection value, Trait decomposeOption)
	{
		value.GuardParam("value").NotNull();
		return _dimensionDataTypes;
	}

	public IList<IBuffer> Decompose(TCollection value, Trait decomposeOption)
	{
		value.GuardParam("value").NotNull();
		TData[] samples = value.ToArray();
		Buffer<int> buffer = SequenceBufferPool.CreateIntervalBuffer(value.Count, Unit.None, 0, 1);
		buffer.Traits.Add(IndexBufferTrait.Instance);
		Buffer<TData> buffer2 = BufferPool.Default.GetBuffer(samples, Unit.None);
		return new IBuffer[2] { buffer, buffer2 };
	}

	public TCollection Compose(IList<IBuffer> dimensionValues, Trait composeOption)
	{
		dimensionValues.GuardParam("dimensionValues").NotNull().BufferTypesAndSizesMatch(_dimensionDataTypes);
		if (_getCollection == null)
		{
			_getCollection = CommonDescriptorOperations.GetCollectionComposer<TData, TCollection>();
		}
		Buffer<TData> arg = dimensionValues[1].AssertType<Buffer<TData>>(new string[0]);
		return (TCollection)_getCollection(arg);
	}

	public IValueObserver<TCollection> GetValueObserver(TCollection value, Trait decomposeOption)
	{
		ValueObserver<TCollection> valueObserver = new ValueObserver<TCollection>(this, decomposeOption, Subscribe, Unsubscribe);
		valueObserver.ObservedValue = value;
		return valueObserver;
	}

	public override string ToString()
	{
		return GetType().GetDisplayName();
	}

	private static object Subscribe(TCollection collection, EventHandler eventHandler)
	{
		NotifyCollectionChangedEventHandler notifyCollectionChangedEventHandler = eventHandler.Invoke;
		collection.CollectionChanged += notifyCollectionChangedEventHandler;
		return notifyCollectionChangedEventHandler;
	}

	private static void Unsubscribe(TCollection collection, object token)
	{
		NotifyCollectionChangedEventHandler value = token.AssertType<NotifyCollectionChangedEventHandler>(new string[0]);
		collection.CollectionChanged -= value;
	}
}
