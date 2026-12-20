using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

public abstract class UnitTestAssertException : Exception
{
	private string m_message;

	public override string Message
	{
		get
		{
			if (m_message != null)
			{
				return m_message.ToString();
			}
			return base.Message;
		}
	}

	protected UnitTestAssertException()
	{
	}

	internal UnitTestAssertException(string message, Exception inner)
		: base(message, inner)
	{
		m_message = message;
	}

	protected UnitTestAssertException(string msg)
		: base(msg)
	{
	}
}
