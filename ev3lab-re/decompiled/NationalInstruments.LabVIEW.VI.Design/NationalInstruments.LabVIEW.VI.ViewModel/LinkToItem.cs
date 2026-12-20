using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public abstract class LinkToItem
{
	public virtual string IndentedName => string.Empty;

	public static bool operator !=(LinkToItem one, LinkToItem two)
	{
		return !(one == two);
	}

	public static bool operator ==(LinkToItem one, LinkToItem two)
	{
		if (!object.ReferenceEquals(one, null))
		{
			return one.Equals(two);
		}
		if (object.ReferenceEquals(two, null))
		{
			return true;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static LinkToItem GetLinkToItem(DataItem dataItem)
	{
		LinkToItem linkToItem = null;
		if (dataItem.DPBindings().Count() == 1)
		{
			return new LinkToControl(dataItem.DPBindings().First().Control);
		}
		return new LinkToDataItem(dataItem);
	}

	public virtual void LinkTo(DataAccessorEditor editor)
	{
		editor.LinkTo = null;
	}

	public override string ToString()
	{
		return IndentedName;
	}
}
