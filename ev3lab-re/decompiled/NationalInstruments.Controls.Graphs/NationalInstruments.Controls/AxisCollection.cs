using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls;

public class AxisCollection : NotifyingCollection<ICartesianAxis>
{
	protected override bool ChangeItemsCore(int index, int removeCount, ICartesianAxis[] newItems)
	{
		GuardExtensions.NoNullNewItems(newItems);
		return base.ChangeItemsCore(index, removeCount, newItems);
	}
}
