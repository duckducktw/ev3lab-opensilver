using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

public class AssertFailedException : UnitTestAssertException
{
	public AssertFailedException(string message)
		: base(message)
	{
	}

	public AssertFailedException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
