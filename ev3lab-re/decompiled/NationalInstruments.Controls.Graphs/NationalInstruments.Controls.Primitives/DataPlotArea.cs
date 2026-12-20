using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class DataPlotArea : RenderAreaBase
{
	private readonly Dictionary<int, PlotRenderArgs> _plotRenderArgsCache = new Dictionary<int, PlotRenderArgs>();

	private readonly Dictionary<int, bool> _plotsToRender = new Dictionary<int, bool>();

	private DispatcherTimer _timer;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private DateTime _lastRenderTime;

	private IRasterRenderTarget _rasterTargetBackingField;

	private bool _timerCodeCanRender;

	private IWeakEventListener<DispatcherTimer> _privateBackingFieldForProperty_DispatcherTimerTickListener;

	private IWeakEventListener<IRenderable> _privateBackingFieldForProperty_RendererInvalidatedListener;

	private EventHandler _privateBackingFieldForEvent_RedrawNeeded;

	public static readonly DependencyProperty PhosphorColorRampProperty;

	internal bool HasData => _plotRenderArgsCache.Count > 0;

	protected IDictionary<int, PlotRenderArgs> PlotRenderArgsCache => _plotRenderArgsCache;

	public RenderMode ActualRenderMode { get; private set; }

	private IRasterRenderTarget RasterTarget
	{
		get
		{
			if (_rasterTargetBackingField == null && ActualRenderMode == RenderMode.Raster)
			{
				_rasterTargetBackingField = CreateRasterRenderTarget();
				if (_rasterTargetBackingField is RasterRenderTarget)
				{
					((RasterRenderTarget)_rasterTargetBackingField).PhosphorColorRamp = PhosphorColorRamp;
				}
			}
			return _rasterTargetBackingField;
		}
	}

	private IWeakEventListener<DispatcherTimer> DispatcherTimerTickListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DispatcherTimerTickListener, null))
			{
				DispatcherTimerTickListener = WeakEvent.CreateDispatcherTimerTickListener(TimerTick);
			}
			return _privateBackingFieldForProperty_DispatcherTimerTickListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<DispatcherTimer>>.Default.Equals(_privateBackingFieldForProperty_DispatcherTimerTickListener, value))
			{
				_privateBackingFieldForProperty_DispatcherTimerTickListener = value;
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	private IWeakEventListener<IRenderable> RendererInvalidatedListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_RendererInvalidatedListener, null))
			{
				RendererInvalidatedListener = WeakGraphEvent.CreateRenderableInvalidatedListener(PlotRenderer_Invalidated);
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

	[Category("Graph")]
	public ColorRamp PhosphorColorRamp
	{
		get
		{
			return (ColorRamp)((DependencyObject)this).GetValue(PhosphorColorRampProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PhosphorColorRampProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE002:EventHandlersFollowConventions", Justification = "Private event; no need for custom EventArgs type.")]
	internal event Action<Size> DataDrawn = (Size param0) =>
	{
	};

	internal event EventHandler RedrawNeeded
	{
		add
		{
			_privateBackingFieldForEvent_RedrawNeeded = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_RedrawNeeded, value);
		}
		remove
		{
			_privateBackingFieldForEvent_RedrawNeeded = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_RedrawNeeded, value);
		}
	}

	protected DataPlotArea()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		_timer = new DispatcherTimer();
		_timer.Interval = TimeSpan.FromSeconds(1.0);
		DispatcherTimerTickListener.Add(_timer);
		_lastRenderTime = DateTime.Now;
		ActualRenderMode = RenderMode.Vector;
	}

	internal void OnDataDrawn(Size size)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		DataDrawn(size);
	}

	private void TimerTick(object sender, EventArgs e)
	{
		if (_timerCodeCanRender)
		{
			if (_plotRenderArgsCache.Count > 0)
			{
				PlotRenderArgs plotRenderArgs = _plotRenderArgsCache.Values.First();
				if (plotRenderArgs.RelativeData != null && plotRenderArgs.RelativeData[0].Size < 1000)
				{
					_timer.Stop();
					ActualRenderMode = RenderMode.Vector;
					OnRedrawNeeded(EventArgs.Empty);
				}
			}
		}
		else
		{
			_timerCodeCanRender = true;
		}
	}

	public void RenderData()
	{
		IRasterRenderTarget rasterTarget = ((ActualRenderMode == RenderMode.Raster) ? RasterTarget : null);
		RenderDataInternal(_plotRenderArgsCache, _plotsToRender, rasterTarget);
	}

	internal void RenderDataInternal(IDictionary<int, PlotRenderArgs> plotRenderArgsCache, IDictionary<int, bool> plotsToRender, IRasterRenderTarget rasterTarget)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = rasterTarget != null;
		IDeferredRenderTarget deferredRenderTarget = (flag ? (rasterTarget as IDeferredRenderTarget) : null);
		if (flag)
		{
			deferredRenderTarget?.BeginDraw();
		}
		if (_plotsToRender.Values.All((bool render) => !render) && flag)
		{
			ClearRasterRenderTarget(rasterTarget);
		}
		int[] array = plotRenderArgsCache.Keys.ToArray();
		foreach (int key in array)
		{
			PlotRenderArgs plotRenderArgs = plotRenderArgsCache[key];
			if (plotsToRender[key] && (int)plotRenderArgs.Plot.Visibility == 0)
			{
				RelativeDataCollection relativeData = plotRenderArgs.RelativeData;
				if (flag)
				{
					TraitSet traits = relativeData[0].Traits;
					IShiftableRenderTarget shiftableRenderTarget = rasterTarget as IShiftableRenderTarget;
					if (shiftableRenderTarget != null && NamedValueTrait.GetNamedTrait(traits, TraitScope.BufferScope, "Slice Taken") != null)
					{
						if (!shiftableRenderTarget.HasShifted)
						{
							ScaleChangeTrait scaleChangeTrait = traits.GetTraits<ScaleChangeTrait>(TraitScope.BufferScope).FirstOrDefault() ?? ScaleChangeTrait.Zero;
							shiftableRenderTarget.Shift(0.0 - scaleChangeTrait.MaximumDelta, 0.0);
						}
					}
					else if (shiftableRenderTarget == null || !shiftableRenderTarget.HasShifted)
					{
						ClearRasterRenderTarget(rasterTarget);
					}
					plotRenderArgsCache[key].Plot.ActualRenderer.Render(plotRenderArgs);
				}
				else
				{
					RenderTargetHelper.RenderInDrawCycle(plotRenderArgsCache[key].Plot.ActualRenderer, plotRenderArgs);
				}
			}
			else if (!flag)
			{
				RenderTargetHelper.ClearVisuals(plotRenderArgs);
			}
		}
		if (flag)
		{
			deferredRenderTarget?.EndDraw();
		}
	}

	public virtual void SetData(int plotIndex, IRenderablePlot plot, RelativeDataCollection relativeData)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		if (relativeData == null)
		{
			ClearData(plotIndex);
			_plotsToRender[plotIndex] = false;
			return;
		}
		if (relativeData.Count == 0)
		{
			ClearData(plotIndex);
			return;
		}
		_timerCodeCanRender = false;
		_plotsToRender[plotIndex] = (int)plot.Visibility == 0;
		if (RenderMode == RenderMode.Auto && ((_plotRenderArgsCache.ContainsKey(plotIndex) && DateTime.Now.Ticks - _plotRenderArgsCache[plotIndex].LastRender.Ticks < 10000) || relativeData.Size > 1000))
		{
			ActualRenderMode = RenderMode.Raster;
			_timer.Start();
		}
		IRenderTarget renderTarget = GetRenderTarget(plotIndex);
		PlotRenderArgs value = new PlotRenderArgs(renderTarget, plot, relativeData);
		_plotRenderArgsCache[plotIndex] = value;
	}

	private IRenderTarget GetRenderTarget(int index)
	{
		bool flag = _plotRenderArgsCache.TryGetValue(index, out var value);
		if (flag && ((value.RenderTarget is IRasterRenderTarget && ActualRenderMode == RenderMode.Raster) || (value.RenderTarget is IVectorRenderTarget && ActualRenderMode == RenderMode.Vector)))
		{
			return value.RenderTarget;
		}
		if (flag && value.RenderTarget is IVectorRenderTarget)
		{
			RemoveRenderTarget(value.RenderTarget);
		}
		if (ActualRenderMode == RenderMode.Vector)
		{
			SetRasterRenderTargetVisibility((Visibility)1);
			return CreateVectorRenderTarget();
		}
		SetRasterRenderTargetVisibility((Visibility)0);
		return RasterTarget;
	}

	private void SetRasterRenderTargetVisibility(Visibility visibility)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		IRasterRenderTarget rasterTarget = RasterTarget;
		if (rasterTarget != null)
		{
			SetRasterRenderTargetVisibility(rasterTarget, visibility);
		}
	}

	private void PlotRenderer_Invalidated(object sender, RenderInvalidatedEventArgs args)
	{
		PlotRenderer renderer = sender as PlotRenderer;
		if (renderer == null)
		{
			return;
		}
		foreach (KeyValuePair<int, PlotRenderArgs> item in _plotRenderArgsCache.Where((KeyValuePair<int, PlotRenderArgs> kvp) => object.ReferenceEquals(kvp.Value.Plot.ActualRenderer, renderer)))
		{
			RenderTargetHelper.RenderInDrawCycle(renderer, item.Value);
		}
	}

	public void ClearData(int index)
	{
		if (_plotRenderArgsCache.TryGetValue(index, out var value))
		{
			_plotRenderArgsCache.Remove(index);
			value.RelativeData.DisposeAll();
			RenderTargetHelper.ClearVisuals(value);
			if (value.RenderTarget is IRasterRenderTarget rasterRenderTarget)
			{
				IDeferredRenderTarget deferredRenderTarget = rasterRenderTarget as IDeferredRenderTarget;
				deferredRenderTarget?.BeginDraw();
				ClearRasterRenderTarget(rasterRenderTarget);
				deferredRenderTarget?.EndDraw();
			}
		}
	}

	protected abstract IVectorRenderTarget CreateVectorRenderTarget();

	protected abstract IRasterRenderTarget CreateRasterRenderTarget();

	protected abstract void RemoveRenderTarget(IRenderTarget renderTarget);

	protected abstract void ClearRenderTargets();

	protected abstract void SetRasterRenderTargetVisibility(IRasterRenderTarget renderTarget, Visibility visibility);

	protected abstract void ClearRasterRenderTarget(IRasterRenderTarget renderTarget);

	protected override void RenderModeChanged(RenderMode oldMode, RenderMode newMode)
	{
		ClearRenderTargets();
		_plotRenderArgsCache.Clear();
		_rasterTargetBackingField = null;
		ActualRenderMode = ((newMode == RenderMode.Auto) ? RenderMode.Vector : newMode);
		OnRedrawNeeded(EventArgs.Empty);
	}

	private void OnPhosphorColorRampChanged()
	{
		if (RasterTarget is RasterRenderTarget)
		{
			((RasterRenderTarget)RasterTarget).PhosphorColorRamp = PhosphorColorRamp;
		}
	}

	internal IVectorRenderTarget CallCreateVectorTarget()
	{
		return CreateVectorRenderTarget();
	}

	internal IRasterRenderTarget CallCreateRasterTarget()
	{
		return CreateRasterRenderTarget();
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static DataPlotArea()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		PhosphorColorRampProperty = DependencyProperty.Register("PhosphorColorRamp", typeof(ColorRamp), typeof(DataPlotArea), new PropertyMetadata((object)null, (PropertyChangedCallback)PhosphorColorRampChangedShim));
	}

	protected virtual void OnRedrawNeeded(EventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_RedrawNeeded, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}

	private static void PhosphorColorRampChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DataPlotArea dataPlotArea = (DataPlotArea)(object)d;
		object objA = ((DependencyObject)dataPlotArea).ReadLocalValue(PhosphorColorRampProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		e.OldValue.SafeSubpropertyChanged(dataPlotArea.PhosphorColorRampSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(dataPlotArea.PhosphorColorRampSubpropertyChanged_SL, subscribe: true);
		dataPlotArea.OnPhosphorColorRampChanged();
	}

	private void PhosphorColorRampSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnPhosphorColorRampChanged();
	}
}
