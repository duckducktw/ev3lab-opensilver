using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Divelements.SandRibbon;

public class EditingContextCollection : Collection<EditingContext>
{
	private Ribbon x7dbf5865e0ab6623;

	private Dictionary<string, EditingContext> xba38fdafb6633fdf;

	public EditingContext this[string reference]
	{
		get
		{
			if (xba38fdafb6633fdf.TryGetValue(reference, out var value))
			{
				return value;
			}
			return null;
		}
	}

	internal EditingContextCollection(Ribbon ribbon)
	{
		x7dbf5865e0ab6623 = ribbon;
		xba38fdafb6633fdf = new Dictionary<string, EditingContext>();
	}

	internal void xf81d8cf76774e95c()
	{
		xba38fdafb6633fdf.Clear();
		using (IEnumerator<EditingContext> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				EditingContext current = enumerator.Current;
				if (current.Reference.Length != 0)
				{
					xba38fdafb6633fdf[current.Reference] = current;
				}
			}
		}
		x7dbf5865e0ab6623.xf81d8cf76774e95c();
	}

	protected override void ClearItems()
	{
		base.ClearItems();
		using (IEnumerator<EditingContext> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				EditingContext current = enumerator.Current;
				current.Ribbon = null;
			}
		}
		xf81d8cf76774e95c();
	}

	protected override void InsertItem(int index, EditingContext item)
	{
		base.InsertItem(index, item);
		item.Ribbon = x7dbf5865e0ab6623;
		xf81d8cf76774e95c();
	}

	protected override void RemoveItem(int index)
	{
		EditingContext editingContext = base[index];
		base.RemoveItem(index);
		editingContext.Ribbon = null;
		xf81d8cf76774e95c();
	}
}
