using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class LinkToDataItem : LinkToItem
{
	public DataItem DataItem { get; set; }

	public override string IndentedName => "    " + QualifiedName.ToStringOrDefault(DataItem.Name);

	public LinkToDataItem(DataItem item)
	{
		DataItem = item;
	}

	public override bool Equals(object obj)
	{
		LinkToDataItem linkToDataItem = obj as LinkToDataItem;
		if (linkToDataItem != null)
		{
			return linkToDataItem.DataItem == DataItem;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override void LinkTo(DataAccessorEditor editor)
	{
		editor.ConnectToDataItem(DataItem);
	}
}
