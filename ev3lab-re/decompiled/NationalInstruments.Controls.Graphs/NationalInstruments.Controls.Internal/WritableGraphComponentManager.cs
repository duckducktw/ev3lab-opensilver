using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

internal sealed class WritableGraphComponentManager : CartesianGraphComponentManager
{
	public WritableGraphComponentManager(IGraphComponentManagerTarget parent, AxisCollection axes)
		: base(parent, new PlotCollection(), axes, registerAxes: false)
	{
	}

	protected override Plot CreatePlot(int plotIndex, string label)
	{
		Plot plot = new Plot("Input " + label);
		plot.AdjustHorizontalScale = false;
		plot.AdjustVerticalScale = false;
		return plot;
	}

	protected override ChangeKind GetScaleChangeKind(IScaleObserver scaleObserver, ObservedChangeEventArgs e)
	{
		if (e.EventArgs is DataMapperChangedEventArgs)
		{
			return ChangeKind.Data;
		}
		return base.GetScaleChangeKind(scaleObserver, e);
	}
}
