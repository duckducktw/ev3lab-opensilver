using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class DefaultDataItemDescription(IQueryableGraph owner, int dataIndex) : DataItemDescription<DefaultPipeline>((IGraphBase)owner, dataIndex)
{
	private readonly Dictionary<DataDimension, int> _dataDimensionToSourceDimension = new Dictionary<DataDimension, int>();

	private readonly LazyMap<int, ISet<IScale>> _sourceDimensionToScales = new LazyMap<int, ISet<IScale>>((int _) => new HashSet<IScale>());

	private DataDimensionArgs _args;

	private IBuffer[] _rawDataCache;

	private PlotRenderer _renderer;

	public PlotRenderer Renderer
	{
		get
		{
			return _renderer;
		}
		set
		{
			if (!object.ReferenceEquals(_renderer, value))
			{
				_renderer = value;
				OnRendererChanged();
			}
		}
	}

	public DataRequirements Requirements { get; private set; }

	public DataDimensionArgs Args
	{
		get
		{
			IQueryableGraph owner = GraphOwner;
			if (_args == null || owner.AllPlots.Count <= DataIndex || !object.ReferenceEquals(owner.AllPlots[DataIndex], _args.Plot))
			{
				_args = _renderer.GetValueOrDefault((PlotRenderer r) => new DataDimensionArgs((DependencyObject)(object)r, owner.AllPlots[DataIndex], owner));
			}
			return _args;
		}
	}

	public bool HasRenderableData
	{
		get
		{
			if (DataSource != null)
			{
				return Requirements != null;
			}
			return false;
		}
	}

	private IQueryableGraph GraphOwner => Owner.AssertType<IQueryableGraph>(new string[0]);

	public int GetDimensionOffset(int totalDataCount, int firstSampleDataIndex)
	{
		GetDataReferences(totalDataCount, firstSampleDataIndex, out var dimensionOffset);
		return dimensionOffset;
	}

	public void CreateDimensionMapping(int totalDataCount, int firstSampleDataIndex, Func<Type, DataDimensionSource, int> getUnassignedIndex)
	{
		_dataDimensionToSourceDimension.Clear();
		_sourceDimensionToScales.Clear();
		PlotDimensionReference?[] dataReferences = GetDataReferences(totalDataCount, firstSampleDataIndex, out var dimensionOffset);
		int num = Math.Max(0, -dimensionOffset);
		int num2 = 0;
		ReadOnlyCollection<DataDimension> dimensions = Requirements.Dimensions;
		for (int i = 0; i < dataReferences.Length; i++)
		{
			DataDimension dataDimension = dimensions[i];
			PlotDimensionReference? plotDimensionReference = dataReferences[i];
			IScale scale = dataDimension.Scale.GetScale(Args);
			IDataMapper dataMapper = scale.GetDataMapper(GraphOwner);
			int num3 = dimensionOffset + i;
			int num4;
			if (num2 < num)
			{
				num4 = num3 + num;
				num2++;
			}
			else if (num3 - num2 < 0)
			{
				num4 = getUnassignedIndex(dataMapper.DataType, DataDimensionSource.FromDefaultValue(0.0));
			}
			else if (num3 < totalDataCount)
			{
				num4 = num3;
			}
			else if (!plotDimensionReference.HasValue)
			{
				num4 = getUnassignedIndex(dataMapper.DataType, dataDimension.Source);
			}
			else
			{
				if (plotDimensionReference.Value.PlotIndex != DataIndex)
				{
					throw ExceptionBuilderBase.NotSupported("Indexed plot data requirement not yet supported: " + plotDimensionReference);
				}
				num4 = dimensionOffset + plotDimensionReference.Value.Dimension;
			}
			_dataDimensionToSourceDimension.Add(dataDimension, num4);
			_sourceDimensionToScales[num4].Add(scale);
		}
	}

	public int GetSourceDimension(DataDimension dataDimension)
	{
		return _dataDimensionToSourceDimension[dataDimension];
	}

	public void AddScale(int sourceDimension, IScale scale)
	{
		_sourceDimensionToScales[sourceDimension].Add(scale);
	}

	public IEnumerable<IScale> GetScales(int sourceDimension)
	{
		return _sourceDimensionToScales[sourceDimension];
	}

	public IScale[] GetAllScales()
	{
		List<IScale> list = new List<IScale>();
		foreach (ISet<IScale> currentValue in _sourceDimensionToScales.CurrentValues)
		{
			list.AddRange(currentValue);
		}
		return list.ToArray();
	}

	public IBuffer[] GetRawData()
	{
		if (_rawDataCache != null && _rawDataCache.Any((IBuffer b) => b.IsDisposed))
		{
			DisposeRawDataCache();
		}
		return GetRawDataCopy(_rawDataCache, null);
	}

	public void SetRawData(IList<IBuffer> rawData)
	{
		_ = _sourceDimensionToScales.CurrentCount;
		_ = 0;
		DisposeRawDataCache();
		_rawDataCache = GetRawDataCopy(rawData, PurgeChartState);
	}

	private Trait PurgeChartState(Trait trait)
	{
		if (trait is NewSamplesTrait)
		{
			return null;
		}
		NamedValueTrait namedValueTrait = trait as NamedValueTrait;
		if (namedValueTrait != null && namedValueTrait.Name.OrdinalEqual("New Samples Aggregator"))
		{
			return null;
		}
		return trait;
	}

	protected override void OnDataSourceChanged()
	{
		DisposeRawDataCache();
	}

	protected override void DisposeCore()
	{
		DisposeRawDataCache();
		base.DisposeCore();
	}

	private static IBuffer[] GetRawDataCopy(IList<IBuffer> rawData, Func<Trait, Trait> traitFilter)
	{
		return rawData?.GetReadableBuffers(traitFilter);
	}

	private PlotDimensionReference?[] GetDataReferences(int totalDataCount, int firstSampleDataIndex, out int dimensionOffset)
	{
		int num = 0;
		ReadOnlyCollection<DataDimension> dimensions = Requirements.Dimensions;
		PlotDimensionReference?[] array = new PlotDimensionReference?[dimensions.Count];
		for (int i = 0; i < array.Length; i++)
		{
			DataDimension dataDimension = dimensions[i];
			PlotDimensionReference plotDimensionReference = new PlotDimensionReference(DataIndex, i);
			PlotDimensionReference? plotDimensionReference2 = dataDimension.Source.GetPlotDimensionReference(plotDimensionReference, Args);
			array[i] = plotDimensionReference2;
			if (plotDimensionReference2 == plotDimensionReference)
			{
				num++;
			}
		}
		int num2 = totalDataCount - firstSampleDataIndex;
		dimensionOffset = ((num2 >= num) ? firstSampleDataIndex : (totalDataCount - num));
		return array;
	}

	private void OnRendererChanged()
	{
		_dataDimensionToSourceDimension.Clear();
		_sourceDimensionToScales.Clear();
		Requirements = _renderer.GetValueOrDefault((PlotRenderer r) => r.GetDataRequirements());
	}

	private void DisposeRawDataCache()
	{
		if (_rawDataCache != null)
		{
			_rawDataCache.DisposeAll();
			_rawDataCache = null;
		}
	}
}
