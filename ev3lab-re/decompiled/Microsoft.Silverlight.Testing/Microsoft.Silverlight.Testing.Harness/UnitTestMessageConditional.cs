using System;

namespace Microsoft.Silverlight.Testing.Harness;

public static class UnitTestMessageConditional
{
	public static bool IsUnitTestEndMessage(LogMessage message)
	{
		if (!IsUnitTestMessage(message))
		{
			return false;
		}
		if (message.HasDecorator(LogDecorator.TestStage))
		{
			TestStage testStage = (TestStage)message[LogDecorator.TestStage];
			return testStage == TestStage.Finishing;
		}
		return false;
	}

	public static Func<LogMessage, bool> IsUnitTestStartMessage(UnitTestLogDecorator decorator)
	{
		return (LogMessage message) =>
		{
			if (!IsUnitTestMessage(message))
			{
				return false;
			}
			if (!message.HasDecorator(decorator))
			{
				return false;
			}
			if (message.HasDecorator(LogDecorator.TestStage))
			{
				TestStage testStage = (TestStage)message[LogDecorator.TestStage];
				return testStage == TestStage.Starting;
			}
			return false;
		};
	}

	private static bool IsUnitTestMessage(LogMessage message)
	{
		return message.HasDecorator(UnitTestLogDecorator.IsUnitTestMessage);
	}

	public static bool HasUnitTestOutcome(LogMessage message)
	{
		if (!IsUnitTestMessage(message))
		{
			return false;
		}
		return message.HasDecorator(LogDecorator.TestOutcome);
	}

	public static bool IsIgnoreMessage(LogMessage message)
	{
		return message.HasDecorator(UnitTestLogDecorator.IgnoreMessage);
	}

	public static bool IsTestRunFilterMessage(LogMessage message)
	{
		return message.HasDecorator(UnitTestLogDecorator.TestRunFilter);
	}

	public static bool IsExceptionLogMessage(LogMessage message)
	{
		if (!IsUnitTestMessage(message))
		{
			return false;
		}
		return message.HasDecorator(UnitTestLogDecorator.ActualException);
	}

	public static bool IsIncorrectExceptionLogMessage(LogMessage message)
	{
		if (!IsUnitTestMessage(message))
		{
			return false;
		}
		return message.HasDecorator(UnitTestLogDecorator.IncorrectExceptionMessage);
	}

	public static bool IsKnownBug(LogMessage message)
	{
		return message.MessageType == LogMessageType.KnownIssue;
	}
}
