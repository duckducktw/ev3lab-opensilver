using System;

namespace Microsoft.Silverlight.Testing.Harness;

public class LogMessageWriter
{
	private LogMessageFactory _factory;

	private UnitTestHarness _testHarness;

	public LogMessageWriter(UnitTestHarness harness)
		: this(harness, new LogMessageFactory())
	{
	}

	public LogMessageWriter(UnitTestHarness harness, LogMessageFactory messageFactory)
	{
		if (harness == null)
		{
			throw new ArgumentNullException("harness");
		}
		if (messageFactory == null)
		{
			throw new ArgumentNullException("messageFactory");
		}
		_testHarness = harness;
		_factory = messageFactory;
	}

	public void Enqueue(LogMessage message)
	{
		_testHarness.QueueLogMessage(message);
	}

	protected LogMessage Create()
	{
		return _factory.Create();
	}

	protected LogMessage Create(LogMessageType messageType)
	{
		return _factory.Create(messageType);
	}

	protected LogMessage Create(LogMessageType messageType, string message)
	{
		LogMessage logMessage = Create(messageType);
		logMessage.Message = message;
		return logMessage;
	}

	protected static void Decorate(LogMessage message, object key, object value)
	{
		message.Decorators[key] = value;
	}

	protected static void DecorateException(LogMessage message, Exception exception)
	{
		Decorate(message, LogDecorator.ExceptionObject, exception);
	}

	protected static void DecorateNameProperty(LogMessage message, string name)
	{
		Decorate(message, LogDecorator.NameProperty, name);
	}

	protected static void DecorateTestStage(LogMessage message, TestStage stage)
	{
		Decorate(message, LogDecorator.TestStage, stage);
	}

	protected static void DecorateTestOutcome(LogMessage message, TestOutcome outcome)
	{
		Decorate(message, LogDecorator.TestOutcome, outcome);
	}

	protected static void DecorateTestGranularity(LogMessage message, TestGranularity granularity)
	{
		Decorate(message, LogDecorator.TestGranularity, granularity);
	}

	protected static void SetType(LogMessage message, LogMessageType type)
	{
		message.MessageType = type;
	}

	public void DebugWriteLine(string text)
	{
		Enqueue(Create(LogMessageType.Debug, text));
	}

	public void Information(string info)
	{
		Enqueue(Create(LogMessageType.Information, info));
	}

	public void TestInfrastructure(string text)
	{
		Enqueue(Create(LogMessageType.TestInfrastructure, text));
	}

	public void Environment(string text)
	{
		Enqueue(Create(LogMessageType.Environment, text));
	}

	public void TestExecution(string text)
	{
		Enqueue(Create(LogMessageType.TestExecution, text));
	}

	public void Error(string errorMessage, Exception exception)
	{
		LogMessage message = Create(LogMessageType.Error, errorMessage);
		DecorateException(message, exception);
		Enqueue(message);
	}

	public void Error(string errorMessage)
	{
		Enqueue(Create(LogMessageType.Error, errorMessage));
	}

	public void Warning(string warningMessage, Exception exception)
	{
		LogMessage message = Create(LogMessageType.Warning, warningMessage);
		DecorateException(message, exception);
		Enqueue(message);
	}

	public void Warning(string warningMessage)
	{
		Enqueue(Create(LogMessageType.Warning, warningMessage));
	}

	public void TestResult(string message, TestOutcome outcome)
	{
		LogMessage message2 = Create(LogMessageType.TestResult, message);
		DecorateTestOutcome(message2, outcome);
	}

	public void KnownIssue(string issue)
	{
		Enqueue(Create(LogMessageType.KnownIssue, issue));
	}

	public void GranularTestStage(string message, string name, TestGranularity granularity, TestStage stage)
	{
		LogMessage message2 = Create(LogMessageType.TestExecution, message);
		DecorateNameProperty(message2, name);
		DecorateTestGranularity(message2, granularity);
		DecorateTestStage(message2, stage);
		Enqueue(message2);
	}
}
