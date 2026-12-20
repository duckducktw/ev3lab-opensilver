using System;

namespace Exceptions;

public class CryptographicException : Exception
{
	public CryptographicException(string message)
		: base(message)
	{
	}

	public CryptographicException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
