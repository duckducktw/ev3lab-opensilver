using System;

namespace NationalInstruments;

public class InvalidStateException : Exception
{
	public InvalidStateException()
	{
	}

	public InvalidStateException(string message)
		: base(message)
	{
		message.VerifyNothing();
	}

	public InvalidStateException(string message, Exception exception)
		: base(message, exception)
	{
		message.VerifyNothing();
		exception.VerifyNothing();
	}
}
