using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

[DebuggerTypeProxy(typeof(CollectionDebugView))]
[DataTypeDescriptor(typeof(GraphDataCollectionDescriptor<>))]
public class ChartCollection<TIndexData, TSampleData> : IList<Sample<TIndexData, TSampleData>>, ICollection<Sample<TIndexData, TSampleData>>, IEnumerable<Sample<TIndexData, TSampleData>>, IEnumerable, IGraphDataCollection where TIndexData : IComparable<TIndexData>
{
	private const int DefaultCapacity = 1024;

	private static readonly ReadOnlyCollection<Type> _dimensionDataTypes = new Type[2]
	{
		typeof(TIndexData),
		typeof(TSampleData)
	}.ToReadOnlyCollection();

	private readonly ChartDataStore<TIndexData> _indexDataStore;

	private readonly ChartDataStore<TSampleData> _sampleDataStore;

	public int Count => _sampleDataStore.Size;

	public int Capacity
	{
		get
		{
			return _sampleDataStore.Capacity;
		}
		set
		{
			value.GuardParam("value").GreaterThanZero();
			if (_sampleDataStore.Capacity != value)
			{
				_sampleDataStore.UpdateCapacity(value);
				_indexDataStore.UpdateCapacity(value);
				_sampleDataStore.InvalidateDataStore();
				_indexDataStore.InvalidateDataStore();
			}
		}
	}

	public Sample<TIndexData, TSampleData> this[int index]
	{
		get
		{
			index.GuardParam("index").IndexInRange(Count);
			return new Sample<TIndexData, TSampleData>(_indexDataStore[index], _sampleDataStore[index]);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	Sample<TIndexData, TSampleData> IList<Sample<TIndexData, TSampleData>>.this[int index]
	{
		get
		{
			return this[index];
		}
		set
		{
			throw ExceptionBuilderBase.NotSupported("ChartCollection cannot be modified, only appended");
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	bool ICollection<Sample<TIndexData, TSampleData>>.IsReadOnly => false;

	public event EventHandler<GraphCollectionChangedEventArgs> DataChanged;

	public ChartCollection()
		: this(1024)
	{
	}

	public ChartCollection(int capacity)
	{
		_sampleDataStore = new ChartDataStore<TSampleData>(capacity);
		_indexDataStore = new ChartDataStore<TIndexData>(capacity);
	}

	public override string ToString()
	{
		return "{0}: Capacity={1}, Count={2}".FormatWithCurrentCulture(GetType().GetDisplayName(), Capacity, Count);
	}

	public void Append(TIndexData index, TSampleData value)
	{
		AddElement(index, value);
		_sampleDataStore.InvalidateDataStore();
		_indexDataStore.InvalidateDataStore();
		OnDataChanged(new GraphCollectionChangedEventArgs(1));
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "indices", Justification = "Matches existing naming convention.")]
	public void Append(IList<TIndexData> indices, IList<TSampleData> values)
	{
		indices.GuardParam("indices").NotNull();
		values.GuardParam("values").NotNull().Satisfies(indices.Count == values.Count, "Collections must contain the same number of elements.", new object[0]);
		int count = values.Count;
		if (count > 0)
		{
			for (int i = 0; i < count; i++)
			{
				AddElement(indices[i], values[i]);
			}
			_sampleDataStore.InvalidateDataStore();
			_indexDataStore.InvalidateDataStore();
			OnDataChanged(new GraphCollectionChangedEventArgs(count));
		}
	}

	internal void AppendWithoutIndexValidation(IList<TIndexData> indices, IList<TSampleData> values)
	{
		indices.GuardParam("indices").NotNull();
		values.GuardParam("values").NotNull().Satisfies(indices.Count == values.Count, "Collections must contain the same number of elements.", new object[0]);
		int count = values.Count;
		if (count > 0)
		{
			_sampleDataStore.AddValues(values);
			_indexDataStore.AddValues(indices);
			_sampleDataStore.InvalidateDataStore();
			_indexDataStore.InvalidateDataStore();
			OnDataChanged(new GraphCollectionChangedEventArgs(count));
		}
	}

	public void Clear()
	{
		_indexDataStore.Clear();
		_sampleDataStore.Clear();
		OnDataChanged(new GraphCollectionChangedEventArgs(0));
	}

	protected virtual void OnDataChanged(GraphCollectionChangedEventArgs e)
	{
		if (DataChanged != null)
		{
			DataChanged(this, e);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	ReadOnlyCollection<Type> IGraphDataCollection.GetDataTypes()
	{
		return _dimensionDataTypes;
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	IBuffer[] IGraphDataCollection.GetDataBuffers(Trait decomposeOption)
	{
		IBuffer[] array = new IBuffer[2]
		{
			ChartBufferPool.CreateChartBuffer(_indexDataStore, Unit.None),
			ChartBufferPool.CreateChartBuffer(_sampleDataStore, Unit.None)
		};
		array[0].Traits.Add(MonotonicityTrait.StreamIncreasing);
		return array;
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	void IGraphDataCollection.LoadDataBuffers(IList<IBuffer> dimensionValues)
	{
		dimensionValues.GuardParam("dimensionValues").NotNull().NoNullElements()
			.BufferTypesAndSizesMatch(_dimensionDataTypes);
		Buffer<TIndexData> indices = dimensionValues[0].AssertType<Buffer<TIndexData>>(new string[0]);
		Buffer<TSampleData> values = dimensionValues[1].AssertType<Buffer<TSampleData>>(new string[0]);
		Append(indices, values);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	int IList<Sample<TIndexData, TSampleData>>.IndexOf(Sample<TIndexData, TSampleData> item)
	{
		int? num = null;
		IOpComparison<TIndexData> comparer = Default<TIndexData>.Comparer;
		int num2 = 0;
		while (!num.HasValue && num2 < Count)
		{
			Sample<TIndexData, TSampleData> sample = this[num2];
			if (sample.Equals(item))
			{
				num = num2;
			}
			else if (comparer.Compare(sample.Index, item.Index) > 0)
			{
				break;
			}
			num2++;
		}
		return num ?? (-1);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	void IList<Sample<TIndexData, TSampleData>>.Insert(int index, Sample<TIndexData, TSampleData> item)
	{
		throw ExceptionBuilderBase.NotSupported("ChartCollection cannot be inserted into, only appended");
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	void IList<Sample<TIndexData, TSampleData>>.RemoveAt(int index)
	{
		throw ExceptionBuilderBase.NotSupported("ChartCollection cannot be modified, only appended");
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Add(TIndexData index, TSampleData value)
	{
		Append(index, value);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	void ICollection<Sample<TIndexData, TSampleData>>.Add(Sample<TIndexData, TSampleData> item)
	{
		Append(item.Index, item.Value);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	bool ICollection<Sample<TIndexData, TSampleData>>.Contains(Sample<TIndexData, TSampleData> item)
	{
		return this.IndexOf(item) >= 0;
	}

	public void CopyTo(Sample<TIndexData, TSampleData>[] array, int arrayIndex)
	{
		int count = Count;
		array.GuardParam("array").NotNull();
		arrayIndex.GuardParam("arrayIndex").NonNegative().CopyToSufficientSize(array.Length, count);
		for (int i = 0; i < count; i++)
		{
			ref Sample<TIndexData, TSampleData> reference = ref array[arrayIndex + i];
			reference = this[i];
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	bool ICollection<Sample<TIndexData, TSampleData>>.Remove(Sample<TIndexData, TSampleData> item)
	{
		throw ExceptionBuilderBase.NotSupported("ChartCollection cannot be modified, only appended");
	}

	public IEnumerator<Sample<TIndexData, TSampleData>> GetEnumerator()
	{
		for (int i = 0; i < Count; i++)
		{
			yield return this[i];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal void CheckIndexValidity(TIndexData index)
	{
		int num = Count - 1;
		TIndexData right = ((num < 0) ? index : _indexDataStore[num]);
		bool isInRange = Default<TIndexData>.Comparer.Compare(index, right) >= 0;
		index.GuardParam("index").IsInRange(isInRange, "Index values must be increasing.", new object[0]);
	}

	private void AddElement(TIndexData index, TSampleData value)
	{
		CheckIndexValidity(index);
		_sampleDataStore.Add(value);
		_indexDataStore.Add(index);
	}
}
[DataTypeDescriptor(typeof(GraphDataCollectionDescriptor<>))]
public class ChartCollection<TSampleData> : ChartCollection<int, TSampleData>, IList<TSampleData>, ICollection<TSampleData>, IEnumerable<TSampleData>, IEnumerable
{
	public new TSampleData this[int index] => base[index].Value;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	TSampleData IList<TSampleData>.this[int index]
	{
		get
		{
			return this[index];
		}
		set
		{
			throw ExceptionBuilderBase.NotSupported("ChartCollection cannot be modified, only appended");
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	bool ICollection<TSampleData>.IsReadOnly => false;

	public ChartCollection()
	{
	}

	public ChartCollection(int capacity)
		: base(capacity)
	{
	}

	public void Append(TSampleData value)
	{
		int nextIndexValue = GetNextIndexValue();
		Append(nextIndexValue, value);
	}

	public void Append(IList<TSampleData> values)
	{
		int[] array = new int[values.Count];
		int num = GetNextIndexValue();
		for (int i = 0; i < values.Count; i++)
		{
			array[i] = num;
			num++;
		}
		AppendWithoutIndexValidation(array, values);
	}

	public void CopyTo(TSampleData[] array, int arrayIndex)
	{
		int count = Count;
		array.GuardParam("array").NotNull();
		arrayIndex.GuardParam("arrayIndex").NonNegative().CopyToSufficientSize(array.Length, count);
		for (int i = 0; i < count; i++)
		{
			array[arrayIndex + i] = this[i];
		}
	}

	IEnumerator<TSampleData> IEnumerable<TSampleData>.GetEnumerator()
	{
		for (int i = 0; i < Count; i++)
		{
			yield return this[i];
		}
	}

	private int GetNextIndexValue()
	{
		int num = Count - 1;
		if (num >= 0)
		{
			return base[num].Index + 1;
		}
		return 0;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public void Add(TSampleData item)
	{
		Append(item);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	bool ICollection<TSampleData>.Contains(TSampleData item)
	{
		return this.IndexOf(item) >= 0;
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	int IList<TSampleData>.IndexOf(TSampleData item)
	{
		return this.IndexOf(item);
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	void IList<TSampleData>.Insert(int index, TSampleData item)
	{
		throw ExceptionBuilderBase.NotSupported("ChartCollection cannot be inserted into, only appended");
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	bool ICollection<TSampleData>.Remove(TSampleData item)
	{
		throw ExceptionBuilderBase.NotSupported("ChartCollection cannot be modified, only appended");
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	void IList<TSampleData>.RemoveAt(int index)
	{
		throw ExceptionBuilderBase.NotSupported("ChartCollection cannot be modified, only appended");
	}
}
