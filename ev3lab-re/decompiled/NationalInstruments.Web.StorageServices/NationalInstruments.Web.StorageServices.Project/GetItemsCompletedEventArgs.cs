using System;
using System.ComponentModel;

namespace NationalInstruments.Web.StorageServices.Project;

public class GetItemsCompletedEventArgs : AsyncCompletedEventArgs
{
	private ProjectItemMetadata[] _items;

	public GetItemsCompletedEventArgs(ProjectItemMetadata[] items, Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
		_items = items;
	}

	public ProjectItemMetadata[] GetItems()
	{
		RaiseExceptionIfNecessary();
		return _items;
	}
}
