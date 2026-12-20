using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls;

public class PolarPlotCollection : NotifyingCollection<PolarPlot>
{
	protected override bool ChangeItemsCore(int index, int removeCount, PolarPlot[] newItems)
	{
		GuardExtensions.NoNullNewItems(newItems);
		return base.ChangeItemsCore(index, removeCount, newItems);
	}
}
