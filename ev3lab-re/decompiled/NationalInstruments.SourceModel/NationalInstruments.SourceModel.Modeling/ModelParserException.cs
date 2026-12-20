using System;

namespace NationalInstruments.SourceModel.Modeling;

public class ModelParserException : Exception
{
	public ModelParserException()
	{
	}

	public ModelParserException(string message)
		: base(message)
	{
	}

	public ModelParserException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
