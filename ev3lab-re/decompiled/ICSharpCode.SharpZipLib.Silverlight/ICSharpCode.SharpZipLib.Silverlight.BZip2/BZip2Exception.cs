using System;

namespace ICSharpCode.SharpZipLib.Silverlight.BZip2;

public class BZip2Exception : SharpZipBaseException
{
	public BZip2Exception()
	{
	}

	public BZip2Exception(string message)
		: base(message)
	{
	}

	public BZip2Exception(string message, Exception exception)
		: base(message, exception)
	{
	}
}
