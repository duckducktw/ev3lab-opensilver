using System;

namespace NationalInstruments.SourceModel.Modeling;

public class LockedElementException : Exception
{
	public LockedElementException()
	{
	}

	public LockedElementException(string message)
		: base(message)
	{
	}

	public LockedElementException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
