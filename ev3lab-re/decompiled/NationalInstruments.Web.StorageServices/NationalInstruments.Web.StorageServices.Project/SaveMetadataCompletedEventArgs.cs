using System;
using System.ComponentModel;

namespace NationalInstruments.Web.StorageServices.Project;

public class SaveMetadataCompletedEventArgs : AsyncCompletedEventArgs
{
	public SaveMetadataCompletedEventArgs(Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
	}
}
