using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class DefaultPipelineBuilder : PipelineBuilderBase<DefaultPipeline, DefaultDataItemDescription>
{
	private readonly Func<DefaultDataItemDescription, IDictionary<PipelineTargetPort, IBuffer>, bool> _shouldProcessData;

	public IDefaultDataProcessorTarget GraphOwner { get; private set; }

	public DefaultPipelineBuilder(IDefaultDataProcessorTarget graphOwner, Func<DefaultDataItemDescription, IDictionary<PipelineTargetPort, IBuffer>, bool> shouldProcessData, Action<int, RelativeDataCollection> publishTarget, Trait decomposeOption)
		: base(publishTarget, decomposeOption)
	{
		GraphOwner = graphOwner;
		_shouldProcessData = shouldProcessData;
	}

	protected override bool ArePipelinesCompatibleCore(IList<DefaultDataItemDescription> descriptions)
	{
		return descriptions.All(IsPipelineCompatible);
	}

	private bool IsPipelineCompatible(DefaultDataItemDescription description)
	{
		object dataSource = description.DataSource;
		if (dataSource == null)
		{
			return true;
		}
		DefaultPipeline pipeline = description.Pipeline;
		if (pipeline == null)
		{
			return false;
		}
		Type type = dataSource.GetType();
		if ((object)type != description.DataType)
		{
			return false;
		}
		PlotRenderer actualRenderer = Proxy.UnwrapTo<IRenderablePlot>(GraphOwner.AllPlots[description.DataIndex]).ActualRenderer;
		if (!object.ReferenceEquals(actualRenderer, description.Renderer))
		{
			return false;
		}
		return true;
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Purpose of method is to create objects.")]
	protected override IDictionary<int, DefaultPipeline> CreatePipelines(IEnumerable<DefaultDataItemDescription> descriptions)
	{
		AdjusterGroupCalculator adjusterGroupCalculator = new AdjusterGroupCalculator();
		List<Pair<DefaultDataItemDescription, DecomposeStep>> list = new List<Pair<DefaultDataItemDescription, DecomposeStep>>();
		foreach (DefaultDataItemDescription description in descriptions)
		{
			int dataIndex = description.DataIndex;
			DecomposeStep decompose;
			if (description.DataSource == null)
			{
				decompose = null;
			}
			else
			{
				description.Renderer = Proxy.UnwrapTo<IRenderablePlot>(GraphOwner.AllPlots[dataIndex]).ActualRenderer;
				decompose = new DecomposeStep(description.DataSource, DecomposeOption);
				int count = decompose.SourcePorts.Count;
				int indexDataCount = decompose.IndexDataCount;
				description.CreateDimensionMapping(count, indexDataCount, (Type dataType, DataDimensionSource source) => decompose.AddSourcePort(dataType, source, description.Args));
			}
			list.Add(Pair.Create(description, decompose));
			adjusterGroupCalculator.Add(dataIndex, description.GetAllScales());
		}
		IEnumerable<IEnumerable<int>> groupInformation = adjusterGroupCalculator.GetGroupInformation();
		Dictionary<int, DefaultAdjusterStep> dictionary = new Dictionary<int, DefaultAdjusterStep>();
		if (!GraphOwner.IsInputPlotsProcessor)
		{
			foreach (IEnumerable<int> item3 in groupInformation)
			{
				DefaultAdjusterStep value = new DefaultAdjusterStep(_shouldProcessData);
				foreach (int item4 in item3)
				{
					dictionary.Add(item4, value);
				}
			}
		}
		Dictionary<int, DefaultPipeline> dictionary2 = new Dictionary<int, DefaultPipeline>();
		foreach (Pair<DefaultDataItemDescription, DecomposeStep> item5 in list)
		{
			DefaultDataItemDescription item = item5.Item1;
			DecomposeStep item2 = item5.Item2;
			int dataIndex2 = item.DataIndex;
			DefaultAdjusterStep adjuster = (GraphOwner.IsInputPlotsProcessor ? new DefaultAdjusterStep(_shouldProcessData) : dictionary[dataIndex2]);
			DefaultPipeline value2 = CreatePipeline(item, item2, adjuster);
			dictionary2.Add(dataIndex2, value2);
		}
		return dictionary2;
	}

	[SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Purpose of method is to create object.")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	private DefaultPipeline CreatePipeline(DefaultDataItemDescription description, DecomposeStep decompose, DefaultAdjusterStep adjuster)
	{
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Invalid comparison between Unknown and I4
		if (description.DataSource == null)
		{
			return null;
		}
		ReadOnlyCollection<DataDimension> dimensions = description.Requirements.Dimensions;
		List<PipelineStep> list = new List<PipelineStep>();
		BeginPipelineStep beginPipelineStep = new BeginPipelineStep(decompose.TargetPort.DataType);
		list.Add(beginPipelineStep);
		list.Add(decompose);
		decompose.TargetPort.Connect(beginPipelineStep.SourcePort);
		list.Add(adjuster);
		List<MapStep> list2 = new List<MapStep>();
		List<PreCullStep> list3 = new List<PreCullStep>();
		List<int> list4 = new List<int>();
		List<int> list5 = new List<int>();
		int smallestDimension = int.MaxValue;
		List<IScale> list6 = new List<IScale>();
		List<PipelineSourcePort> list7 = new List<PipelineSourcePort>();
		IList<PipelineTargetPort> list8 = new List<PipelineTargetPort>();
		LazyMap<IDataMapper, HashSet<int>> lazyMap = new LazyMap<IDataMapper, HashSet<int>>((IDataMapper _) => new HashSet<int>());
		foreach (DataDimension item4 in dimensions)
		{
			int sourceDimension = description.GetSourceDimension(item4);
			sourceDimension.UseIfSmaller(ref smallestDimension);
			IEnumerable<IScale> scales = description.GetScales(sourceDimension);
			foreach (IScale item5 in scales)
			{
				IDataMapper dataMapper = item5.GetDataMapper(GraphOwner);
				lazyMap[dataMapper].Add(sourceDimension);
				MapStep mapStep = list2.FirstOrDefault((MapStep m) => m.SourceDimension == sourceDimension && m.DataMapper == dataMapper);
				if (mapStep == null)
				{
					mapStep = MapStep.CreateMapStep(dataMapper, sourceDimension);
					list8.Add(mapStep.TargetPort);
					list6.Add(item5);
					list2.Add(mapStep);
					list.Add(mapStep);
					PipelineSourcePort pipelineSourcePort = decompose.SourcePorts[sourceDimension];
					Type dataType = decompose.SourcePorts[sourceDimension].DataType;
					if ((object)dataType != dataMapper.DataType)
					{
						ConvertDataStep convertDataStep = ConvertDataStep.CreateConverterStep(dataType, dataMapper.DataType);
						list.Add(convertDataStep);
						convertDataStep.TargetPort.Connect(pipelineSourcePort);
						list7.Add(convertDataStep.SourcePort);
					}
					else
					{
						list7.Add(pipelineSourcePort);
					}
				}
				mapStep.DataDimensions.Add(item4);
				mapStep.Traits.AddRange(item4.Source.GetTraits(description.Args));
			}
		}
		GraphOwner.UpdatePlotScales(description.DataIndex, list6);
		for (int num = 0; num < list6.Count; num++)
		{
			IScale axis = list6[num];
			if (GraphOwner.ContainsAxis(axis))
			{
				Orientation orientation = GraphOwner.GetOrientation(axis);
				List<int> list9 = (((int)orientation == 1) ? list4 : list5);
				list9.Add(num);
			}
		}
		IList<IBuffer> initialBuffers = decompose.GetInitialBuffers();
		foreach (MapStep item6 in list2.OrderByDescending((MapStep m) => m.SourceDimension))
		{
			int bufferIndex = decompose.GetBufferIndex(item6.SourceDimension);
			if (bufferIndex < initialBuffers.Count)
			{
				IBuffer buffer = initialBuffers[bufferIndex];
				MonotonicityTrait monotonicityTrait = buffer.Traits.GetTraits<MonotonicityTrait>(TraitScope.StreamScope).FirstOrDefault();
				if (monotonicityTrait != null && monotonicityTrait.IsMonotonic)
				{
					PreCullStep preCullStep = PreCullStep.CreateMonotonicPreCullStep(list2.Count, item6.DataMapper, item6.SourceDimension - smallestDimension);
					list.Add(preCullStep);
					list3.Insert(0, preCullStep);
					list8 = preCullStep.TargetPorts;
					break;
				}
			}
		}
		initialBuffers.DisposeAll();
		IEnumerable<int> second = ((list3.Count > 0) ? list3[list3.Count - 1].BufferIndices : Default<int>.EmptyArray);
		foreach (KeyValuePair<IDataMapper, HashSet<int>> currentItem in lazyMap.CurrentItems)
		{
			IDataMapper key = currentItem.Key;
			HashSet<int> value = currentItem.Value;
			if (value.Intersect(second).Any())
			{
				continue;
			}
			PreCullStep preCullStep2 = PreCullStep.CreateOutOfRangePreCullStep(list2.Count, key, value.Select((int d) => d - smallestDimension));
			if (preCullStep2 != null)
			{
				list.Add(preCullStep2);
				list8 = preCullStep2.TargetPorts;
				list3.Insert(0, preCullStep2);
				if (list3.Count > 1)
				{
					PreCullStep.Connect(preCullStep2, list3[1]);
				}
				break;
			}
		}
		adjuster.ConnectPorts(description, list7, list8);
		HackedSynchronizerStep hackedSynchronizerStep = new HackedSynchronizerStep();
		InputStep inputStep = new InputStep(list2.Count);
		list.Add(inputStep);
		list.Add(hackedSynchronizerStep);
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			MapStep mapStep2 = list2[num2];
			PipelineTargetPort pipelineTargetPort = mapStep2.TargetPort;
			PipelineSourcePort source = inputStep.SourcePorts[num2];
			PipelineTargetPort item = hackedSynchronizerStep.Ports[num2].Item1;
			if (list3.Count > 0)
			{
				PreCullStep preCullStep3 = list3[0];
				PreCullStep preCullStep4 = list3[list3.Count - 1];
				pipelineTargetPort.Connect(preCullStep4.SourcePorts[num2]);
				pipelineTargetPort = preCullStep3.TargetPorts[num2];
			}
			pipelineTargetPort.Connect(source);
			item.Connect(mapStep2.SourcePort);
		}
		DataRequirements requirements = description.Requirements;
		ExpandablePortCollection ports;
		if (requirements.Culling != DataCulling.None || requirements.Decimation != DataDecimation.None)
		{
			OptimizationStep optimizationStep = new OptimizationStep(requirements.Culling, requirements.Decimation, GraphOwner.GetPlotAreaSize, list4, list5);
			list.Add(optimizationStep);
			ConnectViaExpandablePorts(hackedSynchronizerStep.Ports, optimizationStep.Ports);
			ports = optimizationStep.Ports;
		}
		else
		{
			ports = hackedSynchronizerStep.Ports;
		}
		PublisherStep publisherStep = new PublisherStep(description.DataIndex, PublishTarget);
		list.Add(publisherStep);
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			MapStep mapStep3 = list2[num3];
			foreach (DataDimension dataDimension in mapStep3.DataDimensions)
			{
				int index = dimensions.IndexOf(dataDimension);
				PipelineSourcePort item2 = ports[num3].Item2;
				PipelineTargetPort item3 = publisherStep.Ports[index].Item1;
				item3.Connect(item2);
			}
		}
		return new DefaultPipeline(list);
	}

	internal static void ConnectViaExpandablePorts(ExpandablePortCollection sourcePorts, ExpandablePortCollection targetPorts)
	{
		for (int i = 0; i < sourcePorts.CurrentCount; i++)
		{
			targetPorts[i].Item1.Connect(sourcePorts[i].Item2);
		}
	}
}
