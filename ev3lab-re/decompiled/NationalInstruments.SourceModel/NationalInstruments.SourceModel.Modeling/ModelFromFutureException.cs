using System;

namespace NationalInstruments.SourceModel.Modeling;

public class ModelFromFutureException : ModelParserException
{
	public ModelFromFutureException()
	{
	}

	public ModelFromFutureException(string message)
		: base(message)
	{
	}

	public ModelFromFutureException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
