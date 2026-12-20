using System;
using System.IO;

namespace NationalInstruments.Web.StorageServices.Internal;

internal class ZipClientArgs : ClientArgs
{
	public Stream ZipStream { get; private set; }

	public ZipClientArgs(Stream zipStream)
		: base(StorageType.ZipStorage)
	{
		if (zipStream == null)
		{
			throw new ArgumentNullException("zipStream");
		}
		ZipStream = zipStream;
	}
}
