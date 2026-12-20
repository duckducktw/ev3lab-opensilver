using System;

namespace NationalInstruments.Controls.Primitives;

public interface IPlotObserver : IGraphComponentObserver, IPlot, IProxy<IPlot>, IEquatable<IPlot>
{
	ScaleObserverCollection Scales { get; }
}
