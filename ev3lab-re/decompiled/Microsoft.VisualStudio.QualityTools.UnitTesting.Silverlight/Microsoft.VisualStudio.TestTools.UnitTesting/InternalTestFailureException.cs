using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

public class InternalTestFailureException : UnitTestAssertException
{
	public InternalTestFailureException(string message)
		: base(message)
	{
	}

	public InternalTestFailureException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public InternalTestFailureException()
	{
	}
}
