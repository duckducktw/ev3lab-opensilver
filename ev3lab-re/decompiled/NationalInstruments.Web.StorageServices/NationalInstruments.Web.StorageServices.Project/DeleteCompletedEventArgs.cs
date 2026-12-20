using System;
using System.ComponentModel;

namespace NationalInstruments.Web.StorageServices.Project;

public class DeleteCompletedEventArgs : AsyncCompletedEventArgs
{
	public DeleteCompletedEventArgs(Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
	}
}
