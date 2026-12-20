using System;
using System.ComponentModel;

namespace NationalInstruments.Web.StorageServices.Project;

public class CopyToCompletedEventArgs : AsyncCompletedEventArgs
{
	public CopyToCompletedEventArgs(Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
	}
}
