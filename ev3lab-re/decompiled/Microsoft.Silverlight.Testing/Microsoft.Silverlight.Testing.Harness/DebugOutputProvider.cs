using System;

namespace Microsoft.Silverlight.Testing.Harness;

public class DebugOutputProvider : LogProvider
{
	public bool ShowAllFailures { get; set; }

	public bool ShowEverything { get; set; }

	public override void Process(LogMessage logMessage)
	{
		if (logMessage == null)
		{
			throw new ArgumentNullException("logMessage");
		}
		if (logMessage.MessageType != LogMessageType.Debug && !ShowEverything)
		{
			if (!ShowAllFailures)
			{
				return;
			}
			if (logMessage.HasDecorator(LogDecorator.TestOutcome))
			{
				TestOutcome testOutcome = (TestOutcome)logMessage[LogDecorator.TestOutcome];
				if (testOutcome == TestOutcome.Passed)
				{
					return;
				}
			}
		}
		if (logMessage.HasDecorator(LogDecorator.TestStage))
		{
			_ = (TestStage)logMessage[LogDecorator.TestStage];
			_ = 2;
		}
	}
}
