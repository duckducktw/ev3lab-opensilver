using System;

namespace NationalInstruments.Web.NiDotComServices;

public class ServiceException : Exception
{
	public ErrorCode ErrorCode { get; private set; }

	public ServiceException()
	{
	}

	public ServiceException(string message)
		: base(message)
	{
	}

	public ServiceException(string message, ErrorCode errorCode)
		: base(message)
	{
		ErrorCode = errorCode;
	}

	public ServiceException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public ServiceException(string message, Exception innerException, ErrorCode errorCode)
		: base(message, innerException)
	{
		ErrorCode = errorCode;
	}
}
