using System;
using System.ComponentModel;

namespace NationalInstruments.Web.StorageServices.Project;

public class DeleteItemCompletedEventArgs : AsyncCompletedEventArgs
{
	public DeleteItemCompletedEventArgs(Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
	}
}
