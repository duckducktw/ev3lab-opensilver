using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;

namespace Divelements.SandRibbon;

public class GroupVariantCollection : Collection<GroupVariant>
{
	private RibbonGroup xb6a159a84cb992d6;

	internal GroupVariantCollection(RibbonGroup parent)
	{
		xb6a159a84cb992d6 = parent;
	}

	internal void xa17a53fac232f06f()
	{
		((UIElement)xb6a159a84cb992d6).InvalidateMeasure();
	}

	protected override void ClearItems()
	{
		base.ClearItems();
		using (IEnumerator<GroupVariant> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GroupVariant current = enumerator.Current;
				current.Group = null;
			}
		}
		xa17a53fac232f06f();
	}

	protected override void InsertItem(int index, GroupVariant item)
	{
		base.InsertItem(index, item);
		item.Group = xb6a159a84cb992d6;
		xa17a53fac232f06f();
	}

	protected override void RemoveItem(int index)
	{
		GroupVariant groupVariant = base[index];
		groupVariant.Group = null;
		base.RemoveItem(index);
		xa17a53fac232f06f();
	}
}
