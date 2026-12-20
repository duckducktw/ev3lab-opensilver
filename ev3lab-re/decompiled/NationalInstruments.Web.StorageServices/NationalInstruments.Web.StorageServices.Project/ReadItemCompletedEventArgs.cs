using System;
using System.IO;

namespace NationalInstruments.Web.StorageServices.Project;

public class ReadItemCompletedEventArgs : AsyncStreamCompletedEventArgs
{
	public ReadItemCompletedEventArgs(Stream stream, Exception error, bool canceled, object userState)
		: base(stream, error, canceled, userState)
	{
	}
}
