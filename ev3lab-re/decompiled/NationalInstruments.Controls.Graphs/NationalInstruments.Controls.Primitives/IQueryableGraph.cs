using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Primitives;

public interface IQueryableGraph : IGraphBase
{
	PlotObserverCollection AllPlots { get; }

	ScaleObserverCollection AllScales { get; }

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	Size GetPlotAreaSize();

	double DataToRelative(IScale scale, object value);

	Point DataToRelative(IPlot plot, IList value);

	Point DataToScreen(IPlot plot, IList value);

	object RelativeToData(IScale scale, double relativeValue);

	IList RelativeToData(IPlot plot, Point relativePosition);

	Point RelativeToScreen(Point relativePosition);

	IList ScreenToData(IPlot plot, Point screenPosition);

	Point ScreenToRelative(Point screenPosition);

	PlotValue GetValue(IPlot plot, int dataIndex);

	IList<IBuffer> FindValues(IPlot plot, IRange horizontalRange, IRange verticalRange, bool isInclusive);

	PlotValue FindNearestValue(IPlot startingPlot, Point relativePosition, GraphQueryArgs args);

	IEnumerable<PlotValue> FindNearestValues(IScale axis, double relativeValue, GraphQueryArgs args);

	IEnumerable<IPlotObserver> GetPlots(IScale axis);

	Orientation GetOrientation(IScale axis);

	IScaleObserver GetDefaultAxis(Orientation orientation);

	IScaleObserver GetAxis(IPlot plot, Orientation orientation);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "By design")]
	IPlotObserver GetDefaultPlot();

	bool ContainsAxis(IScale axis);

	bool ContainsScale(IScale scale);

	bool ContainsPlot(IPlot plot);
}
