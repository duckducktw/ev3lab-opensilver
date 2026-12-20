using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT009:PublicTypesAreNotInInternalNamespaces", Justification = "OK")]
public abstract class QueryableGraphHelper
{
	private const int HorizontalDimension = 0;

	private const int VerticalDimension = 1;

	private static readonly Orientation[] _coordinateDimensions = new Orientation[2]
	{
		(Orientation)1,
		default
	};

	private readonly LayeredGraph _graph;

	private readonly DefaultPipelineDataProcessor _dataProcessor;

	private static IGenericMaker<Func<IBuffer, IBuffer, IRange, IRange, bool, IList<IBuffer>>> _findValuesCoreMaker;

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Not an issue")]
	internal int CoordinateDimensionCount => _coordinateDimensions.Length;

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Not an issue")]
	internal IList<Orientation> CoordinateDimensions => _coordinateDimensions;

	protected PlotArea PlotArea => _graph.PlotAreaInternal;

	private IQueryableGraph QueryableGraph => _graph;

	private static IGenericMaker<Func<IBuffer, IBuffer, IRange, IRange, bool, IList<IBuffer>>> FindValuesCoreMaker
	{
		get
		{
			if (_findValuesCoreMaker == null)
			{
				_findValuesCoreMaker = GenericMemberUtility.CreateMethodMaker<IBuffer, IBuffer, IRange, IRange, bool, IList<IBuffer>>(new Expression<Func<IList<IBuffer>>>[1]
				{
					() => FindValuesCore<double, int, DoubleDescriptor, Int32Descriptor>(null, null, null, null, isInclusive: false)
				});
			}
			return _findValuesCoreMaker;
		}
	}

	internal QueryableGraphHelper(LayeredGraph graph, DefaultPipelineDataProcessor dataProcessor)
	{
		_graph = graph;
		_dataProcessor = dataProcessor;
	}

	internal Point DataToRelative(IPlot plot, IList value)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		IScale axis = QueryableGraph.GetAxis(plot, (Orientation)1);
		IScale axis2 = QueryableGraph.GetAxis(plot, (Orientation)0);
		double num = axis.GetDataMapper(_graph).UnsafeMap(value[0]);
		double num2 = axis2.GetDataMapper(_graph).UnsafeMap(value[1]);
		return new Point(num, num2);
	}

	internal double DataToRelative(IScale axis, object value)
	{
		IDataMapper dataMapper = axis.GetDataMapper(_graph);
		return dataMapper.UnsafeMap(value);
	}

	internal IList RelativeToData(IPlot plot, Point relativePosition)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return RelativeToDataInternal(plot, relativePosition);
	}

	internal object RelativeToData(IScale axis, double relativeValue)
	{
		return RelativeToDataInternal(axis, relativeValue);
	}

	internal PlotValue GetValue(IPlotObserver plot, int dataIndex)
	{
		if (!_graph.TryGetRelativeData(plot.Index, out var data) || data.Count < CoordinateDimensionCount || dataIndex >= data.Size)
		{
			return null;
		}
		object[] array = new object[_coordinateDimensions.Length];
		for (int i = 0; i < _coordinateDimensions.Length; i++)
		{
			Buffer<double> buffer = data[i];
			object obj = RelativeToDataInternal(QueryableGraph.GetAxis(plot, _coordinateDimensions[i]), buffer[dataIndex]);
			array[i] = obj;
		}
		return new PlotValue(plot, array, dataIndex);
	}

	internal IList<IBuffer> FindValues(IPlot plot, IRange horizontalRange, IRange verticalRange, bool isInclusive)
	{
		IList<IBuffer> rawData = _dataProcessor.GetRawData(plot.Index);
		IList<IBuffer> result;
		if (rawData.Count < CoordinateDimensionCount)
		{
			result = Default<IBuffer>.EmptyArray;
		}
		else
		{
			IBuffer buffer = rawData[0];
			IBuffer buffer2 = rawData[1];
			Type dataType = buffer.DataType;
			Type dataType2 = buffer2.DataType;
			Func<IBuffer, IBuffer, IRange, IRange, bool, IList<IBuffer>> func = FindValuesCoreMaker.Make(dataType, dataType2);
			result = func(buffer, buffer2, horizontalRange, verticalRange, isInclusive);
		}
		rawData.DisposeAll();
		return result;
	}

	internal PlotValue FindNearestValue(IPlotObserver startingPlot, Point relativeStart, GraphQueryArgs args)
	{
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		ClearCachedValues();
		IEnumerable<IPlotObserver> enumerable = ((args.Plots == PlotsToSearch.Any) ? _graph.AllPlots : startingPlot.MakeEnumerable());
		double minXorCombinedDistance = double.PositiveInfinity;
		double minYDistance = double.PositiveInfinity;
		bool searchFinished = false;
		bool flag = true;
		Tuple<IPlotObserver, Point, int> tuple = null;
		foreach (IPlotObserver item in enumerable)
		{
			if (!_graph.TryGetRelativeData(item.Index, out var data) || data.Count < CoordinateDimensionCount)
			{
				continue;
			}
			Buffer<double> buffer = data[0];
			Buffer<double> buffer2 = data[1];
			if ((from trait in buffer.Traits.GetTraits<NamedValueTrait>()
				where trait.Name == "Slice Taken" && (bool)trait.Value
				select trait).Any() && flag)
			{
				_graph.Refresh();
				if (!_graph.TryGetRelativeData(item.Index, out data))
				{
					continue;
				}
				buffer = data[0];
				buffer2 = data[1];
				flag = false;
			}
			int size = data.Size;
			for (int num = 0; num < size; num++)
			{
				if (searchFinished)
				{
					break;
				}
				Point val = new Point(buffer[num], buffer2[num]);
				if (IsValidAndCloser(relativeStart, val, args, ref minXorCombinedDistance, ref minYDistance, out searchFinished))
				{
					tuple = Tuple.Create<IPlotObserver, Point, int>(item, val, num);
				}
			}
		}
		if (tuple == null)
		{
			return null;
		}
		IList value = RelativeToDataInternal(tuple.Item1, tuple.Item2);
		return new PlotValue(tuple.Item1, value, tuple.Item3);
	}

	internal IEnumerable<PlotValue> FindNearestValues(IScale axis, double relativeValue, GraphQueryArgs args)
	{
		object obj = null;
		double num = double.NaN;
		double num2 = double.PositiveInfinity;
		List<PlotValue> list = new List<PlotValue>();
		bool flag = IsHorizontal(axis);
		bool flag2 = true;
		foreach (IPlotObserver plot in GetPlots(axis))
		{
			if (!_graph.TryGetRelativeData(plot.Index, out var data) || data.Count < 2 || data.Size == 0)
			{
				continue;
			}
			Buffer<double> buffer = data[(!flag) ? 1 : 0];
			Buffer<double> otherDimensionRelativeData = data[flag ? 1 : 0];
			if ((from trait in data[0].Traits.GetTraits<NamedValueTrait>()
				where trait.Name == "Slice Taken" && (bool)trait.Value
				select trait).Any() && flag2)
			{
				_graph.Refresh();
				if (!_graph.TryGetRelativeData(plot.Index, out data))
				{
					continue;
				}
				buffer = data[(!flag) ? 1 : 0];
				otherDimensionRelativeData = data[flag ? 1 : 0];
				flag2 = false;
			}
			int size = buffer.Size;
			for (int num3 = 0; num3 < size; num3++)
			{
				double num4 = buffer[num3];
				double num5 = num4 - relativeValue;
				if (IsValidValue(num5, args.Direction, args.IsInclusive))
				{
					double num6 = Math.Abs(num5);
					if (num6 < num2)
					{
						num2 = num6;
						num = num4;
						obj = RelativeToDataInternal(axis, num4);
						list.Clear();
						PlotValue item = CreatePlotValue(plot, obj, num3, otherDimensionRelativeData, flag);
						list.Add(item);
					}
					else if (num4 == num)
					{
						object dataValue = RelativeToDataInternal(axis, num4);
						PlotValue item2 = CreatePlotValue(plot, dataValue, num3, otherDimensionRelativeData, flag);
						list.Add(item2);
					}
				}
			}
		}
		return list;
	}

	internal IEnumerable<IPlotObserver> GetPlots(IScale axis)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		List<IPlotObserver> list = new List<IPlotObserver>();
		Orientation orientation = QueryableGraph.GetOrientation(axis);
		foreach (IPlotObserver allPlot in _graph.AllPlots)
		{
			IScaleObserver axis2 = QueryableGraph.GetAxis(allPlot, orientation);
			if (axis2.Equals(axis))
			{
				list.Add(allPlot);
			}
		}
		return list;
	}

	protected abstract bool IsValidAndCloser(Point relativeStart, Point relativeCurrent, GraphQueryArgs args, ref double minXorCombinedDistance, ref double minYDistance, out bool searchFinished);

	protected abstract void ClearCachedValues();

	protected static bool IsValidPosition(double xDistance, double yDistance, GraphQueryArgs args)
	{
		if (xDistance == 0.0 && yDistance == 0.0)
		{
			return args.IsInclusive;
		}
		if (IsValidValue(xDistance, args.Direction, isInclusive: true))
		{
			return IsValidValue(yDistance, args.Direction, isInclusive: true);
		}
		return false;
	}

	protected static bool IsCloser(SearchDimensions searchDimensions, double xDistance, double yDistance, ref double minXorCombinedDistance, ref double minYDistance, out bool searchFinished)
	{
		searchFinished = false;
		if (searchDimensions == SearchDimensions.HorizontalAndVertical)
		{
			double num = xDistance * xDistance + yDistance * yDistance;
			if (num < minXorCombinedDistance)
			{
				minXorCombinedDistance = num;
				searchFinished = num == 0.0;
				return true;
			}
		}
		else
		{
			double num2 = Math.Abs(xDistance);
			double num3 = Math.Abs(yDistance);
			bool flag = false;
			if ((searchDimensions & SearchDimensions.Horizontal) == SearchDimensions.Horizontal)
			{
				flag = num2 < minXorCombinedDistance || (num2 == minXorCombinedDistance && num3 < minYDistance);
			}
			else if ((searchDimensions & SearchDimensions.Vertical) == SearchDimensions.Vertical)
			{
				flag = num3 < minYDistance || (num3 == minYDistance && num2 < minXorCombinedDistance);
			}
			else if (xDistance == 0.0 && yDistance == 0.0)
			{
				flag = true;
				searchFinished = true;
			}
			if (flag)
			{
				minXorCombinedDistance = num2;
				minYDistance = num3;
				return true;
			}
		}
		return false;
	}

	private bool IsHorizontal(IScale axis)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return ((IQueryableGraph)_graph).GetOrientation(axis).IsHorizontal();
	}

	private IList RelativeToDataInternal(IPlot plot, Point relativePosition)
	{
		object[] array = new object[CoordinateDimensionCount];
		IScale axis = QueryableGraph.GetAxis(plot, (Orientation)1);
		IScale axis2 = QueryableGraph.GetAxis(plot, (Orientation)0);
		axis.GetDataMapper(_graph).UnsafeTryInverseMap(relativePosition.X, out array[0]);
		axis2.GetDataMapper(_graph).UnsafeTryInverseMap(relativePosition.Y, out array[1]);
		return array;
	}

	private object RelativeToDataInternal(IScale axis, double relativeValue)
	{
		axis.GetDataMapper(_graph).UnsafeTryInverseMap(relativeValue, out var value);
		return value;
	}

	private PlotValue CreatePlotValue(IPlotObserver plot, object dataValue, int plotDataIndex, Buffer<double> otherDimensionRelativeData, bool isHorizontal)
	{
		IScale axis = QueryableGraph.GetAxis(plot, ((!isHorizontal) ? Orientation.Vertical : Orientation.Horizontal));
		object obj = RelativeToDataInternal(axis, otherDimensionRelativeData[plotDataIndex]);
		object[] value = (isHorizontal ? new object[2] { dataValue, obj } : new object[2] { obj, dataValue });
		return new PlotValue(plot, value, plotDataIndex);
	}

	private static bool IsValidValue(double distance, SearchDirections direction, bool isInclusive)
	{
		if (distance == 0.0)
		{
			return isInclusive;
		}
		return direction switch
		{
			SearchDirections.Forward => distance > 0.0, 
			SearchDirections.Reverse => distance < 0.0, 
			SearchDirections.ForwardAndReverse => true, 
			_ => false, 
		};
	}

	private static IList<IBuffer> FindValuesCore<TDataX, TDataY, TOperationsX, TOperationsY>(Buffer<TDataX> xRawData, Buffer<TDataY> yRawData, IRange xRangeUncast, IRange yRangeUncast, bool isInclusive) where TOperationsX : struct, IOpComparison<TDataX> where TOperationsY : struct, IOpComparison<TDataY>
	{
		Range<TDataX>? range = (Range<TDataX>?)(object)xRangeUncast;
		Range<TDataY>? range2 = (Range<TDataY>?)(object)yRangeUncast;
		List<TDataX> list = new List<TDataX>();
		List<TDataY> list2 = new List<TDataY>();
		TOperationsX val = default;
		TOperationsY val2 = default;
		int size = xRawData.Size;
		for (int i = 0; i < size; i++)
		{
			TDataX val3 = xRawData[i];
			TDataY val4 = yRawData[i];
			bool flag = IsDataValueInRange(val, val3, range, isInclusive);
			bool flag2 = IsDataValueInRange(val2, val4, range2, isInclusive);
			if (flag && flag2)
			{
				list.Add(val3);
				list2.Add(val4);
			}
		}
		return new IBuffer[2]
		{
			list.ToBuffer(),
			list2.ToBuffer()
		};
	}

	private static bool IsDataValueInRange<TData>(IOpComparison<TData> ops, TData value, Range<TData>? range, bool isInclusive)
	{
		if (!range.HasValue)
		{
			return true;
		}
		int num = ops.Compare(value, range.Value.Minimum);
		if (num > 0 || (isInclusive && num == 0))
		{
			int num2 = ops.Compare(value, range.Value.Maximum);
			if (num2 >= 0)
			{
				if (isInclusive)
				{
					return num2 == 0;
				}
				return false;
			}
			return true;
		}
		return false;
	}
}
