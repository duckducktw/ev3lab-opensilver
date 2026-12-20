using System;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

public class InvalidTokenException : InvalidOperationException
{
	public int Start { get; private set; }

	public int End { get; private set; }

	public InvalidTokenException()
	{
	}

	public InvalidTokenException(string message)
		: this(message, -1, -1)
	{
	}

	public InvalidTokenException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public InvalidTokenException(string message, int start, int end)
		: base(message)
	{
		Start = start;
		End = end;
	}

	public InvalidTokenException(string message, int start, int end, Exception inner)
		: base(message, inner)
	{
		Start = start;
		End = end;
	}
}
