using System.Windows.Controls;
using System;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.Internal;

internal sealed class IntensityGraphComponentManager : CartesianGraphComponentManager
{
	public IntensityGraphComponentManager(IGraphComponentManagerTarget parent, PlotCollection plots)
		: base(parent, plots, new AxisCollection())
	{
	}

	protected override System.Windows.Controls.Orientation? GetScaleOrientation(IScaleObserver scaleObserver)
	{
		CartesianScaleObserver cartesianScaleObserver = scaleObserver.AssertType<CartesianScaleObserver>(new string[0]);
		if (!(cartesianScaleObserver.Scale is ColorDataScale))
		{
			return base.GetScaleOrientation(scaleObserver);
		}
		return null;
	}
}
