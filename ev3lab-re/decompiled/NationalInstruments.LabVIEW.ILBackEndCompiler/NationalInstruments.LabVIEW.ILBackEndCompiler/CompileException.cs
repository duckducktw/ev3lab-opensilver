using System;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

public class CompileException : Exception
{
	public CompileException()
		: base("Unexpected Parse Error")
	{
	}

	public CompileException(string message)
		: base(message)
	{
	}

	public CompileException(string message, Exception exception)
		: base(message, exception)
	{
	}
}
