using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

public class AssertInconclusiveException : UnitTestAssertException
{
	public AssertInconclusiveException(string message)
		: base(message)
	{
	}

	public AssertInconclusiveException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public AssertInconclusiveException()
	{
	}
}
