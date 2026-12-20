using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class PlotObserverCollection : ReadOnlyNotifyingCollection<IPlotObserver>
{
	public PlotObserverCollection(NotifyingCollection<IPlotObserver> collection)
		: base(collection)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1061:DoNotHideBaseClassMethods", Justification = "Provides more general functionality than base class member.")]
	public bool Contains(IPlot plot)
	{
		int num = IndexOf(plot);
		return num >= 0;
	}

	[SuppressMessage("Microsoft.Design", "CA1061:DoNotHideBaseClassMethods", Justification = "Provides more general functionality than base class member.")]
	public int IndexOf(IPlot plot)
	{
		return Items.IndexOf((IPlotObserver r) => r.Equals(plot));
	}
}
