using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class ExpectedExceptionAttribute : Attribute
{
	private Type m_exceptionType;

	private string m_message;

	public Type ExceptionType => m_exceptionType;

	public string Message => m_message;

	public ExpectedExceptionAttribute(Type exceptionType)
		: this(exceptionType, string.Empty)
	{
	}

	public ExpectedExceptionAttribute(Type exceptionType, string message)
	{
		m_exceptionType = exceptionType;
		m_message = message;
	}
}
