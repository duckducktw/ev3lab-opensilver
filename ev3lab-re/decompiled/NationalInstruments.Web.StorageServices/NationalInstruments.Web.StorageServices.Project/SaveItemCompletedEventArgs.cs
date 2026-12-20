using System;
using System.ComponentModel;

namespace NationalInstruments.Web.StorageServices.Project;

public class SaveItemCompletedEventArgs : AsyncCompletedEventArgs
{
	public SaveItemCompletedEventArgs(Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
	}
}
