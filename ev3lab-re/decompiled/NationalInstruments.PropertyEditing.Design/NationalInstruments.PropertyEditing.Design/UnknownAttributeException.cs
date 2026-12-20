using System;

namespace NationalInstruments.PropertyEditing.Design;

public class UnknownAttributeException : Exception
{
	public UnknownAttributeException()
	{
	}

	public UnknownAttributeException(string message)
		: base(message)
	{
	}

	public UnknownAttributeException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
