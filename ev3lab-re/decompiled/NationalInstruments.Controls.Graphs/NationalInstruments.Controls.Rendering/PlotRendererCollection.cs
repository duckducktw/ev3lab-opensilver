using System.Collections.Generic;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls.Rendering;

public class PlotRendererCollection : NotifyingCollection<PlotRenderer>
{
	public PlotRendererCollection()
	{
	}

	public PlotRendererCollection(IEnumerable<PlotRenderer> items)
	{
		AddRange(items);
	}

	protected override bool ChangeItemsCore(int index, int removeCount, PlotRenderer[] newItems)
	{
		GuardExtensions.NoNullNewItems(newItems);
		return base.ChangeItemsCore(index, removeCount, newItems);
	}
}
