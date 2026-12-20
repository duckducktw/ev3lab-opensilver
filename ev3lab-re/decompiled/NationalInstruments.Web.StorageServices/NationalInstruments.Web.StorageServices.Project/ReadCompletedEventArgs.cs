using System;
using System.IO;

namespace NationalInstruments.Web.StorageServices.Project;

public class ReadCompletedEventArgs : AsyncStreamCompletedEventArgs
{
	public ReadCompletedEventArgs(Stream stream, Exception error, bool canceled, object userState)
		: base(stream, error, canceled, userState)
	{
	}
}
