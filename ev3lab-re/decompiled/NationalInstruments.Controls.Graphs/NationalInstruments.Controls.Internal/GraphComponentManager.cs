using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal abstract class GraphComponentManager<TPlot, TScale> where TPlot : class, IPlot where TScale : class, IScale
{
	[Flags]
	protected enum ChangeKind
	{
		None = 0,
		Visual = 1,
		Data = 2,
		VisualAndData = Visual | Data
	}

	private const string DefaultPlotLabel = "Plot 0";

	private const string ScalesName = "Scales";

	private const string VisibilityName = "Visibility";

	private const string ActualRendererName = "ActualRenderer";

	private readonly NotifyingCollection<TPlot> _plots;

	private readonly GraphComponentObserverCollection<IPlotObserver, PlotObserverBase<TPlot>> _allPlots;

	private PlotObserverBase<TPlot> _defaultPlotObserver;

	private PlotObserverCollection _readonlyAllPlots;

	private readonly bool _registerAxes;

	private readonly NotifyingCollection<TScale> _axes;

	private readonly GraphComponentObserverCollection<IScaleObserver, ScaleObserverBase<IScale>> _allScales;

	private readonly IScaleObserver[] _defaultScaleObservers = new IScaleObserver[2];

	private ScaleObserverCollection _readonlyAllScales;

	public PlotObserverBase<TPlot> DefaultPlotObserver
	{
		get
		{
			InitializeAllPlots();
			return _defaultPlotObserver;
		}
	}

	public PlotObserverCollection AllPlots
	{
		get
		{
			InitializeAllPlots();
			return _readonlyAllPlots;
		}
	}

	public ScaleObserverCollection AllScales
	{
		get
		{
			if (_readonlyAllScales == null)
			{
				_readonlyAllScales = new ScaleObserverCollection(_allScales);
			}
			return _readonlyAllScales;
		}
	}

	protected IGraphComponentManagerTarget Parent { get; private set; }

	protected NotifyingCollection<TPlot> Plots => _plots;

	protected NotifyingCollection<TScale> Axes => _axes;

	protected GraphComponentManager(IGraphComponentManagerTarget parent, NotifyingCollection<TPlot> plots, NotifyingCollection<TScale> axes, bool registerAxes = true)
	{
		Parent = parent;
		_plots = plots;
		_axes = axes;
		_registerAxes = registerAxes;
		_allPlots = new GraphComponentObserverCollection<IPlotObserver, PlotObserverBase<TPlot>>();
		_allScales = new GraphComponentObserverCollection<IScaleObserver, ScaleObserverBase<IScale>>();
		_plots.CollectionChanging += OnPlotsCollectionChanging;
		_axes.CollectionChanging += OnScaleCollectionChanging;
		_allPlots.CollectionChanging += OnAllPlotsCollectionChanging;
		_allScales.CollectionChanging += OnAllScalesCollectionChanging;
		Parent.Data.CollectionChanging += OnDataCollectionChanging;
	}

	public TPlot GetPlot(int plotIndex)
	{
		if (plotIndex < _allPlots.Count)
		{
			return _allPlots[plotIndex].Plot;
		}
		return _allPlots[0].Plot;
	}

	public TPlot GetOrCreatePlot(int plotIndex)
	{
		if (plotIndex >= _allPlots.Count)
		{
			PlotObserverBase<TPlot> item = CreatePlotObserver(plotIndex);
			_allPlots.Add(item);
		}
		return GetPlot(plotIndex);
	}

	public IScaleObserver GetDefaultScaleObserver(Orientation orientation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		int orientationIndex = GetOrientationIndex(orientation);
		return _defaultScaleObservers[orientationIndex] ?? UpdateDefaultScaleObserver(orientation);
	}

	public IScaleObserver GetOrCreateScaleObserver(IScale scale)
	{
		return GetOrCreateScaleObserver(scale, _allScales, add: true);
	}

	public void UpdatePlotScales(int plotIndex, IList<IScale> scales)
	{
		PlotObserverBase<TPlot> plotObserver = _allPlots[plotIndex];
		IScaleObserver[] array = new IScaleObserver[scales.Count];
		for (int i = 0; i < scales.Count; i++)
		{
			array[i] = GetOrCreateScaleObserver(scales[i], AllScales, add: false);
		}
		UpdatePlotScales(plotObserver, array);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "Ease of use")]
	public void MonitorDefaultPlotRenderers(PlotRendererCollection oldRenderers, PlotRendererCollection newRenderers)
	{
		if (!object.ReferenceEquals(oldRenderers, newRenderers))
		{
			oldRenderers.IfNotNull((PlotRendererCollection o) =>
			{
				o.CollectionChanging -= OnDefaultPlotRenderersCollectionChanging;
			});
			newRenderers.CollectionChanging += OnDefaultPlotRenderersCollectionChanging;
		}
	}

	protected abstract TPlot CreatePlot(int plotIndex, string label);

	protected abstract TScale CreateAxis(Orientation orientation);

	protected abstract Orientation? GetScaleOrientation(IScaleObserver scaleObserver);

	protected abstract PlotObserverBase<TPlot> CreateDefaultPlotObserver(PlotObserverCollection allPlots);

	protected abstract void UpdatePlotObserver(TPlot plot, ref PlotObserverBase<TPlot> plotObserver);

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	protected abstract void UpdateScaleObserver(IScale scale, ref IScaleObserver scaleObserver, out IScale oldScale);

	protected abstract void UpdatePlotScales(PlotObserverBase<TPlot> plotObserver, IScaleObserver[] scaleObservers);

	protected abstract IEnumerable<IScale> GetReferencedScales(PlotObserverBase<TPlot> plotObserver);

	protected virtual ChangeKind GetPlotChangeKind(PlotObserverBase<TPlot> plotObserver, ObservedChangeEventArgs e)
	{
		RenderInvalidatedEventArgs e2 = e.EventArgs as RenderInvalidatedEventArgs;
		NotifyCollectionChangingEventArgs e3 = e.EventArgs as NotifyCollectionChangingEventArgs;
		ChangeKind result;
		if (e2 != null)
		{
			result = (ChangeKind)e2.Reason;
		}
		else if (e3 == null || !"Scales".OrdinalEqual(e.MemberName))
		{
			result = ((e.Source == ObservedChangeSource.ComponentProperty && "Visibility".OrdinalEqual(e.MemberName)) ? ChangeKind.Visual : ((e.Source == ObservedChangeSource.ComponentProperty && "ActualRenderer".OrdinalEqual(e.MemberName)) ? ChangeKind.Visual : ChangeKind.None));
		}
		else
		{
			result = ChangeKind.None;
			OnScaleCollectionChanging(plotObserver, e3);
		}
		return result;
	}

	protected virtual ChangeKind GetScaleChangeKind(IScaleObserver scaleObserver, ObservedChangeEventArgs e)
	{
		if (e.EventArgs is DataMapperChangedEventArgs e2)
		{
			return (!"AdjustRange".OrdinalEqual(e2.Source)) ? ChangeKind.Data : ChangeKind.None;
		}
		return ChangeKind.None;
	}

	private void InitializeAllPlots()
	{
		if (_readonlyAllPlots == null)
		{
			if (_allPlots.Count == 0)
			{
				PlotObserverBase<TPlot> item = ((_plots.Count == 0) ? CreatePlotObserver(0) : CreatePlotObserver(_plots[0]));
				_allPlots.Add(item);
			}
			_readonlyAllPlots = new PlotObserverCollection(_allPlots);
			_defaultPlotObserver = CreateDefaultPlotObserver(_readonlyAllPlots);
		}
	}

	private PlotObserverBase<TPlot> CreatePlotObserver(int plotIndex)
	{
		string label = string.Format(CultureInfo.InvariantCulture, "Plot {0}", new object[1] { plotIndex + 1 });
		TPlot plot = CreatePlot(plotIndex, label);
		return CreatePlotObserver(plot);
	}

	private PlotObserverBase<TPlot> CreatePlotObserver(TPlot plot)
	{
		PlotObserverBase<TPlot> plotObserver = null;
		UpdatePlotObserver(plot, ref plotObserver);
		return plotObserver;
	}

	private void OnPlotObserverChange(object sender, ObservedChangeEventArgs e)
	{
		PlotObserverBase<TPlot> plotObserverBase = sender.AssertType<PlotObserverBase<TPlot>>(new string[0]);
		int index = plotObserverBase.Index;
		if (index >= 0)
		{
			ChangeKind plotChangeKind = GetPlotChangeKind(plotObserverBase, e);
			if (plotChangeKind.HasFlag(ChangeKind.Data))
			{
				Parent.InvalidatePipeline();
			}
			else if (plotChangeKind.HasFlag(ChangeKind.Visual))
			{
				Parent.OnPlotVisualChange(index);
			}
		}
	}

	private void OnPlotsCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		int startingIndex = e.StartingIndex;
		int count = e.NewItems.Count;
		int num = e.OldItems.Count;
		int num2 = Plots.Count - num + count;
		int target = Math.Min((num2 < Parent.Data.Count) ? (Plots.Count - startingIndex) : 0, Plots.Count);
		count.UseIfLarger(ref target);
		if (num2 == 0 && target == 0)
		{
			target = 1;
		}
		PlotObserverBase<TPlot>[] array = new PlotObserverBase<TPlot>[target];
		for (int i = 0; i < target; i++)
		{
			int num3 = i + startingIndex;
			PlotObserverBase<TPlot> plotObserverBase;
			if (i < count)
			{
				TPlot plot = e.NewItems[i].AssertType<TPlot>(new string[0]);
				plotObserverBase = CreatePlotObserver(plot);
				foreach (IScale referencedScale in GetReferencedScales(plotObserverBase))
				{
					GetOrCreateScaleObserver(referencedScale);
				}
				if (i >= num && num3 < _allPlots.Count && num3 >= Plots.Count)
				{
					num++;
				}
			}
			else if (num3 < num2)
			{
				int index = num3 + num - count;
				plotObserverBase = _allPlots[index];
				num++;
			}
			else
			{
				plotObserverBase = CreatePlotObserver(num3);
			}
			array[i] = plotObserverBase;
		}
		int oldAllPlotsCount = _allPlots.Count;
		_allPlots.ReplaceRange(startingIndex, num, array);
		e.AddChangeCompleteCallback(() =>
		{
			Parent.InvalidateVisuals(Enumerable.Range(0, oldAllPlotsCount));
		});
	}

	private void OnAllPlotsCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		GraphControl.OnGraphChildrenCollectionChanging(Parent, sender, e);
		HashSet<IScaleObserver> hashSet = new HashSet<IScaleObserver>();
		foreach (PlotObserverBase<TPlot> oldItem in e.OldItems)
		{
			oldItem.Change -= OnPlotObserverChange;
			hashSet.UnionWith(oldItem.Scales);
		}
		HashSet<IScaleObserver> hashSet2 = new HashSet<IScaleObserver>();
		foreach (PlotObserverBase<TPlot> newItem in e.NewItems)
		{
			newItem.Change += OnPlotObserverChange;
			hashSet2.UnionWith(newItem.Scales);
		}
		if (hashSet.Count + hashSet2.Count > 0)
		{
			hashSet.ExceptWith(hashSet2);
			NotifyCollectionChangingEventArgs args = new NotifyCollectionChangingEventArgs(hashSet2.ToArray(), hashSet.ToArray(), 0);
			e.AddChangeCompleteCallback(() =>
			{
				OnScaleCollectionChanging(null, args);
			});
		}
	}

	private void OnDataCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		e.AddChangeCompleteCallback(OnDataCollectionChanged);
	}

	private void OnDataCollectionChanged()
	{
		int target = 1;
		Parent.Data.Count.UseIfLarger(ref target);
		Plots.Count.UseIfLarger(ref target);
		int num = _allPlots.Count - target;
		if (num > 0)
		{
			_allPlots.RemoveRange(target, num);
		}
	}

	private static void OnDefaultPlotRenderersCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		PlotRendererCollection plotRendererCollection = sender.AssertType<PlotRendererCollection>(new string[0]);
		int num = plotRendererCollection.Count + e.NewItems.Count - e.OldItems.Count;
		plotRendererCollection.GuardValue("DefaultPlotRenderers").Satisfies(num > 0, "DefaultPlotRenderers must always contain at least one item.", new object[0]);
	}

	private static int GetOrientationIndex(Orientation orientation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		return ((int)orientation != 1) ? 1 : 0;
	}

	private static Orientation GetOrientation(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return ((index == 0) ? Orientation.Vertical : Orientation.Horizontal);
	}

	private IScaleObserver CreateScaleObserver(IScale scale)
	{
		IScaleObserver scaleObserver = null;
		UpdateScaleObserver(scale, ref scaleObserver, out var _);
		return scaleObserver;
	}

	private IScaleObserver GetOrCreateScaleObserver(IScale scale, IList<IScaleObserver> collection, bool add)
	{
		int num = collection.IndexOf((IScaleObserver r) => r.Equals(scale));
		IScaleObserver scaleObserver;
		if (num >= 0)
		{
			scaleObserver = collection[num];
		}
		else
		{
			scaleObserver = CreateScaleObserver(Proxy.Unwrap(scale));
			if (add)
			{
				collection.Add(scaleObserver);
			}
		}
		return scaleObserver;
	}

	private IScaleObserver UpdateDefaultScaleObserver(Orientation orientation)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		TScale val = null;
		foreach (TScale axis in Axes)
		{
			int num = AllScales.IndexOf(axis);
			if (num >= 0)
			{
				IScaleObserver scaleObserver = AllScales[num];
				if (GetScaleOrientation(scaleObserver) == (Orientation?)orientation)
				{
					val = axis;
					break;
				}
			}
		}
		if (val == null)
		{
			val = CreateAxis(orientation);
		}
		int orientationIndex = GetOrientationIndex(orientation);
		UpdateScaleObserver(val, ref _defaultScaleObservers[orientationIndex], out var oldScale);
		IScaleObserver scaleObserver2 = _defaultScaleObservers[orientationIndex];
		if (!object.ReferenceEquals(oldScale, val))
		{
			if (oldScale != null)
			{
				Parent.OnScaleDataChange(oldScale);
				Parent.OnScaleVisualChange(oldScale, add: false);
			}
			Parent.OnScaleDataChange(scaleObserver2);
			Parent.OnScaleVisualChange(scaleObserver2, add: true);
		}
		return scaleObserver2;
	}

	private void OnScaleObserverChange(object sender, ObservedChangeEventArgs e)
	{
		IScaleObserver scaleObserver = sender.AssertType<IScaleObserver>(new string[0]);
		ChangeKind scaleChangeKind = GetScaleChangeKind(scaleObserver, e);
		if (scaleChangeKind.HasFlag(ChangeKind.Data))
		{
			Parent.OnScaleDataChange(scaleObserver);
		}
		if (scaleChangeKind.HasFlag(ChangeKind.Visual))
		{
			Parent.OnScaleVisualChange(scaleObserver, add: true);
		}
	}

	private void OnScaleCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		List<IScaleObserver> list = new List<IScaleObserver>(_allScales);
		PlotObserverBase<TPlot> source = sender as PlotObserverBase<TPlot>;
		foreach (IScale oldItem in e.OldItems)
		{
			IScale oldScale = Proxy.Unwrap(oldItem);
			int num = list.IndexOf((IScaleObserver r) => r.Equals(oldScale));
			if (num >= 0 && !e.NewItems.Contains(oldScale) && (object.ReferenceEquals(sender, Axes) || !(oldScale is TScale) || !Axes.Contains((TScale)oldScale)) && !AllPlots.Any((IPlotObserver r) => !object.ReferenceEquals(r, source) && GetReferencedScales(r.AssertType<PlotObserverBase<TPlot>>(new string[0])).Contains(oldScale)))
			{
				list.RemoveAt(num);
			}
		}
		foreach (IScale newItem in e.NewItems)
		{
			GetOrCreateScaleObserver(newItem, list, add: true);
		}
		_allScales.ReplaceAll(list);
		if (sender != Axes)
		{
			return;
		}
		foreach (IScale oldItem2 in e.OldItems)
		{
			Parent.OnScaleVisualChange(oldItem2, add: false);
		}
		foreach (IScale newItem2 in e.NewItems)
		{
			Parent.OnScaleVisualChange(newItem2, add: true);
		}
		e.AddChangeCompleteCallback(() =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < _defaultScaleObservers.Length; i++)
			{
				if (_defaultScaleObservers[i] != null)
				{
					Orientation orientation = GetOrientation(i);
					UpdateDefaultScaleObserver(orientation);
				}
			}
			Parent.InvalidatePipeline();
		});
	}

	private void OnAllScalesCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		if (_registerAxes)
		{
			GraphControl.OnGraphChildrenCollectionChanging(Parent, sender, e);
		}
		foreach (IScaleObserver oldItem in e.OldItems)
		{
			oldItem.Change -= OnScaleObserverChange;
		}
		foreach (IScaleObserver newItem in e.NewItems)
		{
			newItem.Change += OnScaleObserverChange;
		}
	}
}
