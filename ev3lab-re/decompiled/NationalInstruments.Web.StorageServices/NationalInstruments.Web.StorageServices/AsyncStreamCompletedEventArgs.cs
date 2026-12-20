using System;
using System.ComponentModel;
using System.IO;

namespace NationalInstruments.Web.StorageServices;

public abstract class AsyncStreamCompletedEventArgs : AsyncCompletedEventArgs
{
	private Stream _stream;

	public Stream Stream
	{
		get
		{
			RaiseExceptionIfNecessary();
			return _stream;
		}
	}

	protected AsyncStreamCompletedEventArgs(Stream stream, Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
		_stream = stream;
	}
}
