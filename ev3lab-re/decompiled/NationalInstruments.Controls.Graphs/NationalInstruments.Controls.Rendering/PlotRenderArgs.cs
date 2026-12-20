using System;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Rendering;

public sealed class PlotRenderArgs : RenderArgs
{
	private readonly IRenderablePlot _privateBackingFieldForProperty_Plot;

	private readonly RelativeDataCollection _privateBackingFieldForProperty_RelativeData;

	public IRenderablePlot Plot => _privateBackingFieldForProperty_Plot;

	public RelativeDataCollection RelativeData => _privateBackingFieldForProperty_RelativeData;

	public DateTime LastRender { get; internal set; }

	public PlotRenderArgs(IRenderTarget renderTarget, IRenderablePlot plot, RelativeDataCollection relativeData)
		: base(renderTarget)
	{
		plot.GuardParam("plot").NotNull();
		relativeData.GuardParam("relativeData").NotNull();
		_privateBackingFieldForProperty_Plot = plot;
		_privateBackingFieldForProperty_RelativeData = relativeData;
		InitializeInstance();
	}

	public override string ToString()
	{
		return "{0}, RelativeData={1}".FormatWithCurrentCulture(base.ToString(), RelativeData.Count);
	}

	private void InitializeInstance()
	{
		LastRender = DateTime.Now;
	}

	internal PlotRenderArgs(PlotRenderArgs existing, RelativeDataCollection relativeData)
		: this(existing.RenderTarget, existing.Plot, relativeData)
	{
		LastRender = existing.LastRender;
	}
}
