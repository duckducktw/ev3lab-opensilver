using System;

namespace NationalInstruments.LabVIEW.DFIR;

public class SanityException : Exception
{
	public SanityException()
	{
	}

	public SanityException(string message)
		: base(message)
	{
	}

	public SanityException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
