using System.Collections.ObjectModel;
using System.Linq;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class DataItemDPBindingCollection : ObservableCollection<DataItemDPBinding>
{
	public override string ToString()
	{
		string text = string.Empty;
		DataItemDPBinding dataItemDPBinding = Items.LastOrDefault();
		foreach (DataItemDPBinding item in Items)
		{
			text += item;
			if (dataItemDPBinding != item)
			{
				text += "\n";
				continue;
			}
			break;
		}
		return text;
	}
}
