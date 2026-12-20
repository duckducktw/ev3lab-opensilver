using System;
using System.ComponentModel;

namespace NationalInstruments.Web.StorageServices.Project;

public class SaveCompletedEventArgs : AsyncCompletedEventArgs
{
	public SaveCompletedEventArgs(Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
	}
}
