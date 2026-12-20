using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

public class MessageCollection : ObservableCollection<Message>, IMessageCollectionOperations
{
	public void ClearByCode(int code)
	{
		List<Message> list = this.ToList();
		foreach (Message item in list)
		{
			if (item.Code == code)
			{
				Remove(item);
			}
		}
	}

	public void ClearByCategory(string category)
	{
		List<Message> list = this.ToList();
		foreach (Message item in list)
		{
			if (item.Category.Equals(category))
			{
				Remove(item);
			}
		}
	}
}
