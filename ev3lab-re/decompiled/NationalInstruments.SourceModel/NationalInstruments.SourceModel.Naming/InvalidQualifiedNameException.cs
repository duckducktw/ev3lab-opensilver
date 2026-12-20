using System;

namespace NationalInstruments.SourceModel.Naming;

public class InvalidQualifiedNameException : Exception
{
	public InvalidQualifiedNameException()
	{
	}

	public InvalidQualifiedNameException(string message)
		: base(message)
	{
	}

	public InvalidQualifiedNameException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
