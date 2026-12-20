using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

[ContentProperty("PlotRenderers")]
public sealed class PlotRendererGroup : PlotRenderer
{
	private const SupportedRenderModes InvalidRenderMode = (SupportedRenderModes)(-1);

	private const int RendererIndependentIdentifier = -1;

	private SupportedRenderModes _supportedRenderModes;

	private readonly Dictionary<Pair<int, DataDimension>, int> _dimensionMapping = new Dictionary<Pair<int, DataDimension>, int>();

	private readonly LazyMap<Pair<PlotRenderArgs, int>, PlotRenderArgs> _childRenderArgs;

	private Pair<int, DataDimension>[][] _childDimensions;

	private DataRequirements _dataRequirements;

	private IWeakEventListener<IRenderable> _privateBackingFieldForProperty_RendererInvalidatedListener;

	private static readonly DependencyProperty PlotRenderersPropertyKey;

	internal static readonly DependencyProperty PlotRenderersProperty;

	private bool _privateBackingFieldForProperty_PlotRenderers_RevertingDependencyPropertyChange_SL;

	public override SupportedRenderModes SupportedRenderModes
	{
		get
		{
			if (_supportedRenderModes == (SupportedRenderModes)(-1))
			{
				_supportedRenderModes = PlotRenderers.Aggregate(SupportedRenderModes.None, (SupportedRenderModes m, PlotRenderer r) => m | r.SupportedRenderModes);
			}
			return _supportedRenderModes;
		}
	}

	public PlotRendererCollection PlotRenderers
	{
		get
		{
			return (PlotRendererCollection)((DependencyObject)this).GetValue(PlotRenderersProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(PlotRenderersPropertyKey, (object)value);
		}
	}

	private IWeakEventListener<IRenderable> RendererInvalidatedListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_RendererInvalidatedListener, null))
			{
				RendererInvalidatedListener = WeakGraphEvent.CreateRenderableInvalidatedListener(OnRendererInvalidated);
			}
			return _privateBackingFieldForProperty_RendererInvalidatedListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<IRenderable>>.Default.Equals(_privateBackingFieldForProperty_RendererInvalidatedListener, value))
			{
				_privateBackingFieldForProperty_RendererInvalidatedListener = value;
			}
		}
	}

	public PlotRendererGroup()
	{
		_childRenderArgs = new LazyMap<Pair<PlotRenderArgs, int>, PlotRenderArgs>(GetChildRenderArgs);
		PlotRenderers = new PlotRendererCollection();
		PlotRenderers.CollectionChanging += OnPlotRenderersChanging;
	}

	public override DataRequirements GetDataRequirements()
	{
		if (object.ReferenceEquals(_dataRequirements, null))
		{
			if (PlotRenderers.Count == 0)
			{
				_dataRequirements = DataRequirements.Empty;
			}
			else
			{
				int count = PlotRenderers.Count;
				DataCulling[] array = new DataCulling[count];
				DataDecimation[] array2 = new DataDecimation[count];
				_childDimensions = new Pair<int, DataDimension>[count][];
				for (int i = 0; i < count; i++)
				{
					PlotRenderer plotRenderer = PlotRenderers[i];
					DataRequirements dataRequirements = plotRenderer.GetDataRequirements();
					array[i] = dataRequirements.Culling;
					array2[i] = dataRequirements.Decimation;
					_childDimensions[i] = new Pair<int, DataDimension>[dataRequirements.Dimensions.Count];
					for (int j = 0; j < _childDimensions[i].Length; j++)
					{
						DataDimension dataDimension = dataRequirements.Dimensions[j];
						ref Pair<int, DataDimension> reference = ref _childDimensions[i][j];
						reference = (dataDimension.IsInstanceDependent ? Pair.Create(i, dataDimension) : Pair.Create(-1, dataDimension));
					}
				}
				DataCulling culling = Consolidate(array) ?? DataCulling.None;
				DataDecimation decimation = Consolidate(array2) ?? DataDecimation.None;
				DataDimension[] dimensions = ConsolidateChildDimensions();
				_dataRequirements = new DataRequirements(culling, decimation, dimensions);
			}
		}
		return _dataRequirements;
	}

	protected override void RenderLegendCore(LegendRenderArgs renderArgs)
	{
		PlotRenderers.ForEach((PlotRenderer child) =>
		{
			child.Render(renderArgs);
		});
	}

	protected override void RenderGraphCore(PlotRenderArgs renderArgs)
	{
		if (_childDimensions == null)
		{
			return;
		}
		RelativeDataCollection relativeData = renderArgs.RelativeData;
		if (relativeData.Count == 0 || relativeData.Size == 0)
		{
			return;
		}
		SupportedRenderModes renderMode = (SupportedRenderModes)renderArgs.RenderMode;
		PlotRendererCollection plotRenderers = PlotRenderers;
		for (int i = 0; i < plotRenderers.Count; i++)
		{
			PlotRenderer plotRenderer = plotRenderers[i];
			if (plotRenderer.SupportedRenderModes.HasFlag(renderMode))
			{
				Pair<PlotRenderArgs, int> key = Pair.Create(renderArgs, i);
				PlotRenderArgs renderArgs2 = _childRenderArgs[key];
				plotRenderer.Render(renderArgs2);
			}
		}
	}

	private void InvalidateRequirements()
	{
		_dataRequirements = null;
		_childDimensions = null;
		_childRenderArgs.Clear();
		_dimensionMapping.Clear();
	}

	private void OnPlotRenderersChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		_supportedRenderModes = (SupportedRenderModes)(-1);
		InvalidateRequirements();
		e.OldItems.ForEach<PlotRenderer>(RendererInvalidatedListener.Remove);
		e.NewItems.ForEach<PlotRenderer>(RendererInvalidatedListener.Add);
		e.AddChangeCompleteCallback(() =>
		{
			OnInvalidated(RenderInvalidatedEventArgs.VisualAndPositionalChange);
		});
	}

	private void OnRendererInvalidated(object sender, RenderInvalidatedEventArgs args)
	{
		sender.AssertType<PlotRenderer>(new string[0]);
		if (args.Reason.HasFlag(RenderInvalidatedReason.VisualChange))
		{
			_supportedRenderModes = (SupportedRenderModes)(-1);
		}
		if (args.Reason.HasFlag(RenderInvalidatedReason.PositionalChange))
		{
			InvalidateRequirements();
		}
		OnInvalidated(args);
	}

	private PlotRenderArgs GetChildRenderArgs(Pair<PlotRenderArgs, int> key)
	{
		PlotRenderArgs item = key.Item1;
		Pair<int, DataDimension>[] array = _childDimensions[key.Item2];
		Buffer<double>[] array2 = new Buffer<double>[array.Length];
		for (int i = 0; i < array2.Length; i++)
		{
			Pair<int, DataDimension> key2 = array[i];
			int index = _dimensionMapping[key2];
			array2[i] = item.RelativeData[index];
		}
		return new PlotRenderArgs(item, new RelativeDataCollection(array2));
	}

	private static T Consolidate<T>(T[] items) where T : DataOperationObject
	{
		int[] array = DataOperationObject.Reduce(items);
		int index = array[0];
		if (!array.All((int i) => i == index))
		{
			return null;
		}
		return items[index];
	}

	private DataDimension[] ConsolidateChildDimensions()
	{
		IOrderedEnumerable<IGrouping<int, Pair<int, DataDimension>>> orderedEnumerable = from d in _childDimensions.SelectMany((Pair<int, DataDimension>[] ds) => ds)
			group d by d.Item2.Index into g
			orderby g.Key
			select g;
		List<DataDimension> list = new List<DataDimension>();
		Dictionary<Pair<int, DataDimension>, Pair<int, DataDimension>> dictionary = new Dictionary<Pair<int, DataDimension>, Pair<int, DataDimension>>();
		foreach (IGrouping<int, Pair<int, DataDimension>> item3 in orderedEnumerable)
		{
			IList<Pair<int, DataDimension>> list2 = ConsolidateDimensions(item3, dictionary);
			foreach (Pair<int, DataDimension> item4 in list2)
			{
				int item = item4.Item1;
				DataDimension dataDimension = item4.Item2;
				if (item != -1)
				{
					PlotRenderer instance = PlotRenderers[item];
					DataDimension dataDimension2 = new DataDimension(DataDimensionSource.GetInstanceSpecificProxy(dataDimension.Source, (DependencyObject)(object)instance), DataDimensionScale.GetInstanceSpecificProxy(dataDimension.Scale, (DependencyObject)(object)instance));
					dataDimension2.Index = dataDimension.Index;
					dataDimension = dataDimension2;
					dictionary[item4] = Pair.Create(item, dataDimension);
				}
				list.Add(dataDimension);
			}
		}
		foreach (Pair<int, DataDimension> key in dictionary.Keys)
		{
			DataDimension item2 = dictionary[key].Item2;
			int value = list.IndexOf(item2);
			_dimensionMapping.Add(key, value);
		}
		return list.ToArray();
	}

	private static IList<Pair<int, DataDimension>> ConsolidateDimensions(IGrouping<int, Pair<int, DataDimension>> dimensions, Dictionary<Pair<int, DataDimension>, Pair<int, DataDimension>> dimensionEquivalence)
	{
		List<Pair<int, DataDimension>> list = new List<Pair<int, DataDimension>>();
		foreach (Pair<int, DataDimension> dimension in dimensions)
		{
			int item = dimension.Item1;
			DataDimension item2 = dimension.Item2;
			bool flag = false;
			int num = 0;
			while (!flag && num < list.Count)
			{
				Pair<int, DataDimension> pair = list[num];
				int item3 = pair.Item1;
				DataDimension item4 = pair.Item2;
				if (item3 == item && item4.Scale.Equals(item2.Scale))
				{
					flag = item4.Source.Equals(item2.Source) || object.ReferenceEquals(item4.Source, DataDimensionSource.SampleData);
					if (flag)
					{
						dimensionEquivalence[dimension] = pair;
					}
					else if (object.ReferenceEquals(item2.Source, DataDimensionSource.SampleData))
					{
						dimensionEquivalence[pair] = dimension;
						list.RemoveAt(num);
						num--;
					}
				}
				num++;
			}
			if (!flag)
			{
				list.Add(dimension);
				dimensionEquivalence.Add(dimension, dimension);
			}
		}
		return list;
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static PlotRendererGroup()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		PlotRenderersPropertyKey = DependencyProperty.Register("PlotRenderers", typeof(PlotRendererCollection), typeof(PlotRendererGroup), new PropertyMetadata((object)null, (PropertyChangedCallback)PlotRenderersChangedShim));
		PlotRenderersProperty = PlotRenderersPropertyKey;
	}

	private static void PlotRenderersChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PlotRendererGroup plotRendererGroup = (PlotRendererGroup)(object)d;
		if (!plotRendererGroup._privateBackingFieldForProperty_PlotRenderers_RevertingDependencyPropertyChange_SL)
		{
			if (plotRendererGroup.IsFrozen)
			{
				plotRendererGroup._privateBackingFieldForProperty_PlotRenderers_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)plotRendererGroup).SetValue(PlotRenderersPropertyKey, e.OldValue);
				plotRendererGroup._privateBackingFieldForProperty_PlotRenderers_RevertingDependencyPropertyChange_SL = false;
				plotRendererGroup.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", plotRendererGroup);
			}
			e.OldValue.SafeSubpropertyChanged(plotRendererGroup.PlotRenderersSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(plotRendererGroup.PlotRenderersSubpropertyChanged_SL, subscribe: true);
			plotRendererGroup.OnSubpropertyChanged();
		}
	}

	private void PlotRenderersSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		PlotRenderers.SafeFreeze();
	}
}
