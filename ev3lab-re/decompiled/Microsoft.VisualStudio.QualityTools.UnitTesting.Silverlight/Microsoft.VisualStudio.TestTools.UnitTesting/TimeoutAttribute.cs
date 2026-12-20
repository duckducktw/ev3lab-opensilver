using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class TimeoutAttribute : Attribute
{
	private int m_timeout;

	public int Timeout => m_timeout;

	public TimeoutAttribute(int timeout)
	{
		m_timeout = timeout;
	}
}
