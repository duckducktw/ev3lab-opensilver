using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class InputDataPlotArea : RenderAreaBase
{
	private readonly Dictionary<int, PlotRenderArgs> _plotRenderArgsCache = new Dictionary<int, PlotRenderArgs>();

	private readonly Dictionary<int, bool> _plotsToRender = new Dictionary<int, bool>();

	private IRasterRenderTarget _frontRasterTarget;

	private IRasterRenderTarget _backRasterTarget;

	private int _drawingIndex;

	private IWeakEventListener<IRenderable> _privateBackingFieldForProperty_RendererInvalidatedListener;

	private EventHandler _privateBackingFieldForEvent_RedrawNeeded;

	internal bool HasData => _plotRenderArgsCache.Count > 0;

	protected IDictionary<int, PlotRenderArgs> PlotRenderArgsCache => _plotRenderArgsCache;

	public bool SuspendRendering { get; set; }

	private IRasterRenderTarget FrontRasterTarget
	{
		get
		{
			EnsureRasterTargets();
			return _frontRasterTarget;
		}
	}

	private IRasterRenderTarget BackRasterTarget
	{
		get
		{
			EnsureRasterTargets();
			return _backRasterTarget;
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

	internal void OnDataDrawn(Size size)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		DataDrawn(size);
	}

	public void RenderData()
	{
		IRasterRenderTarget frontRasterTarget = FrontRasterTarget;
		RenderDataInternal(_plotRenderArgsCache, _plotsToRender, frontRasterTarget);
	}

	internal void RenderDataInternal(IDictionary<int, PlotRenderArgs> plotRenderArgsCache, IDictionary<int, bool> plotsToRender, IRasterRenderTarget rasterTarget)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!SuspendRendering && plotRenderArgsCache.ContainsKey(_drawingIndex) && GetRenderTarget(_drawingIndex) is IDeferredRenderTarget deferredRenderTarget)
		{
			deferredRenderTarget.BeginDraw();
			PlotRenderArgs plotRenderArgs = plotRenderArgsCache[_drawingIndex];
			ClearRasterRenderTarget(rasterTarget);
			if (plotsToRender[_drawingIndex] && (int)plotRenderArgs.Plot.Visibility == 0)
			{
				plotRenderArgsCache[_drawingIndex].Plot.ActualRenderer.Render(plotRenderArgs);
			}
			deferredRenderTarget.EndDraw();
		}
	}

	internal void RenderAll()
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (SuspendRendering || _plotRenderArgsCache.IsEmpty())
		{
			return;
		}
		IDeferredRenderTarget deferredRenderTarget = BackRasterTarget as IDeferredRenderTarget;
		((RasterRenderTarget)deferredRenderTarget).Clear();
		deferredRenderTarget.BeginDraw();
		int[] array = _plotRenderArgsCache.Keys.ToArray();
		PlotRenderArgs plotRenderArgs;
		foreach (int num in array)
		{
			if (num != _drawingIndex)
			{
				plotRenderArgs = _plotRenderArgsCache[num];
				plotRenderArgs = new PlotRenderArgs(BackRasterTarget, plotRenderArgs.Plot, plotRenderArgs.RelativeData);
				_plotRenderArgsCache[num] = plotRenderArgs;
				if ((int)plotRenderArgs.Plot.Visibility == 0)
				{
					_plotRenderArgsCache[num].Plot.ActualRenderer.Render(plotRenderArgs);
				}
			}
		}
		deferredRenderTarget.EndDraw();
		deferredRenderTarget = FrontRasterTarget as IDeferredRenderTarget;
		deferredRenderTarget.BeginDraw();
		((RasterRenderTarget)FrontRasterTarget).Clear();
		plotRenderArgs = _plotRenderArgsCache[_drawingIndex];
		plotRenderArgs = new PlotRenderArgs(FrontRasterTarget, plotRenderArgs.Plot, plotRenderArgs.RelativeData);
		if ((int)plotRenderArgs.Plot.Visibility == 0)
		{
			_plotRenderArgsCache[_drawingIndex].Plot.ActualRenderer.Render(plotRenderArgs);
		}
		deferredRenderTarget.EndDraw();
	}

	public virtual void SetData(int plotIndex, IRenderablePlot plot, RelativeDataCollection relativeData)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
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
		_plotsToRender[plotIndex] = (int)plot.Visibility == 0;
		bool flag = plotIndex != _drawingIndex;
		_drawingIndex = plotIndex;
		IRenderTarget renderTarget = GetRenderTarget(plotIndex);
		PlotRenderArgs value = new PlotRenderArgs(renderTarget, plot, relativeData);
		_plotRenderArgsCache[plotIndex] = value;
		if (flag)
		{
			RenderAll();
		}
	}

	public void SetDrawingIndex(int plotIndex)
	{
		_drawingIndex = plotIndex;
	}

	private IRenderTarget GetRenderTarget(int index)
	{
		if (index == _drawingIndex)
		{
			return FrontRasterTarget;
		}
		return BackRasterTarget;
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
			_drawingIndex = item.Key;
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
		OnRedrawNeeded(EventArgs.Empty);
	}

	private void EnsureRasterTargets()
	{
		if (_frontRasterTarget == null)
		{
			_frontRasterTarget = CreateRasterRenderTarget();
		}
		if (_backRasterTarget == null)
		{
			_backRasterTarget = CreateRasterRenderTarget();
		}
	}

	internal IRasterRenderTarget CallCreateRasterTarget()
	{
		return CreateRasterRenderTarget();
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static InputDataPlotArea()
	{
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
}
