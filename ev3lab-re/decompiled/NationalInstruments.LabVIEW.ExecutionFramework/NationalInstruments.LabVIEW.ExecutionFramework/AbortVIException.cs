using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class AbortVIException : Exception
{
	public AbortVIException()
	{
	}

	public AbortVIException(string message)
		: base(message)
	{
	}

	public AbortVIException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
