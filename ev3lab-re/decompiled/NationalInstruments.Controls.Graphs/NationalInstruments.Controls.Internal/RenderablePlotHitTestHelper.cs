using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class RenderablePlotHitTestHelper
{
	private delegate bool TryGetRelativeData(int plotIndex, out RelativeDataCollection collection);

	private readonly LayeredGraph _graph;

	private readonly WritableGraph _writableGraph;

	private RasterRenderTarget _rasterCache;

	private RasterRenderTarget _writableRasterCache;

	internal RenderablePlotHitTestHelper(LayeredGraph graph)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		SizeChangedEventHandler val = null;
		// base._002Ector(); (removed)
		_graph = graph;
		_graph.AllPlots.CollectionChanging += ClearGraphCache;
		_graph.DataProcessed += ClearGraphCache;
		_graph.PlotAreaInternal.RedrawNeeded += ClearCaches;
		LayeredGraph graph2 = _graph;
		if (val == null)
		{
			val = (object o, SizeChangedEventArgs e) =>
			{
				_rasterCache = null;
				_writableRasterCache = null;
			};
		}
		((FrameworkElement)graph2).SizeChanged += val;
		_writableGraph = _graph as WritableGraph;
		if (_writableGraph != null)
		{
			_writableGraph.InputPlots.CollectionChanging += ClearWritableGraphCache;
			_writableGraph.InputData.CollectionChanging += ClearWritableGraphCache;
			_writableGraph.InputDataChanged += ClearWritableGraphCache;
		}
	}

	internal IEnumerable<IPlot> GetHitTestedPlotsWithRenderedInterpolation(IEnumerable<UIElement> hitTestResults, Point plotPoint)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		_ = Default<IPlot>.EmptyArray;
		if (_graph.ActualRenderMode == RenderMode.Vector)
		{
			return hitTestResults.Select((UIElement htr) => VectorRenderTarget.GetPlot(htr)).WhereNotNull();
		}
		CacheRasterData();
		if (_writableRasterCache == null)
		{
			return _rasterCache.HitTestPlots(plotPoint);
		}
		return _writableRasterCache.HitTestPlots(plotPoint).Concat(_rasterCache.HitTestPlots(plotPoint));
	}

	private void CacheRasterData()
	{
		CacheRasterData(ref _rasterCache, _graph.GetPlotAreaSize, _graph.AllPlots.Select((IPlotObserver observer) => observer.Value).ToArray(), _graph.TryGetRelativeData);
		if (_writableGraph != null)
		{
			CacheRasterData(ref _writableRasterCache, _writableGraph.GetPlotAreaSize, _writableGraph.InputPlots.Cast<IPlot>().ToArray(), _writableGraph.TryGetRelativeInputData);
		}
	}

	private static void CacheRasterData(ref RasterRenderTarget cache, Func<Size> getPlotAreaSize, IList<IPlot> plots, TryGetRelativeData tryGetRelativeData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		cache = new RasterRenderTarget(getPlotAreaSize(), plots);
		((IDeferredRenderTarget)cache).BeginDraw();
		for (int i = 0; i < plots.Count; i++)
		{
			IRenderablePlot renderablePlot = plots[i].AssertType<IRenderablePlot>(new string[0]);
			if (tryGetRelativeData(renderablePlot.Index, out var collection) && collection.Count > 0 && collection.Size > 0)
			{
				cache.SetCurrentPlot(renderablePlot);
				PlotRenderArgs renderArgs = new PlotRenderArgs(cache, renderablePlot, collection);
				renderablePlot.ActualRenderer.Render(renderArgs);
			}
		}
	}

	private void ClearCaches(object sender, EventArgs args)
	{
		ClearGraphCache(sender, args);
		ClearWritableGraphCache(sender, args);
	}

	private void ClearGraphCache(object sender, EventArgs args)
	{
		if (_rasterCache != null)
		{
			RenderTargetHelper.Clear(_rasterCache);
		}
	}

	private void ClearWritableGraphCache(object sender, EventArgs args)
	{
		if (_writableRasterCache != null)
		{
			RenderTargetHelper.Clear(_writableRasterCache);
		}
	}
}
