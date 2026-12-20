using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
internal sealed class DefaultAdjusterStep : AdjusterStep
{
	private sealed class ConnectionInfo
	{
		public int PortIndex { get; private set; }

		public int SourceDimension { get; private set; }

		public ConnectionInfo(int portIndex, int sourceDimension)
		{
			PortIndex = portIndex;
			SourceDimension = sourceDimension;
		}
	}

	private static readonly IGenericMaker<Func<IDataMapper, IEnumerable<IBuffer>, ScaleChangeTrait>> _adjustRangeMaker = GenericMemberUtility.CreateMethodMaker<IDataMapper, IEnumerable<IBuffer>, ScaleChangeTrait>(new Expression<Func<ScaleChangeTrait>>[1]
	{
		() => AdjustRange<double, double, DoubleDescriptor>(null, null)
	});

	private static readonly IGenericMaker<Func<IRange, IBuffer, int>> _findSliceStartIndexMaker = GenericMemberUtility.CreateMethodMaker<IRange, IBuffer, int>(new Expression<Func<int>>[1]
	{
		() => FindSliceStartIndex<double, double, DoubleDescriptor>(null, null)
	});

	private static readonly IGenericMaker<Func<IDataMapper, IRange>> _getRangeMaker = GenericMemberUtility.CreateMethodMaker<IDataMapper, IRange>(new Expression<Func<IRange>>[1]
	{
		() => GetRange<double>(null)
	});

	private static readonly IGenericMaker<Func<IDataMapper, RangeAdjuster>> _getRangeAdjusterMaker = GenericMemberUtility.CreateMethodMaker<IDataMapper, RangeAdjuster>(new Expression<Func<RangeAdjuster>>[1]
	{
		() => GetRangeAdjuster<double>(null)
	});

	private static readonly IGenericMaker<Func<IDataMapper, IBuffer, NamedIndicesTrait>> _getScatterMinMaxIndicesMaker = GenericMemberUtility.CreateMethodMaker<IDataMapper, IBuffer, NamedIndicesTrait>(new Expression<Func<NamedIndicesTrait>>[1]
	{
		() => GetScatterMinMaxIndices<double>(null, null)
	});

	private static readonly IGenericMaker<Func<IDataMapper, IBuffer, NamedIndicesTrait>> _getMonotonicDataMinMaxIndicesMaker = GenericMemberUtility.CreateMethodMaker<IDataMapper, IBuffer, NamedIndicesTrait>(new Expression<Func<NamedIndicesTrait>>[1]
	{
		() => GetMonotonicDataMinMaxIndices<double, DoubleDescriptor>(null, null)
	});

	private readonly Dictionary<DefaultDataItemDescription, IList<ConnectionInfo>> _connections = new Dictionary<DefaultDataItemDescription, IList<ConnectionInfo>>();

	private readonly Func<DefaultDataItemDescription, IDictionary<PipelineTargetPort, IBuffer>, bool> _shouldProcessData;

	private readonly DataSynchronizer _synchronizer;

	private IRenderableGraph _owner;

	public IEnumerable<DefaultDataItemDescription> Descriptions => _connections.Keys;

	public DefaultAdjusterStep(Func<DefaultDataItemDescription, IDictionary<PipelineTargetPort, IBuffer>, bool> shouldProcessData)
	{
		_synchronizer = new DataSynchronizer(Ports);
		_shouldProcessData = shouldProcessData;
	}

	public void ConnectPorts(DefaultDataItemDescription description, IList<PipelineSourcePort> sourcePorts, IList<PipelineTargetPort> targetPorts)
	{
		if (_owner == null)
		{
			_owner = description.Owner.AssertType<IRenderableGraph>(new string[0]);
		}
		_ = description.DataIndex;
		int sourceDimension = description.GetSourceDimension(description.Requirements.Dimensions[0]);
		ConnectionInfo[] array = new ConnectionInfo[sourcePorts.Count];
		_connections.Add(description, array);
		for (int i = 0; i < array.Length; i++)
		{
			int currentCount = Ports.CurrentCount;
			int sourceDimension2 = i + sourceDimension;
			array[i] = new ConnectionInfo(currentCount, sourceDimension2);
			Pair<PipelineTargetPort, PipelineSourcePort> pair = Ports[currentCount];
			pair.Item1.Connect(sourcePorts[i]);
			targetPorts[i].Connect(pair.Item2);
		}
	}

	public void PrepopulateData(DefaultDataItemDescription description)
	{
		Dictionary<PipelineTargetPort, IBuffer> dictionary = new Dictionary<PipelineTargetPort, IBuffer>();
		IList<IBuffer> rawData = description.GetRawData();
		IList<ConnectionInfo> list = _connections[description];
		for (int i = 0; i < list.Count; i++)
		{
			ConnectionInfo connectionInfo = list[i];
			PipelineTargetPort item = Ports[connectionInfo.PortIndex].Item1;
			IBuffer value = rawData?[i];
			dictionary.Add(item, value);
		}
		ProcessDataCore(dictionary);
	}

	public void ProcessData(IDictionary<PipelineTargetPort, IBuffer> data)
	{
		ProcessDataCore(data);
	}

	internal override void ReceiveData(ReceiveDataArgs receiveArgs)
	{
		IDictionary<PipelineTargetPort, IBuffer> data = receiveArgs.Data;
		DefaultDataItemDescription description = GetDescription(data.Keys.First());
		if (_shouldProcessData(description, data))
		{
			ProcessDataCore(data);
		}
	}

	private DefaultDataItemDescription GetDescription(PipelineTargetPort port)
	{
		DefaultDataItemDescription result = null;
		foreach (KeyValuePair<DefaultDataItemDescription, IList<ConnectionInfo>> connection in _connections)
		{
			if (connection.Value.Any((ConnectionInfo connection) => port == Ports[connection.PortIndex].Item1))
			{
				result = connection.Key;
				break;
			}
		}
		return result;
	}

	private void ProcessDataCore(IDictionary<PipelineTargetPort, IBuffer> data)
	{
		IDictionary<PipelineSourcePort, IBuffer> publishData = _synchronizer.Receive(data);
		TryPublishData(publishData);
	}

	private void TryPublishData(IDictionary<PipelineSourcePort, IBuffer> publishData)
	{
		if (FilterAndCacheData(publishData))
		{
			AdjustData(publishData);
			PublishDataArgs publishArgs = new PublishDataArgs(publishData);
			PublishData(publishArgs);
		}
	}

	private bool FilterAndCacheData(IDictionary<PipelineSourcePort, IBuffer> publishData)
	{
		if (publishData == null)
		{
			return false;
		}
		List<IBuffer> list = new List<IBuffer>();
		foreach (DefaultDataItemDescription key in _connections.Keys)
		{
			foreach (ConnectionInfo item2 in _connections[key])
			{
				PipelineSourcePort item = Ports[item2.PortIndex].Item2;
				IBuffer buffer = publishData[item];
				if (buffer == null)
				{
					publishData.Remove(item);
				}
				else
				{
					list.Add(buffer);
				}
			}
			if (list.Count > 0)
			{
				key.SetRawData(list);
				list.Clear();
			}
		}
		return publishData.Count > 0;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	private void AdjustData(IDictionary<PipelineSourcePort, IBuffer> publishData)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Invalid comparison between Unknown and I4
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Invalid comparison between Unknown and I4
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		LazyMap<IScale, IList<Tuple<IBuffer, DefaultDataItemDescription, int>>> lazyMap = new LazyMap<IScale, IList<Tuple<IBuffer, DefaultDataItemDescription, int>>>((IScale _) => new List<Tuple<IBuffer, DefaultDataItemDescription, int>>());
		foreach (DefaultDataItemDescription key in _connections.Keys)
		{
			foreach (ConnectionInfo item5 in _connections[key])
			{
				PipelineSourcePort item = Ports[item5.PortIndex].Item2;
				if (!publishData.ContainsKey(item))
				{
					continue;
				}
				IPlot plot = _owner.AllPlots[key.DataIndex];
				bool flag = !plot.AdjustHorizontalScale;
				bool flag2 = !plot.AdjustVerticalScale;
				IBuffer buffer = publishData[item];
				if ((int)plot.Visibility == 1 || buffer.Size == 0)
				{
					continue;
				}
				IEnumerable<IScale> scales = key.GetScales(item5.SourceDimension);
				foreach (IScale item6 in scales)
				{
					if ((!flag || !object.ReferenceEquals(item6, _owner.GetAxis(plot, (Orientation)1))) && (!flag2 || !object.ReferenceEquals(item6, _owner.GetAxis(plot, (Orientation)0))))
					{
						Tuple<IBuffer, DefaultDataItemDescription, int> item2 = new Tuple<IBuffer, DefaultDataItemDescription, int>(buffer, key, item5.SourceDimension);
						lazyMap[item6].Add(item2);
						if (num2 >= 0 && _owner.ContainsAxis(item6))
						{
							num = buffer.Size;
							num2 = UpdateSliceInfo(buffer, item6, num2);
						}
					}
				}
			}
		}
		IEnumerable<IScale> enumerable = SortScalesByAdjuster(lazyMap.CurrentKeys);
		foreach (IScale item7 in enumerable)
		{
			IList<Tuple<IBuffer, DefaultDataItemDescription, int>> list = lazyMap[item7];
			IDataMapper dataMapper = item7.GetDataMapper(_owner);
			Func<IDataMapper, RangeAdjuster> func = _getRangeAdjusterMaker.Make(dataMapper.DataType);
			RangeAdjuster rangeAdjuster = func(dataMapper);
			if (rangeAdjuster.RequiresVisibleData)
			{
				foreach (Tuple<IBuffer, DefaultDataItemDescription, int> item8 in list)
				{
					DefaultDataItemDescription item3 = item8.Item2;
					IScale scale;
					IBuffer buffer2;
					if (item8.Item3 == 0)
					{
						scale = item3.GetScales(1).First();
						buffer2 = item3.GetRawData()[1];
					}
					else
					{
						if (item8.Item3 != 1)
						{
							continue;
						}
						scale = item3.GetScales(0).First();
						buffer2 = item3.GetRawData()[0];
					}
					IDataMapper dataMapper2 = scale.GetDataMapper(_owner);
					NamedIndicesTrait namedIndicesTrait = GetNamedIndicesTrait(dataMapper2, buffer2);
					buffer2.Dispose();
					if (namedIndicesTrait != null)
					{
						item8.Item1.Traits.Add(namedIndicesTrait);
					}
				}
			}
			Func<IDataMapper, IRange> func2 = _getRangeMaker.Make(dataMapper.DataType);
			IRange arg = func2(dataMapper);
			Func<IDataMapper, IEnumerable<IBuffer>, ScaleChangeTrait> func3 = _adjustRangeMaker.Make(dataMapper.DataType);
			ScaleChangeTrait scaleChangeTrait = func3(dataMapper, list.Select((Tuple<IBuffer, DefaultDataItemDescription, int> b) => b.Item1));
			Orientation? val = (_owner.ContainsAxis(item7) ? new Orientation?(_owner.GetOrientation(item7)) : ((Orientation?)null));
			if (num2 > 0 && val.HasValue && (int?)val == 1)
			{
				Func<IRange, IBuffer, int> func4 = _findSliceStartIndexMaker.Make(dataMapper.DataType);
				IBuffer item4 = list.FirstOrDefault((Tuple<IBuffer, DefaultDataItemDescription, int> b) => b.Item3 == 0).Item1;
				int num3 = func4(arg, item4);
				num2 = Math.Max(num2, item4.Size - num3);
			}
			if (num2 > 0 && scaleChangeTrait != null && _owner.ContainsAxis(item7))
			{
				Orientation? val2 = val;
				if (((int)val2.GetValueOrDefault() == 0 && val2.HasValue) || !MathUtility.AreClose(scaleChangeTrait.MinimumDelta, scaleChangeTrait.MaximumDelta))
				{
					num2 = -1;
				}
			}
		}
		if (num2 <= 0)
		{
			return;
		}
		int num4 = Math.Min(num2 + 1, num);
		int startIndex = num - num4;
		NamedValueTrait trait = new NamedValueTrait("Slice Taken", true);
		foreach (PipelineSourcePort sourcePort in Ports.GetSourcePorts())
		{
			if (publishData.ContainsKey(sourcePort) && publishData[sourcePort].Size != 0)
			{
				using IBuffer buffer3 = publishData[sourcePort];
				IBuffer buffer4 = buffer3.Slice(startIndex, num4);
				buffer4.Traits.Add(trait);
				publishData[sourcePort] = buffer4;
			}
		}
	}

	internal static NamedIndicesTrait GetScatterMinMaxIndices<TData>(IDataMapper dataMapper, IBuffer buffer)
	{
		Buffer<TData> buffer2 = (Buffer<TData>)buffer;
		bool flag = Proxy.TryUnwrapTo<IRangeDataMapper<TData>>(dataMapper, out var result);
		List<int> list = new List<int>();
		if (flag)
		{
			Range<TData> range = result.Range;
			for (int i = 0; i < buffer2.Size; i++)
			{
				if (range.Contains(buffer2[i]))
				{
					list.Add(i);
				}
			}
			return new NamedIndicesTrait(new TraitScope(0, buffer.Size), "VisibleIndices", list);
		}
		return null;
	}

	internal static NamedIndicesTrait GetMonotonicDataMinMaxIndices<TData, TOperations>(IDataMapper dataMapper, IBuffer buffer) where TOperations : struct, IOpComparison<TData>
	{
		TOperations val = default;
		Buffer<TData> buffer2 = (Buffer<TData>)buffer;
		Proxy.TryUnwrapTo<IRangeDataMapper<TData>>(dataMapper, out var result);
		int index = 0;
		int index2 = 0;
		List<int> list = new List<int>();
		if (buffer2.BinarySearch(result.Range.Minimum, val, out index) == 0)
		{
			if (index < buffer2.Size && val.Compare(buffer2[index], result.Range.Maximum) <= 0)
			{
				list.Add(index);
			}
		}
		else
		{
			list.Add(index);
		}
		if (buffer2.BinarySearch(result.Range.Maximum, val, out index2) == 0)
		{
			index2--;
			if (index2 > 0 && index2 < buffer2.Size && val.Compare(buffer2[index2], result.Range.Maximum) <= 0 && index2 != index)
			{
				list.Add(index2);
			}
		}
		else if (index2 != index)
		{
			list.Add(index2);
		}
		if (list.Count > 1)
		{
			list = Enumerable.Range(list[0], list[1] - list[0] + 1).ToList();
		}
		return new NamedIndicesTrait(new TraitScope(0, buffer2.Size), "VisibleIndices", list);
	}

	internal static NamedIndicesTrait GetNamedIndicesTrait(IDataMapper scale, IBuffer buffer)
	{
		if (MonotonicityTrait.GetMonotonicity(buffer.Traits) == Monotonicity.NonMonotonic)
		{
			Func<IDataMapper, IBuffer, NamedIndicesTrait> func = _getScatterMinMaxIndicesMaker.Make(buffer.DataType);
			return func(scale, buffer);
		}
		Func<IDataMapper, IBuffer, NamedIndicesTrait> func2 = _getMonotonicDataMinMaxIndicesMaker.Make(buffer.DataType);
		return func2(scale, buffer);
	}

	internal static int FindSliceStartIndex<TData, TOffset, TOperations>(IRange oldRange, IBuffer xBuffer) where TOperations : struct, IOpComparison<TData>, IOpAddition<TData, TOffset>, IOpSubtraction<TData, TOffset>, IOpMultiplication<TOffset, TOffset>, IOpDivision<TOffset, TOffset>
	{
		TOperations val = default;
		TData value = (TData)oldRange.GetMaximum();
		Buffer<TData> buffer = (Buffer<TData>)xBuffer;
		if (MonotonicityTrait.GetMonotonicity(buffer.Traits) == Monotonicity.NonMonotonic)
		{
			return 0;
		}
		if (buffer.BinarySearch(value, val, out var index) != 0)
		{
			return index + 1;
		}
		return index;
	}

	private static IRange GetRange<TData>(IDataMapper dataMapper)
	{
		if (Proxy.TryUnwrapTo<IRangeDataMapper<TData>>(dataMapper, out var result))
		{
			return result.Range;
		}
		return null;
	}

	private static RangeAdjuster GetRangeAdjuster<TData>(IDataMapper dataMapper)
	{
		if (Proxy.TryUnwrapTo<IRangeDataMapper<TData>>(dataMapper, out var result))
		{
			return result.RangeAdjuster;
		}
		return null;
	}

	private IEnumerable<IScale> SortScalesByAdjuster(IEnumerable<IScale> scales)
	{
		List<IScale> list = new List<IScale>();
		foreach (IScale scale in scales)
		{
			IDataMapper dataMapper = scale.GetDataMapper(_owner);
			Func<IDataMapper, RangeAdjuster> func = _getRangeAdjusterMaker.Make(dataMapper.DataType);
			RangeAdjuster rangeAdjuster = func(dataMapper);
			if (rangeAdjuster == RangeAdjuster.FitVisibleExactly || rangeAdjuster == RangeAdjuster.FitVisibleLoosely)
			{
				list.Add(scale);
			}
			else
			{
				list.Insert(0, scale);
			}
		}
		return list;
	}

	private int UpdateSliceInfo(IBuffer buffer, IScale scale, int newSampleCount)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if (_owner.ActualRenderMode != RenderMode.Raster)
		{
			return -1;
		}
		Orientation orientation = _owner.GetOrientation(scale);
		if ((int)orientation == 1 && MonotonicityTrait.GetMonotonicity(buffer.Traits) == Monotonicity.NonMonotonic)
		{
			return -1;
		}
		NamedValueTrait namedTrait = NamedValueTrait.GetNamedTrait(buffer.Traits, TraitScope.BufferScope, "New Samples Aggregator");
		int num;
		if (namedTrait != null)
		{
			num = namedTrait.Value.AssertType<int>(new string[0]);
		}
		else
		{
			NewSamplesTrait item = buffer.Traits.GetTraits<NewSamplesTrait>(TraitScope.BufferScope).FirstOrDefault();
			num = item.GetValueOrDefault((NewSamplesTrait ns) => ns.Count, -1);
		}
		if (newSampleCount != 0 && newSampleCount != num)
		{
			return -1;
		}
		return num;
	}

	private static ScaleChangeTrait AdjustRange<TData, TOffset, TOperations>(IDataMapper<TData> dataMapper, IEnumerable<IBuffer> plotData) where TOperations : struct, IOpSubtraction<TData, TOffset>, IOpRatio<TOffset>
	{
		IEnumerable<Buffer<TData>> data = plotData.OfType<Buffer<TData>>();
		BufferCollection<TData> data2 = new BufferCollection<TData>(data);
		ScaleChangeTrait scaleChangeTrait;
		if (!Proxy.TryUnwrapTo<IRangeDataMapper<TData>>(dataMapper, out var result))
		{
			dataMapper.AdjustRange(data2);
			scaleChangeTrait = null;
		}
		else
		{
			Range<TData> range = result.Range;
			dataMapper.AdjustRange(data2);
			Range<TData> range2 = result.Range;
			TOperations val = default;
			TOffset right = val.Difference(range2.Maximum, range2.Minimum);
			TOffset left = val.Difference(range2.Minimum, range.Minimum);
			TOffset left2 = val.Difference(range2.Maximum, range.Maximum);
			double num = val.Ratio(left, right);
			double num2 = val.Ratio(left2, right);
			if (num != 0.0 || num2 != 0.0)
			{
				scaleChangeTrait = new ScaleChangeTrait(num, num2);
				foreach (IBuffer plotDatum in plotData)
				{
					plotDatum.Traits.Add(scaleChangeTrait);
				}
			}
			else
			{
				scaleChangeTrait = null;
			}
		}
		return scaleChangeTrait;
	}
}
