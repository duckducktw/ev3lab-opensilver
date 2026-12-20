using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT009:PublicTypesAreNotInInternalNamespaces", Justification = "OK")]
public sealed class QueryableGraphCartesianHelper : QueryableGraphHelper
{
	private double _widthToHeightRatio;

	private double WidthToHeightRatio
	{
		get
		{
			if (_widthToHeightRatio == 0.0)
			{
				bool flag = PlotArea != null && ((FrameworkElement)PlotArea).ActualWidth > 0.0 && ((FrameworkElement)PlotArea).ActualHeight > 0.0;
				_widthToHeightRatio = (flag ? (((FrameworkElement)PlotArea).ActualWidth / ((FrameworkElement)PlotArea).ActualHeight) : 1.0);
			}
			return _widthToHeightRatio;
		}
	}

	public QueryableGraphCartesianHelper(LayeredGraph graph, DefaultPipelineDataProcessor dataProcessor)
		: base(graph, dataProcessor)
	{
	}

	protected override bool IsValidAndCloser(Point relativeStart, Point relativeCurrent, GraphQueryArgs args, ref double minXorCombinedDistance, ref double minYDistance, out bool searchFinished)
	{
		double xDistance = (relativeCurrent.X - relativeStart.X) * WidthToHeightRatio;
		double yDistance = relativeCurrent.Y - relativeStart.Y;
		searchFinished = false;
		if (QueryableGraphHelper.IsValidPosition(xDistance, yDistance, args))
		{
			return QueryableGraphHelper.IsCloser(args.Dimension, xDistance, yDistance, ref minXorCombinedDistance, ref minYDistance, out searchFinished);
		}
		return false;
	}

	protected override void ClearCachedValues()
	{
		_widthToHeightRatio = 0.0;
	}
}
