using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Internal;

internal static class JoinDataStore
{
	private interface IJoinDataStore<TData>
	{
		RawDataStore<TData>[] GetComponentDataStores();

		IEnumerable<int> GetEffectiveDataStoreIndices();
	}

	private sealed class SingleUniformJoinDataStore<TData> : RawDataStore<TData>, IJoinDataStore<TData>
	{
		private readonly RawDataStore<TData> _dataStore;

		private readonly int _totalSize;

		private readonly int _unitSize;

		public override TData this[int index]
		{
			get
			{
				if (index < 0 || index >= _totalSize)
				{
					throw ExceptionBuilderBase.IndexOutOfRange();
				}
				return _dataStore[index % _unitSize];
			}
			set
			{
				if (index < 0 || index >= _totalSize)
				{
					throw ExceptionBuilderBase.IndexOutOfRange();
				}
				_dataStore[index % _unitSize] = value;
			}
		}

		public override int Size => _totalSize;

		public override BufferPool BufferPool => _dataStore.BufferPool;

		public SingleUniformJoinDataStore(RawDataStore<TData> dataStore, int totalSize)
			: base(new RawDataStore[1] { dataStore })
		{
			_dataStore = dataStore;
			_totalSize = totalSize;
			_unitSize = _dataStore.Size;
			AddReference();
		}

		public override void AddReference()
		{
			_dataStore.AddReference();
		}

		public override void RemoveReference()
		{
			_dataStore.RemoveReference();
		}

		public override RawDataStore<TData> Copy()
		{
			RawDataStore<TData> dataStore = _dataStore.Copy();
			return new SingleUniformJoinDataStore<TData>(dataStore, _totalSize);
		}

		protected override RawDataStore<TData> SliceCore(int startIndex, int length)
		{
			return JoinDataStore.SliceCore((IJoinDataStore<TData>)this, startIndex, length);
		}

		public override RawDataStore<TResult> Transform<TResult>(Func<TData, TResult> transformer)
		{
			RawDataStore<TResult> dataStore = _dataStore.Transform(transformer);
			return new SingleUniformJoinDataStore<TResult>(dataStore, _totalSize);
		}

		public override RawDataStore<TResult> TryTransform<TResult>(TryTransform<TData, TResult> transformer, TResult fallbackResult, IList<int> invalidSamples)
		{
			int invalidIndex = -1;
			List<int> newInvalidSamples = new List<int>();
			RawDataStore<TResult> dataStore = TryTransformDataStore(_dataStore, transformer, fallbackResult, invalidSamples, 0, newInvalidSamples, ref invalidIndex);
			UpdateInvalidSamples(invalidSamples, newInvalidSamples, _totalSize, _unitSize);
			return new SingleUniformJoinDataStore<TResult>(dataStore, _totalSize);
		}

		public override RawDataStore<TData> TryTransformInPlace(Func<TData, TData> transformer)
		{
			return Transform(transformer);
		}

		public override RawDataStore<TData> TryTransformInPlace(Func<TData, int, TData> transformer)
		{
			return Transform(transformer);
		}

		RawDataStore<TData>[] IJoinDataStore<TData>.GetComponentDataStores()
		{
			return new RawDataStore<TData>[1] { _dataStore };
		}

		IEnumerable<int> IJoinDataStore<TData>.GetEffectiveDataStoreIndices()
		{
			int count = _totalSize / _unitSize;
			return Enumerable.Repeat(0, count);
		}
	}

	private sealed class MultipleUniformJoinDataStore<TData> : RawDataStore<TData>, IJoinDataStore<TData>
	{
		private readonly RawDataStore<TData>[] _dataStores;

		private readonly int _unitSize;

		public override TData this[int index]
		{
			get
			{
				RawDataStore<TData> rawDataStore = _dataStores[index / _unitSize];
				int index2 = index % _unitSize;
				return rawDataStore[index2];
			}
			set
			{
				RawDataStore<TData> rawDataStore = _dataStores[index / _unitSize];
				int index2 = index % _unitSize;
				rawDataStore[index2] = value;
			}
		}

		public override int Size => _unitSize * _dataStores.Length;

		public override BufferPool BufferPool => null;

		public MultipleUniformJoinDataStore(RawDataStore<TData>[] dataStores)
			: base((RawDataStore[])dataStores)
		{
			_dataStores = dataStores;
			_unitSize = _dataStores[0].Size;
			AddReference();
		}

		public override void AddReference()
		{
			RawDataStore<TData>[] dataStores = _dataStores;
			foreach (RawDataStore<TData> rawDataStore in dataStores)
			{
				rawDataStore.AddReference();
			}
		}

		public override void RemoveReference()
		{
			RawDataStore<TData>[] dataStores = _dataStores;
			foreach (RawDataStore<TData> rawDataStore in dataStores)
			{
				rawDataStore.RemoveReference();
			}
		}

		public override RawDataStore<TData> Copy()
		{
			RawDataStore<TData>[] array = new RawDataStore<TData>[_dataStores.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _dataStores[i].Copy();
			}
			return new MultipleUniformJoinDataStore<TData>(array);
		}

		protected override RawDataStore<TData> SliceCore(int startIndex, int length)
		{
			return JoinDataStore.SliceCore((IJoinDataStore<TData>)this, startIndex, length);
		}

		public override RawDataStore<TData> TryTransformInPlace(Func<TData, TData> transformer)
		{
			return Transform(transformer);
		}

		public override RawDataStore<TData> TryTransformInPlace(Func<TData, int, TData> transformer)
		{
			return Transform(transformer);
		}

		RawDataStore<TData>[] IJoinDataStore<TData>.GetComponentDataStores()
		{
			return _dataStores;
		}

		IEnumerable<int> IJoinDataStore<TData>.GetEffectiveDataStoreIndices()
		{
			return Enumerable.Range(0, _dataStores.Length);
		}
	}

	private sealed class SparseUniformJoinDataStore<TData> : RawDataStore<TData>, IJoinDataStore<TData>
	{
		private readonly RawDataStore<TData>[] _dataStores;

		private readonly int[] _dataStoreIndexTable;

		private readonly int _unitSize;

		public override TData this[int index]
		{
			get
			{
				int num = _dataStoreIndexTable[index / _unitSize];
				int index2 = index % _unitSize;
				RawDataStore<TData> rawDataStore = _dataStores[num];
				return rawDataStore[index2];
			}
			set
			{
				int num = _dataStoreIndexTable[index / _unitSize];
				int index2 = index % _unitSize;
				RawDataStore<TData> rawDataStore = _dataStores[num];
				rawDataStore[index2] = value;
			}
		}

		public override int Size => _unitSize * _dataStoreIndexTable.Length;

		public override BufferPool BufferPool => null;

		public SparseUniformJoinDataStore(RawDataStore<TData>[] dataStores, int[] dataStoreIndexTable)
			: base((RawDataStore[])dataStores)
		{
			_dataStores = dataStores;
			_dataStoreIndexTable = dataStoreIndexTable;
			_unitSize = _dataStores[0].Size;
			AddReference();
		}

		public override void AddReference()
		{
			RawDataStore<TData>[] dataStores = _dataStores;
			foreach (RawDataStore<TData> rawDataStore in dataStores)
			{
				rawDataStore.AddReference();
			}
		}

		public override void RemoveReference()
		{
			RawDataStore<TData>[] dataStores = _dataStores;
			foreach (RawDataStore<TData> rawDataStore in dataStores)
			{
				rawDataStore.RemoveReference();
			}
		}

		public override RawDataStore<TData> Copy()
		{
			RawDataStore<TData>[] array = new RawDataStore<TData>[_dataStores.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _dataStores[i].Copy();
			}
			return new SparseUniformJoinDataStore<TData>(array, _dataStoreIndexTable);
		}

		protected override RawDataStore<TData> SliceCore(int startIndex, int length)
		{
			return JoinDataStore.SliceCore((IJoinDataStore<TData>)this, startIndex, length);
		}

		public override RawDataStore<TResult> Transform<TResult>(Func<TData, TResult> transformer)
		{
			RawDataStore<TResult>[] array = new RawDataStore<TResult>[_dataStores.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _dataStores[i].Transform(transformer);
			}
			return new SparseUniformJoinDataStore<TResult>(array, _dataStoreIndexTable);
		}

		public override RawDataStore<TResult> TryTransform<TResult>(TryTransform<TData, TResult> transformer, TResult fallbackResult, IList<int> invalidSamples)
		{
			if (_dataStoreIndexTable.Length == _dataStores.Length)
			{
				return base.TryTransform(transformer, fallbackResult, invalidSamples);
			}
			RawDataStore<TResult>[] dataStores = JoinDataStore.TryTransform((IJoinDataStore<TData>)this, transformer, fallbackResult, invalidSamples);
			return new SparseUniformJoinDataStore<TResult>(dataStores, _dataStoreIndexTable);
		}

		public override RawDataStore<TData> TryTransformInPlace(Func<TData, TData> transformer)
		{
			return Transform(transformer);
		}

		public override RawDataStore<TData> TryTransformInPlace(Func<TData, int, TData> transformer)
		{
			return Transform(transformer);
		}

		RawDataStore<TData>[] IJoinDataStore<TData>.GetComponentDataStores()
		{
			return _dataStores;
		}

		IEnumerable<int> IJoinDataStore<TData>.GetEffectiveDataStoreIndices()
		{
			return _dataStoreIndexTable;
		}
	}

	private sealed class NonuniformJoinDataStore<TData> : RawDataStore<TData>, IJoinDataStore<TData>
	{
		private readonly RawDataStore<TData>[] _dataStores;

		private readonly int[] _dataStoreIndexTable;

		private readonly int[] _valueIndexTable;

		private readonly int _totalSize;

		public override TData this[int index]
		{
			get
			{
				int tableIndex = GetTableIndex(index);
				int num = _dataStoreIndexTable[tableIndex];
				int index2 = index - _valueIndexTable[tableIndex];
				RawDataStore<TData> rawDataStore = _dataStores[num];
				return rawDataStore[index2];
			}
			set
			{
				int tableIndex = GetTableIndex(index);
				int num = _dataStoreIndexTable[tableIndex];
				int index2 = index - _valueIndexTable[tableIndex];
				RawDataStore<TData> rawDataStore = _dataStores[num];
				rawDataStore[index2] = value;
			}
		}

		public override int Size => _totalSize;

		public override BufferPool BufferPool => null;

		public NonuniformJoinDataStore(RawDataStore<TData>[] dataStores, int[] dataStoreIndexTable, int[] valueIndexTable, int totalSize)
			: base((RawDataStore[])dataStores)
		{
			_dataStores = dataStores;
			_dataStoreIndexTable = dataStoreIndexTable;
			_valueIndexTable = valueIndexTable;
			_totalSize = totalSize;
			AddReference();
		}

		public override void AddReference()
		{
			RawDataStore<TData>[] dataStores = _dataStores;
			foreach (RawDataStore<TData> rawDataStore in dataStores)
			{
				rawDataStore.AddReference();
			}
		}

		public override void RemoveReference()
		{
			RawDataStore<TData>[] dataStores = _dataStores;
			foreach (RawDataStore<TData> rawDataStore in dataStores)
			{
				rawDataStore.RemoveReference();
			}
		}

		public override RawDataStore<TData> Copy()
		{
			RawDataStore<TData>[] array = new RawDataStore<TData>[_dataStores.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _dataStores[i].Copy();
			}
			return new NonuniformJoinDataStore<TData>(array, _dataStoreIndexTable, _valueIndexTable, _totalSize);
		}

		protected override RawDataStore<TData> SliceCore(int startIndex, int length)
		{
			return JoinDataStore.SliceCore((IJoinDataStore<TData>)this, startIndex, length);
		}

		public override RawDataStore<TResult> Transform<TResult>(Func<TData, TResult> transformer)
		{
			RawDataStore<TResult>[] array = new RawDataStore<TResult>[_dataStores.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _dataStores[i].Transform(transformer);
			}
			return new NonuniformJoinDataStore<TResult>(array, _dataStoreIndexTable, _valueIndexTable, _totalSize);
		}

		public override RawDataStore<TResult> TryTransform<TResult>(TryTransform<TData, TResult> transformer, TResult fallbackResult, IList<int> invalidSamples)
		{
			if (_dataStoreIndexTable.Length == _dataStores.Length)
			{
				return base.TryTransform(transformer, fallbackResult, invalidSamples);
			}
			RawDataStore<TResult>[] dataStores = JoinDataStore.TryTransform((IJoinDataStore<TData>)this, transformer, fallbackResult, invalidSamples);
			return new NonuniformJoinDataStore<TResult>(dataStores, _dataStoreIndexTable, _valueIndexTable, _totalSize);
		}

		public override RawDataStore<TData> TryTransformInPlace(Func<TData, TData> transformer)
		{
			return Transform(transformer);
		}

		public override RawDataStore<TData> TryTransformInPlace(Func<TData, int, TData> transformer)
		{
			return Transform(transformer);
		}

		private int GetTableIndex(int index)
		{
			int num = Array.BinarySearch(_valueIndexTable, index);
			if (num < 0)
			{
				num = ~num - 1;
			}
			return num;
		}

		RawDataStore<TData>[] IJoinDataStore<TData>.GetComponentDataStores()
		{
			return _dataStores;
		}

		IEnumerable<int> IJoinDataStore<TData>.GetEffectiveDataStoreIndices()
		{
			return _dataStoreIndexTable;
		}
	}

	public static RawDataStore<TData> Join<TData>(IEnumerable<RawDataStore<TData>> dataStores, out NamedIndicesTrait joinLocations)
	{
		int num = 0;
		HashSet<int> hashSet = new HashSet<int>();
		List<KeyValuePair<int, RawDataStore<TData>>> list = new List<KeyValuePair<int, RawDataStore<TData>>>();
		LazyMap<RawDataStore<TData>, int> uniqueDataStores = null;
		uniqueDataStores = new LazyMap<RawDataStore<TData>, int>((RawDataStore<TData> _) => uniqueDataStores.CurrentCount);
		foreach (RawDataStore<TData> dataStore in dataStores)
		{
			if (dataStore.Size != 0)
			{
				RawDataStore<TData>[] componentDataStores = GetComponentDataStores(dataStore);
				RawDataStore<TData>[] array = componentDataStores;
				foreach (RawDataStore<TData> rawDataStore in array)
				{
					_ = uniqueDataStores[rawDataStore];
					list.Add(new KeyValuePair<int, RawDataStore<TData>>(num, rawDataStore));
					int size = rawDataStore.Size;
					hashSet.Add(size);
					num += size;
				}
			}
		}
		int count = list.Count;
		int currentCount = uniqueDataStores.CurrentCount;
		RawDataStore<TData> rawDataStore2;
		if (currentCount == 0)
		{
			rawDataStore2 = EmptyDataStore<TData>.Instance;
			joinLocations = null;
		}
		else if (count == 1)
		{
			rawDataStore2 = uniqueDataStores.CurrentKeys.First();
			rawDataStore2.AddReference();
			joinLocations = null;
		}
		else
		{
			joinLocations = new NamedIndicesTrait(new TraitScope(0, num), "Join Locations", from kvp in list.Skip(1)
				select kvp.Key);
			RawDataStore<TData>[] array2 = new RawDataStore<TData>[currentCount];
			foreach (KeyValuePair<RawDataStore<TData>, int> currentItem in uniqueDataStores.CurrentItems)
			{
				array2[currentItem.Value] = currentItem.Key;
			}
			bool flag = hashSet.Count == 1;
			if (flag && currentCount == 1)
			{
				rawDataStore2 = new SingleUniformJoinDataStore<TData>(array2[0], num);
			}
			else if (flag && currentCount == count)
			{
				rawDataStore2 = new MultipleUniformJoinDataStore<TData>(array2);
			}
			else
			{
				int[] array3 = new int[list.Count];
				int[] array4 = new int[list.Count];
				for (int num3 = 0; num3 < list.Count; num3++)
				{
					KeyValuePair<int, RawDataStore<TData>> keyValuePair = list[num3];
					array3[num3] = uniqueDataStores[keyValuePair.Value];
					array4[num3] = keyValuePair.Key;
				}
				rawDataStore2 = ((!flag) ? ((RawDataStore<TData>)new NonuniformJoinDataStore<TData>(array2, array3, array4, num)) : ((RawDataStore<TData>)new SparseUniformJoinDataStore<TData>(array2, array3)));
			}
		}
		return rawDataStore2;
	}

	private static RawDataStore<TData>[] GetComponentDataStores<TData>(RawDataStore<TData> dataStore)
	{
		if (!(dataStore is IJoinDataStore<TData> joinDataStore))
		{
			return new RawDataStore<TData>[1] { dataStore };
		}
		return joinDataStore.GetComponentDataStores();
	}

	private static RawDataStore<TData> SliceCore<TData>(IJoinDataStore<TData> dataStore, int startIndex, int length)
	{
		List<RawDataStore<TData>> list = new List<RawDataStore<TData>>();
		RawDataStore<TData>[] componentDataStores = dataStore.GetComponentDataStores();
		foreach (int effectiveDataStoreIndex in dataStore.GetEffectiveDataStoreIndices())
		{
			RawDataStore<TData> rawDataStore = componentDataStores[effectiveDataStoreIndex];
			int size = rawDataStore.Size;
			if (startIndex < size)
			{
				int num = Math.Min(length, size - startIndex);
				RawDataStore<TData> item = rawDataStore.Slice(startIndex, num);
				list.Add(item);
				startIndex = 0;
				length -= num;
			}
			else if (startIndex > 0)
			{
				startIndex -= size;
			}
			if (length <= 0)
			{
				break;
			}
		}
		RawDataStore<TData> result = Join(list, out var _);
		list.ForEach((RawDataStore<TData> d) =>
		{
			d.RemoveReference();
		});
		return result;
	}

	private static RawDataStore<TResult> TryTransformDataStore<TData, TResult>(RawDataStore<TData> dataStore, TryTransform<TData, TResult> transformer, TResult fallbackResult, IList<int> invalidSamples, int invalidSampleOffset, List<int> newInvalidSamples, ref int invalidIndex)
	{
		int size = dataStore.Size;
		AllocatingBufferPool allocatingBufferPool = (dataStore.BufferPool as AllocatingBufferPool) ?? BufferPool.Default;
		RawDataStore<TResult> rawDataStore = allocatingBufferPool.GetRawDataStore<TResult>(size);
		int num = invalidSamples.GetNextIndexValue(ref invalidIndex) - invalidSampleOffset;
		for (int i = 0; i < size; i++)
		{
			bool flag = i != num;
			if (flag && transformer(dataStore[i], out var result))
			{
				rawDataStore[i] = result;
				continue;
			}
			rawDataStore[i] = fallbackResult;
			if (flag)
			{
				newInvalidSamples.Add(i + invalidSampleOffset);
			}
			else
			{
				num = invalidSamples.GetNextIndexValue(ref invalidIndex) - invalidSampleOffset;
			}
		}
		return rawDataStore;
	}

	private static void UpdateInvalidSamples(IList<int> invalidSamples, List<int> newInvalidSamples, int totalSize, int offset)
	{
		if (newInvalidSamples.Count == 0)
		{
			return;
		}
		int num = -1;
		while (newInvalidSamples[0] < totalSize)
		{
			for (int i = 0; i < newInvalidSamples.Count; i++)
			{
				int num2 = newInvalidSamples[i];
				newInvalidSamples[i] += offset;
				do
				{
					num++;
				}
				while (num < invalidSamples.Count && num2 > invalidSamples[num]);
				invalidSamples.Insert(num, num2);
			}
		}
	}

	private static RawDataStore<TResult>[] TryTransform<TData, TResult>(IJoinDataStore<TData> joinDataStore, TryTransform<TData, TResult> transformer, TResult fallbackResult, IList<int> invalidSamples)
	{
		int num = 0;
		int invalidIndex = 0;
		List<int> list = new List<int>();
		RawDataStore<TData>[] componentDataStores = joinDataStore.GetComponentDataStores();
		int[][] array = new int[componentDataStores.Length][];
		RawDataStore<TResult>[] array2 = new RawDataStore<TResult>[componentDataStores.Length];
		foreach (int effectiveDataStoreIndex in joinDataStore.GetEffectiveDataStoreIndices())
		{
			invalidIndex--;
			RawDataStore<TData> rawDataStore = componentDataStores[effectiveDataStoreIndex];
			if (array2[effectiveDataStoreIndex] == null)
			{
				int count = list.Count;
				array2[effectiveDataStoreIndex] = TryTransformDataStore(rawDataStore, transformer, fallbackResult, invalidSamples, num, list, ref invalidIndex);
				int num2 = list.Count - count;
				if (num2 > 0)
				{
					int[] array3 = (array[effectiveDataStoreIndex] = new int[num2]);
					for (int i = 0; i < array3.Length; i++)
					{
						array3[i] = list[count + i] - num;
					}
				}
				num += rawDataStore.Size;
				continue;
			}
			int[] array4 = array[effectiveDataStoreIndex];
			if (array4 != null)
			{
				int[] array5 = array4;
				foreach (int num3 in array5)
				{
					list.Add(num3 + num);
				}
			}
			num += rawDataStore.Size;
			int nextIndexValue;
			do
			{
				nextIndexValue = invalidSamples.GetNextIndexValue(ref invalidIndex);
			}
			while (nextIndexValue >= 0 && nextIndexValue < num);
		}
		UpdateInvalidSamples(invalidSamples, list, num, num);
		return array2;
	}
}
