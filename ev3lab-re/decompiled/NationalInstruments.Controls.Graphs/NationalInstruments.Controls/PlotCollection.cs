using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls;

public sealed class PlotCollection : NotifyingCollection<Plot>
{
	protected override bool ChangeItemsCore(int index, int removeCount, Plot[] newItems)
	{
		GuardExtensions.NoNullNewItems(newItems);
		return base.ChangeItemsCore(index, removeCount, newItems);
	}
}
