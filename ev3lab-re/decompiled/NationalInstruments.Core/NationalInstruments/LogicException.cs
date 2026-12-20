using System;

namespace NationalInstruments;

public class LogicException : Exception
{
	public LogicException()
	{
	}

	public LogicException(string message)
		: base(message)
	{
	}

	public LogicException(string message, Exception exception)
		: base(message, exception)
	{
	}

	public static void ThrowLogicException(string message)
	{
		throw new LogicException(message);
	}

	public static void Assert(bool assertion)
	{
		if (!assertion)
		{
			throw new LogicException(string.Empty);
		}
	}

	public static void Assert(bool assertion, string message)
	{
		if (!assertion)
		{
			ThrowLogicException(message);
		}
	}
}
