using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata.VisualStudio;

public class ExpectedException : IExpectedException
{
	private ExpectedExceptionAttribute _exp;

	public Type ExceptionType => _exp.ExceptionType;

	public string Message => _exp.Message;

	private ExpectedException()
	{
	}

	public ExpectedException(ExpectedExceptionAttribute expectedExceptionAttribute)
	{
		_exp = expectedExceptionAttribute;
		if (_exp == null)
		{
			throw new ArgumentNullException("expectedExceptionAttribute");
		}
	}
}
