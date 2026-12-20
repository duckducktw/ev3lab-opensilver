using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls.Primitives;

public sealed class CartesianPlotObserver : RenderablePlotObserver<Plot>
{
	private static readonly string[] _componentProperties;

	internal static readonly string[] DefaultPlotProperties;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static CartesianPlotObserver()
	{
		_componentProperties = new string[5]
		{
			Plot.HorizontalScaleProperty.GetName(typeof(Plot)),
			Plot.VerticalScaleProperty.GetName(typeof(Plot)),
			RenderablePlot.ActualRendererProperty.GetName(typeof(Plot)),
			PlotBase.VisibilityProperty.GetName(typeof(Plot)),
			PlotBase.IndexProperty.GetName(typeof(Plot))
		};
		DefaultPlotProperties = new string[_componentProperties.Length - 1];
		Array.Copy(_componentProperties, 0, DefaultPlotProperties, 0, DefaultPlotProperties.Length);
	}

	public CartesianPlotObserver(IRenderableGraph parent, Plot component)
		: base(parent, component, _componentProperties)
	{
	}
}
