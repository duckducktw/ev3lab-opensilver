using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

internal sealed class PolarGraphComponentManager : GraphComponentManager<PolarPlot, IScale>
{
	private const string VisibilityName = "Visibility";

	private const string ActualRendererName = "ActualRenderer";

	public PolarPlotCollection PolarPlots => Plots.AssertType<PolarPlotCollection>(new string[0]);

	public NotifyingCollection<IScale> PolarAxes => Axes.AssertType<NotifyingCollection<IScale>>(new string[0]);

	public PolarGraphComponentManager(IGraphComponentManagerTarget parent)
		: base(parent, (NotifyingCollection<PolarPlot>)new PolarPlotCollection(), new NotifyingCollection<IScale>(), true)
	{
	}

	protected override PolarPlot CreatePlot(int plotIndex, string label)
	{
		return new PolarPlot(label);
	}

	protected override IScale CreateAxis(Orientation orientation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)orientation != 1)
		{
			return new PolarRadiusAxis();
		}
		return new PolarAngularAxis();
	}

	protected override Orientation? GetScaleOrientation(IScaleObserver scaleObserver)
	{
		Orientation? result;
		if (scaleObserver.Value is PolarAngularAxis)
		{
			result = (Orientation)1;
		}
		else
		{
			result = ((!(scaleObserver.Value is PolarRadiusAxis)) ? ((Orientation?)null) : new Orientation?((Orientation)0));
		}
		return result;
	}

	protected override PlotObserverBase<PolarPlot> CreateDefaultPlotObserver(PlotObserverCollection allPlots)
	{
		return new RenderablePlotObserver<PolarPlot>(Parent, allPlots);
	}

	protected override void UpdatePlotObserver(PolarPlot PolarPlot, ref PlotObserverBase<PolarPlot> plotObserver)
	{
		if (plotObserver == null)
		{
			plotObserver = new RenderablePlotObserver<PolarPlot>(Parent, PolarPlot);
		}
		else
		{
			plotObserver.AssertType<RenderablePlotObserver<PolarPlot>>(new string[0]).UpdatePlot(PolarPlot);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	protected override void UpdateScaleObserver(IScale scale, ref IScaleObserver scaleObserver, out IScale oldScale)
	{
		if (scaleObserver == null)
		{
			oldScale = null;
			scaleObserver = new ScaleObserver(Parent, scale);
		}
		else
		{
			oldScale = scaleObserver.Value;
			scaleObserver.AssertType<ScaleObserver>(new string[0]).UpdateScale(scale);
		}
	}

	protected override void UpdatePlotScales(PlotObserverBase<PolarPlot> plotObserver, IScaleObserver[] scaleObservers)
	{
		plotObserver.AssertType<RenderablePlotObserver<PolarPlot>>(new string[0]).UpdateScales(scaleObservers);
	}

	protected override IEnumerable<IScale> GetReferencedScales(PlotObserverBase<PolarPlot> plotObserver)
	{
		yield break;
	}
}
