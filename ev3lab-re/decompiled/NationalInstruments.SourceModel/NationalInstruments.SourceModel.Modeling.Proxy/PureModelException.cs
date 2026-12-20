using System;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class PureModelException : Exception
{
	public PureModelException()
	{
	}

	public PureModelException(string message)
		: base(message)
	{
	}

	public PureModelException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
