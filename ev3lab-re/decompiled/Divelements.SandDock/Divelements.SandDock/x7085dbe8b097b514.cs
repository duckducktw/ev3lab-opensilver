using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Divelements.SandDock;

internal class x7085dbe8b097b514 : Collection<DockedSplitContainer>
{
	private DockSite x7f72cb59f44fe44c;

	internal x7085dbe8b097b514(DockSite dockSite)
	{
		x7f72cb59f44fe44c = dockSite;
	}

	protected override void InsertItem(int index, DockedSplitContainer item)
	{
		base.InsertItem(index, item);
		x7f72cb59f44fe44c.x59a51642731871cf(item);
	}

	protected override void RemoveItem(int index)
	{
		DockedSplitContainer x32a48f2091f0f2d = base[index];
		base.RemoveItem(index);
		x7f72cb59f44fe44c.x6b1f030b7c0c283f(x32a48f2091f0f2d);
	}

	protected override void ClearItems()
	{
		using (IEnumerator<DockedSplitContainer> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DockedSplitContainer current = enumerator.Current;
				x7f72cb59f44fe44c.x6b1f030b7c0c283f(current);
			}
		}
		base.ClearItems();
	}
}
