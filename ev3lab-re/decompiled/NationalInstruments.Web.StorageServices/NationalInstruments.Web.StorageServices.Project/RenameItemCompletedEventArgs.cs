using System;
using System.ComponentModel;

namespace NationalInstruments.Web.StorageServices.Project;

public class RenameItemCompletedEventArgs : AsyncCompletedEventArgs
{
	public RenameItemCompletedEventArgs(Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
	}
}
