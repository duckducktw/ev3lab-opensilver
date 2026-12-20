using System;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public class InvalidParseException : InvalidOperationException
{
	public int Start { get; private set; }

	public int End { get; private set; }

	public InvalidParseException()
	{
	}

	public InvalidParseException(string message)
		: this(message, -1, -1)
	{
	}

	public InvalidParseException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public InvalidParseException(string message, int start, int end)
		: base(message)
	{
		Start = start;
		End = end;
	}

	public InvalidParseException(string message, int start, int end, Exception inner)
		: base(message, inner)
	{
		Start = start;
		End = end;
	}
}
