using System.Collections.Generic;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public class RenderablePlotObserver<TPlot> : PlotObserverBase<TPlot> where TPlot : RenderablePlot
{
	private IWeakEventListener<IRenderable> _privateBackingFieldForProperty_RendererInvalidatedListener;

	private static readonly string _actualRendererName = RenderablePlot.ActualRendererProperty.GetName(typeof(RenderablePlot));

	private static readonly string _visibilityName = PlotBase.VisibilityProperty.GetName(typeof(RenderablePlot));

	private static readonly string[] _componentProperties = new string[3]
	{
		PlotBase.IndexProperty.GetName(typeof(RenderablePlot)),
		_actualRendererName,
		_visibilityName
	};

	private static readonly string[] _defaultPlotProperties = new string[2] { _actualRendererName, _visibilityName };

	private readonly PlotObserverCollection _allPlots;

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

	public RenderablePlotObserver(IRenderableGraph parent, TPlot component)
		: this(parent, component, _componentProperties)
	{
	}

	protected RenderablePlotObserver(IRenderableGraph parent, TPlot component, params string[] componentProperties)
		: base((IGraphBase)parent, component, componentProperties)
	{
		_allPlots = null;
		OnComponentPropertyChanged(_actualRendererName, null, component.ActualRenderer);
	}

	protected override void OnComponentPropertyChanged(string propertyName, object oldValue, object newValue)
	{
		UpdateIsValid();
		if (!object.ReferenceEquals(oldValue, newValue) && _actualRendererName.OrdinalEqual(propertyName))
		{
			IRenderable oldSource = oldValue.AssertTypeOrNull<IRenderable>(new string[0]);
			IRenderable newSource = newValue.AssertTypeOrNull<IRenderable>(new string[0]);
			RendererInvalidatedListener.Replace(oldSource, newSource);
		}
		base.OnComponentPropertyChanged(propertyName, oldValue, newValue);
	}

	internal RenderablePlotObserver(IRenderableGraph parent, PlotObserverCollection allPlots, params string[] defaultPlotProperties)
		: this(parent, Proxy.UnwrapTo<TPlot>(allPlots[0]), defaultPlotProperties)
	{
		_allPlots = allPlots;
		_allPlots.CollectionChanging += OnAllPlotsCollectionChanging;
		IsValid = true;
		NotifyCollectionChangingEventArgs e = NotifyCollectionChangingEventArgs.Create(_allPlots, null, 0, out var retrieveChangeCompleteCallbacks);
		OnAllPlotsCollectionChanging(allPlots, e);
		retrieveChangeCompleteCallbacks()();
	}

	internal RenderablePlotObserver(IRenderableGraph parent, PlotObserverCollection allPlots)
		: this(parent, allPlots, _defaultPlotProperties)
	{
	}

	internal void UpdatePlot(TPlot plot)
	{
		Component = plot;
		UpdateIsValid();
	}

	internal void UpdateScales(IEnumerable<IScaleObserver> scaleObservers)
	{
		ScalesCore.ReplaceAll(scaleObservers);
	}

	private void UpdateIsValid()
	{
		if (_allPlots == null)
		{
			IGraphBase graphParent = GraphParent;
			TPlot plot = Plot;
			int isValid;
			if (object.ReferenceEquals(graphParent, plot.GraphParent))
			{
				TPlot plot2 = Plot;
				isValid = ((plot2.Index >= 0) ? 1 : 0);
			}
			else
			{
				isValid = 0;
			}
			IsValid = (byte)isValid != 0;
		}
	}

	private void OnRendererInvalidated(object sender, RenderInvalidatedEventArgs e)
	{
		OnEvent(_actualRendererName, e);
	}

	private void OnAllPlotsCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		if (e.StartingIndex != 0)
		{
			return;
		}
		IPlotObserver oldObserver = ((e.OldItems.Count > 0) ? e.OldItems[0].AssertType<IPlotObserver>(new string[0]) : null);
		e.AddChangeCompleteCallback(() =>
		{
			if (oldObserver != null)
			{
				oldObserver.Scales.CollectionChanging -= OnScalesCollectionChanging;
			}
			IPlotObserver plotObserver = _allPlots[0];
			ScalesCore.ReplaceAll(plotObserver.Scales);
			plotObserver.Scales.CollectionChanging += OnScalesCollectionChanging;
			Component = Proxy.UnwrapTo<TPlot>(plotObserver);
		});
	}

	private void OnScalesCollectionChanging(object sender, NotifyCollectionChangingEventArgs e)
	{
		ScalesCore.ReplaceRange(e.StartingIndex, e.OldItems.Count, e.NewItems.AssertType<IEnumerable<IScaleObserver>>(new string[0]));
	}
}
