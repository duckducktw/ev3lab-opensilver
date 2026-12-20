using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT009:PublicTypesAreNotInInternalNamespaces", Justification = "OK")]
public sealed class DefaultPipelineDataProcessor : DataProcessorBase
{
	private static readonly IGenericMaker<Func<IBuffer, bool, IList<int>>> _getSplitIndicesMaker = GenericMemberUtility.CreateMethodMaker<IBuffer, bool, IList<int>>(new Expression<Func<IList<int>>>[1]
	{
		() => GetSplitIndices<double, DoubleDescriptor>(null, splitAtAnyChange: false)
	});

	private static readonly IGenericMaker<Func<IBuffer, IList<int>, IList<IBuffer>>> _splitBufferMaker = GenericMemberUtility.CreateMethodMaker<IBuffer, IList<int>, IList<IBuffer>>(new Expression<Func<IList<IBuffer>>>[1]
	{
		() => SplitBuffer<double>(null, null)
	});

	private readonly Trait _decomposeOption;

	private readonly LazyMap<int, DefaultDataItemDescription> _descriptionLookup;

	private readonly Dictionary<int, RelativeDataCollection> _receivedPipelineData;

	private readonly Dictionary<DefaultDataItemDescription, Dictionary<PipelineTargetPort, IBuffer>> _observedPipelineData;

	private readonly ScopedFlag _processingData = new ScopedFlag("Processing Data");

	private Pair<Type, Func<object, IEnumerable<object>>> _splitDataSource;

	public override bool IsProcessingData => _processingData.Value;

	private IDefaultDataProcessorTarget GraphOwner => Owner.AssertType<IDefaultDataProcessorTarget>(new string[0]);

	private DefaultPipelineBuilder PipelineBuilder { get; set; }

	public DefaultPipelineDataProcessor(Trait decomposeOption)
	{
		_decomposeOption = decomposeOption;
		Func<int, DefaultDataItemDescription> initialize = (int dataIndex) => new DefaultDataItemDescription(GraphOwner, dataIndex);
		_descriptionLookup = new LazyMap<int, DefaultDataItemDescription>(initialize);
		_observedPipelineData = new Dictionary<DefaultDataItemDescription, Dictionary<PipelineTargetPort, IBuffer>>();
		_receivedPipelineData = new Dictionary<int, RelativeDataCollection>();
	}

	public IList<IBuffer> GetRawData(int dataIndex)
	{
		IList<IBuffer> list = null;
		if (_descriptionLookup.TryGetCurrent(dataIndex, out var value))
		{
			list = value.GetRawData();
		}
		return list ?? ((IList<IBuffer>)Default<IBuffer>.EmptyArray);
	}

	protected override void OnOwnerInitialized()
	{
		PipelineBuilder = new DefaultPipelineBuilder(GraphOwner, ShouldProcessData, ReceiveData, _decomposeOption);
	}

	protected override IEnumerable<object> SplitDataSourceCore(object dataSource)
	{
		EnsureSplitFunction(dataSource);
		return _splitDataSource.Item2(dataSource);
	}

	public override void ClearDataSource()
	{
		_splitDataSource.Item2?.Invoke(null);
	}

	protected override void ProcessDataCore(IDictionary<int, object> changedData)
	{
		using (_processingData.SetFlag())
		{
			DefaultDataItemDescription[] descriptions = UpdatePipelines(changedData);
			PreparePipelinesForDataUpdate(descriptions);
			PublishRawData(descriptions, changedData);
			SendDataToOwner(changedData.Keys);
		}
	}

	protected override bool RemapDataCore(ICollection<int> dataIndices)
	{
		if (IsProcessingData || dataIndices.Any((int i) => !_descriptionLookup.CurrentlyContainsKey(i)))
		{
			return false;
		}
		using (_processingData.SetFlag())
		{
			DefaultDataItemDescription[] descriptions = dataIndices.Select((int i) => _descriptionLookup[i]).ToArray();
			ICollection<int> dataIndices2 = PublishCachedData(descriptions);
			SendDataToOwner(dataIndices2);
			return true;
		}
	}

	public override bool Invalidate()
	{
		if (IsProcessingData)
		{
			return false;
		}
		foreach (DefaultDataItemDescription currentValue in _descriptionLookup.CurrentValues)
		{
			currentValue.Renderer = null;
		}
		return _descriptionLookup.CurrentCount > 0;
	}

	private DefaultDataItemDescription[] UpdatePipelines(IDictionary<int, object> changedData)
	{
		int num = 0;
		DefaultDataItemDescription[] array = new DefaultDataItemDescription[changedData.Count];
		foreach (int key in changedData.Keys)
		{
			DefaultDataItemDescription defaultDataItemDescription = _descriptionLookup[key];
			defaultDataItemDescription.DataSource = changedData[key];
			array[num] = defaultDataItemDescription;
			num++;
		}
		if (!PipelineBuilder.ArePipelinesCompatible(array))
		{
			PipelineBuilder.BuildPipelines(_descriptionLookup.CurrentValues);
		}
		return array;
	}

	private bool ShouldProcessData(DefaultDataItemDescription description, IDictionary<PipelineTargetPort, IBuffer> data)
	{
		bool isProcessingData = IsProcessingData;
		if (!isProcessingData)
		{
			if (_observedPipelineData.Count == 0)
			{
				GraphOwner.Dispatcher.BeginInvoke((Action)ProcessObservedData);
			}
			if (!_observedPipelineData.TryGetValue(description, out var value))
			{
				_observedPipelineData.Add(description, new Dictionary<PipelineTargetPort, IBuffer>(data));
			}
			else
			{
				foreach (PipelineTargetPort key in data.Keys)
				{
					IBuffer buffer = data[key];
					if (value.TryGetValue(key, out var value2))
					{
						NewSamplesTrait newSamplesTrait = buffer.Traits.GetTraits<NewSamplesTrait>(TraitScope.BufferScope).FirstOrDefault();
						if (newSamplesTrait != null)
						{
							int count = newSamplesTrait.Count;
							NamedValueTrait namedTrait = NamedValueTrait.GetNamedTrait(value2.Traits, TraitScope.BufferScope, "New Samples Aggregator");
							if (namedTrait != null)
							{
								count += namedTrait.Value.AssertType<int>(new string[0]);
							}
							else
							{
								NewSamplesTrait item = value2.Traits.GetTraits<NewSamplesTrait>(TraitScope.BufferScope).FirstOrDefault();
								count += item.GetValueOrDefault((NewSamplesTrait s) => s.Count);
							}
							namedTrait = new NamedValueTrait("New Samples Aggregator", count);
							buffer.Traits.Add(namedTrait);
						}
						value2.Dispose();
					}
					value[key] = buffer;
				}
			}
		}
		return isProcessingData;
	}

	private void ProcessObservedData()
	{
		using (_processingData.SetFlag())
		{
			DefaultDataItemDescription[] descriptions = _observedPipelineData.Keys.ToArray();
			PreparePipelinesForDataUpdate(descriptions);
			int[] dataIndices = PublishObservedData(descriptions);
			_observedPipelineData.Clear();
			SendDataToOwner(dataIndices);
		}
	}

	private void PreparePipelinesForDataUpdate(DefaultDataItemDescription[] descriptions)
	{
		if (descriptions.Length == _descriptionLookup.CurrentCount)
		{
			return;
		}
		IEnumerable<IGrouping<DefaultAdjusterStep, DefaultDataItemDescription>> enumerable = from d in descriptions
			where d.Pipeline != null
			group d by d.Pipeline.Adjuster;
		foreach (IGrouping<DefaultAdjusterStep, DefaultDataItemDescription> item in enumerable)
		{
			DefaultAdjusterStep key = item.Key;
			IEnumerable<DefaultDataItemDescription> enumerable2 = key.Descriptions.Except(item);
			foreach (DefaultDataItemDescription item2 in enumerable2)
			{
				key.PrepopulateData(item2);
			}
		}
	}

	private void PublishRawData(DefaultDataItemDescription[] descriptions, IDictionary<int, object> changedData)
	{
		foreach (DefaultDataItemDescription defaultDataItemDescription in descriptions)
		{
			DefaultPipeline pipeline = defaultDataItemDescription.Pipeline;
			if (defaultDataItemDescription.HasRenderableData)
			{
				object data = changedData[defaultDataItemDescription.DataIndex];
				pipeline.ReceiveRawData(data);
			}
			else
			{
				pipeline?.Adjuster.PrepopulateData(defaultDataItemDescription);
				ReceiveData(defaultDataItemDescription.DataIndex, RelativeDataCollection.Empty);
			}
		}
	}

	private static ICollection<int> PublishCachedData(DefaultDataItemDescription[] descriptions)
	{
		List<int> list = new List<int>();
		foreach (DefaultDataItemDescription defaultDataItemDescription in descriptions)
		{
			DefaultPipeline pipeline = defaultDataItemDescription.Pipeline;
			if (pipeline != null)
			{
				IBuffer[] rawData = defaultDataItemDescription.GetRawData();
				if (rawData != null)
				{
					list.Add(defaultDataItemDescription.DataIndex);
					pipeline.ReceiveCachedData(rawData);
					rawData.DisposeAll();
				}
			}
		}
		return list;
	}

	private int[] PublishObservedData(DefaultDataItemDescription[] descriptions)
	{
		int[] array = new int[descriptions.Length];
		for (int i = 0; i < descriptions.Length; i++)
		{
			DefaultDataItemDescription defaultDataItemDescription = descriptions[i];
			Dictionary<PipelineTargetPort, IBuffer> data = _observedPipelineData[defaultDataItemDescription];
			array[i] = defaultDataItemDescription.DataIndex;
			defaultDataItemDescription.Pipeline.Adjuster.ProcessData(data);
		}
		return array;
	}

	private void ReceiveData(int dataIndex, RelativeDataCollection data)
	{
		_receivedPipelineData.Add(dataIndex, data);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "dataIndices", Justification = "TODO")]
	private void SendDataToOwner(ICollection<int> dataIndices)
	{
		if (_receivedPipelineData.Count > 0)
		{
			GraphOwner.ReceiveData(_receivedPipelineData);
			_receivedPipelineData.Clear();
		}
	}

	private void EnsureSplitFunction(object dataSource)
	{
		Type type = dataSource.GetType();
		if ((object)_splitDataSource.Item1 == type)
		{
			return;
		}
		ClearDataSource();
		IRenderablePlot renderablePlot = Proxy.UnwrapTo<IRenderablePlot>(GraphOwner.AllPlots[0]);
		Func<object, IEnumerable<object>> item;
		using (DefaultDataItemDescription defaultDataItemDescription = new DefaultDataItemDescription(GraphOwner, 0))
		{
			using DecomposeStep decomposeStep = new DecomposeStep(dataSource, _decomposeOption);
			defaultDataItemDescription.Renderer = renderablePlot.ActualRenderer;
			int count = decomposeStep.SourcePorts.Count;
			int dimensionOffset = defaultDataItemDescription.GetDimensionOffset(count, decomposeStep.IndexDataCount);
			if (dimensionOffset <= 0)
			{
				item = EnumerableExtensions.MakeEnumerable;
			}
			else
			{
				int usedDataCount = count - dimensionOffset;
				ReadOnlyCollection<IDescriptorHelper> decomposeHelpers = decomposeStep.DecomposeHelpers;
				IList<IBuffer> initialBuffers = decomposeStep.GetInitialBuffers();
				item = GetSplitFunction(dataSource, usedDataCount, decomposeHelpers, initialBuffers);
				initialBuffers.DisposeAll();
			}
		}
		_splitDataSource = Pair.Create(type, item);
	}

	private Func<object, IEnumerable<object>> GetSplitFunction(object dataSource, int usedDataCount, ReadOnlyCollection<IDescriptorHelper> decomposeHelpers, IList<IBuffer> buffers)
	{
		List<Type> list = new List<Type>();
		int num = -1;
		int num2 = -1;
		int target = 1;
		int num3 = 0;
		int num4 = decomposeHelpers.Count - 1;
		while (num2 < 0 && num4 > 1)
		{
			IDescriptorHelper descriptorHelper = decomposeHelpers[num4];
			if (num3 == usedDataCount)
			{
				num4.UseIfLarger(ref target);
				if (descriptorHelper != null)
				{
					num = num4;
				}
				else if (num > 0)
				{
					num2 = num4;
				}
			}
			else if (descriptorHelper == null)
			{
				num3++;
				list.Insert(0, buffers[num4].DataType);
			}
			num4--;
		}
		Func<object, IEnumerable<object>> func;
		bool flag;
		if (num == 2 && decomposeHelpers[num].IsMultiSample && dataSource is IEnumerable)
		{
			func = DataSourceAsEnumerable;
			flag = true;
		}
		else if (num2 < 0 && decomposeHelpers[target] != null)
		{
			func = EnumerableExtensions.MakeEnumerable;
			flag = false;
		}
		else if (num2 < 0)
		{
			func = GetDataSourceReferencesAtIndexChanges(decomposeHelpers, target, list.ToReadOnlyCollection());
			flag = true;
		}
		else
		{
			IBuffer buffer = buffers[num - 1];
			func = SplitDataSourceAtIndexChanges(decomposeHelpers, num, buffer.DataType);
			flag = true;
		}
		IDescriptorHelper descriptorHelper2 = decomposeHelpers[0];
		if (flag && descriptorHelper2.IsObservable)
		{
			func = MonitorDataSource(func, descriptorHelper2);
		}
		return func;
	}

	private Func<object, IEnumerable<object>> MonitorDataSource(Func<object, IEnumerable<object>> splitCore, IDescriptorHelper rootHelper)
	{
		object observer = null;
		EventHandler<ObservedValueChangedEventArgs> handler = null;
		return (object dataSource) =>
		{
			if (handler != null)
			{
				rootHelper.UnregisterValueChangedHandler(handler, observer);
				observer = null;
				handler = null;
			}
			if (dataSource == null)
			{
				return (IEnumerable<object>)null;
			}
			handler = (object s, ObservedValueChangedEventArgs e) =>
			{
				e.Buffers.DisposeAll();
				IEnumerable<object> plotSources = splitCore(dataSource);
				OnDataSourceChanged(plotSources);
			};
			rootHelper.RegisterValueChangedHandler(dataSource, _decomposeOption, handler, ref observer);
			return splitCore(dataSource);
		};
	}

	private static IEnumerable<object> DataSourceAsEnumerable(object dataSource)
	{
		if (dataSource == null)
		{
			return null;
		}
		return (dataSource as IEnumerable<object>) ?? dataSource.AssertType<IEnumerable>(new string[0]).Cast<object>();
	}

	private Func<object, IEnumerable<object>> GetDataSourceReferencesAtIndexChanges(IList<IDescriptorHelper> decomposeHelpers, int indexBufferIndex, ReadOnlyCollection<Type> dimensionDataTypes)
	{
		return (object dataSource) =>
		{
			if (dataSource == null)
			{
				return (IEnumerable<object>)null;
			}
			List<IList<IBuffer>> list = new List<IList<IBuffer>>(dimensionDataTypes.Count);
			List<IBuffer> list2 = DecomposeBuffers(decomposeHelpers, dataSource, int.MaxValue);
			IBuffer buffer = list2[indexBufferIndex - 1];
			Func<IBuffer, bool, IList<int>> func = _getSplitIndicesMaker.Make(buffer.DataType);
			IList<int> arg = func(buffer, arg2: true);
			for (int i = indexBufferIndex; i < list2.Count; i++)
			{
				IBuffer buffer2 = list2[i];
				IDescriptorHelper descriptorHelper = decomposeHelpers[i + 1];
				if (descriptorHelper == null)
				{
					Func<IBuffer, IList<int>, IList<IBuffer>> func2 = _splitBufferMaker.Make(buffer2.DataType);
					list.Add(func2(buffer2, arg));
				}
			}
			list2.DisposeAll();
			list2 = null;
			int count = list[0].Count;
			DataReference[] array = new DataReference[count];
			for (int j = 0; j < count; j++)
			{
				IBuffer[] array2 = new IBuffer[list.Count];
				for (int k = 0; k < array2.Length; k++)
				{
					array2[k] = list[k][j];
				}
				array[j] = new DataReference(array2, dimensionDataTypes);
			}
			return array;
		};
	}

	private Func<object, IEnumerable<object>> SplitDataSourceAtIndexChanges(IList<IDescriptorHelper> decomposeHelpers, int sourceBufferIndex, Type indexBufferDataType)
	{
		Type dataType = decomposeHelpers[sourceBufferIndex].DataType;
		Func<IBuffer, bool, IList<int>> getSplitIndices = _getSplitIndicesMaker.Make(indexBufferDataType);
		Func<IBuffer, IList<int>, IList<IBuffer>> splitBuffer = _splitBufferMaker.Make(dataType);
		int targetIndex = sourceBufferIndex - 1;
		return (object dataSource) =>
		{
			if (dataSource == null)
			{
				return (IEnumerable<object>)null;
			}
			List<IBuffer> list = DecomposeBuffers(decomposeHelpers, dataSource, targetIndex);
			IBuffer arg = list[targetIndex];
			IBuffer arg2 = list[targetIndex - 1];
			IList<int> arg3 = getSplitIndices(arg2, arg2: false);
			IList<IBuffer> source = splitBuffer(arg, arg3);
			list.DisposeAll();
			return source.Cast<object>();
		};
	}

	private List<IBuffer> DecomposeBuffers(IList<IDescriptorHelper> decomposeHelpers, object dataSource, int limit)
	{
		IList<IBuffer> collection = decomposeHelpers[0].Decompose(dataSource, _decomposeOption);
		List<IBuffer> list = new List<IBuffer>(collection);
		for (int i = 0; i < decomposeHelpers.Count - 1 && i < limit; i++)
		{
			IBuffer values = list[i];
			IDescriptorHelper descriptorHelper = decomposeHelpers[i + 1];
			if (descriptorHelper != null)
			{
				IList<IBuffer> collection2 = descriptorHelper.DecomposeValues(values, _decomposeOption);
				list.InsertRange(i + 1, collection2);
			}
		}
		return list;
	}

	private static IList<int> GetSplitIndices<TIndex, TIndexOperations>(Buffer<TIndex> indexBuffer, bool splitAtAnyChange) where TIndexOperations : struct, IOpComparison<TIndex>
	{
		TIndexOperations val = default;
		int size = indexBuffer.Size;
		IList<int> list = null;
		foreach (Trait trait in indexBuffer.Traits.GetTraits<Trait>(TraitScope.BufferScope))
		{
			NamedIndicesTrait namedIndicesTrait = trait as NamedIndicesTrait;
			if (namedIndicesTrait != null && namedIndicesTrait.Name.OrdinalEqual("Join Locations"))
			{
				list = namedIndicesTrait.Indices.ToArray();
				break;
			}
			NamedValueTrait namedValueTrait = trait as NamedValueTrait;
			if (!splitAtAnyChange || !(namedValueTrait != null) || !namedValueTrait.Name.OrdinalEqual("Stride") || !(namedValueTrait.Value is int))
			{
				continue;
			}
			int stride = (int)namedValueTrait.Value;
			if (stride > 1 && stride < size)
			{
				int num = (int)Math.Ceiling((double)size / (double)stride);
				list = (from i in Enumerable.Range(1, num - 1)
					select i * stride).ToArray();
				break;
			}
		}
		if (list == null)
		{
			list = new List<int>();
			for (int num2 = 1; num2 < size; num2++)
			{
				TIndex left = indexBuffer[num2 - 1];
				TIndex right = indexBuffer[num2];
				int num3 = val.Compare(left, right);
				if (splitAtAnyChange ? (num3 != 0) : (num3 > 0))
				{
					list.Add(num2);
				}
			}
		}
		return list;
	}

	private static IList<IBuffer> SplitBuffer<TData>(Buffer<TData> buffer, IList<int> splitIndices)
	{
		IBuffer[] array = new IBuffer[splitIndices.Count + 1];
		int num = 0;
		for (int i = 0; i < splitIndices.Count; i++)
		{
			int num2 = splitIndices[i];
			array[i] = buffer.Slice(num, num2 - num);
			num = num2;
		}
		if (num == 0)
		{
			array[^1] = buffer.Slice(0, buffer.Size);
		}
		else
		{
			array[^1] = buffer.Slice(num, buffer.Size - num);
			List<Trait> list = new List<Trait>();
			if (buffer.Traits.GetTraits<IndexBufferTrait>(TraitScope.BufferScope).Any())
			{
				list.Add(IndexBufferTrait.Instance);
			}
			Monotonicity monotonicity = array.SelectMany((IBuffer b) => from m in b.Traits.GetTraits<MonotonicityTrait>(TraitScope.BufferScope)
				select m.Monotonicity).Aggregate((Monotonicity)(-1), (Monotonicity l, Monotonicity r) => (l == (Monotonicity)(-1) || l == r) ? r : Monotonicity.NonMonotonic);
			if (monotonicity > Monotonicity.NonMonotonic)
			{
				list.Add(MonotonicityTrait.GetTrait(TraitScope.StreamScope, monotonicity));
			}
			if (list.Count > 0)
			{
				IBuffer[] array2 = array;
				foreach (IBuffer buffer2 in array2)
				{
					buffer2.Traits.UnionWith(list);
				}
			}
		}
		return array;
	}
}
