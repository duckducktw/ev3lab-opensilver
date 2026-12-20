using System;

namespace NationalInstruments.Core;

public class InlineConverterException : InvalidOperationException
{
	public InlineConverterException()
	{
	}

	public InlineConverterException(string message)
		: base(message)
	{
	}

	public InlineConverterException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
