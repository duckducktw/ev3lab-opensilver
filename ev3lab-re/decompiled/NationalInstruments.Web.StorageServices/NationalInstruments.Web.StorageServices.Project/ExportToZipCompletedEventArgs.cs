using System;
using System.ComponentModel;

namespace NationalInstruments.Web.StorageServices.Project;

public class ExportToZipCompletedEventArgs : AsyncCompletedEventArgs
{
	private byte[] _zip;

	public ExportToZipCompletedEventArgs(byte[] zip, Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
		_zip = zip;
	}

	public byte[] GetZip()
	{
		return _zip;
	}
}
