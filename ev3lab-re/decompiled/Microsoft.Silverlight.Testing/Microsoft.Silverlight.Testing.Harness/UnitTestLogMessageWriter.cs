using System;
using System.Globalization;
using Microsoft.Silverlight.Testing.Properties;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class UnitTestLogMessageWriter : LogMessageWriter
{
	public UnitTestLogMessageWriter(UnitTestHarness harness)
		: base(harness)
	{
	}

	private static void MarkUnitTestMessage(LogMessage message)
	{
		message[UnitTestLogDecorator.IsUnitTestMessage] = true;
	}

	public void IncorrectException(Type expectedExceptionType, Type actualExceptionType, ITestClass test, ITestMethod method)
	{
		string message = string.Format(CultureInfo.CurrentCulture, UnitTestMessage.LogIncorrectExceptionType, new object[2] { actualExceptionType.Name, expectedExceptionType.Name });
		LogMessage logMessage = Create(LogMessageType.Error, message);
		MarkUnitTestMessage(logMessage);
		LogMessageWriter.DecorateTestGranularity(logMessage, TestGranularity.TestScenario);
		logMessage[UnitTestLogDecorator.IncorrectExceptionMessage] = true;
		logMessage[UnitTestLogDecorator.ExpectedExceptionType] = expectedExceptionType;
		logMessage[UnitTestLogDecorator.ActualExceptionType] = actualExceptionType;
		logMessage[UnitTestLogDecorator.TestClassMetadata] = test;
		logMessage[UnitTestLogDecorator.TestMethodMetadata] = method;
		Enqueue(logMessage);
	}

	public void NoExceptionWhenExpected(Type expectedExceptionType, ITestClass test, ITestMethod method)
	{
		string message = string.Format(CultureInfo.CurrentCulture, UnitTestMessage.LogNoException, new object[1] { expectedExceptionType.ToString() });
		LogMessage logMessage = Create(LogMessageType.Error, message);
		MarkUnitTestMessage(logMessage);
		LogMessageWriter.DecorateTestGranularity(logMessage, TestGranularity.TestScenario);
		logMessage[UnitTestLogDecorator.IncorrectExceptionMessage] = true;
		logMessage[UnitTestLogDecorator.ExpectedExceptionType] = expectedExceptionType;
		logMessage[UnitTestLogDecorator.TestClassMetadata] = test;
		logMessage[UnitTestLogDecorator.TestMethodMetadata] = method;
		Enqueue(logMessage);
	}

	public void LogException(Exception exception, ITestClass test, ITestMethod method)
	{
		string message = string.Format(CultureInfo.CurrentCulture, UnitTestMessage.LogException, new object[2]
		{
			exception.GetType().ToString(),
			exception.Message
		});
		LogMessage logMessage = Create(LogMessageType.Error, message);
		MarkUnitTestMessage(logMessage);
		LogMessageWriter.DecorateTestGranularity(logMessage, TestGranularity.TestScenario);
		logMessage[UnitTestLogDecorator.ActualException] = exception;
		logMessage[UnitTestLogDecorator.TestClassMetadata] = test;
		logMessage[UnitTestLogDecorator.TestMethodMetadata] = method;
		Enqueue(logMessage);
	}

	public void Ignore(TestGranularity granularity, string name)
	{
		string message = string.Format(CultureInfo.CurrentCulture, UnitTestMessage.LogIgnore, new object[1] { name });
		LogMessage logMessage = Create(LogMessageType.TestExecution, message);
		MarkUnitTestMessage(logMessage);
		LogMessageWriter.DecorateNameProperty(logMessage, name);
		LogMessageWriter.DecorateTestGranularity(logMessage, granularity);
		logMessage[UnitTestLogDecorator.IgnoreMessage] = true;
		Enqueue(logMessage);
	}

	public void TestRunFilterSelected(TestRunFilter filter)
	{
		string testRunName = filter.TestRunName;
		LogMessage logMessage = Create(LogMessageType.TestInfrastructure, testRunName);
		MarkUnitTestMessage(logMessage);
		logMessage[UnitTestLogDecorator.TestRunFilter] = filter;
		Enqueue(logMessage);
	}

	public void GranularAssemblyTestStage(IAssembly assembly, TestGranularity granularity, TestStage stage)
	{
		string message = granularity.ToString() + assembly.Name + " " + stage.ToString().ToLower(CultureInfo.InvariantCulture);
		string name = assembly.Name;
		LogMessage logMessage = Create(LogMessageType.TestExecution, message);
		MarkUnitTestMessage(logMessage);
		LogMessageWriter.DecorateNameProperty(logMessage, name);
		LogMessageWriter.DecorateTestGranularity(logMessage, granularity);
		logMessage[UnitTestLogDecorator.TestAssemblyMetadata] = assembly;
		LogMessageWriter.DecorateTestStage(logMessage, stage);
		Enqueue(logMessage);
	}

	public void TestClassStage(ITestClass test, TestStage stage)
	{
		TestGranularity granularity = TestGranularity.Test;
		LogMessage logMessage = Create(LogMessageType.TestExecution, test.Name);
		MarkUnitTestMessage(logMessage);
		LogMessageWriter.DecorateNameProperty(logMessage, test.Name);
		LogMessageWriter.DecorateTestGranularity(logMessage, granularity);
		logMessage[UnitTestLogDecorator.TestClassMetadata] = test;
		LogMessageWriter.DecorateTestStage(logMessage, stage);
		Enqueue(logMessage);
	}

	public void TestResult(ScenarioResult result)
	{
		TestOutcome result2 = result.Result;
		string message = result.TestClass.Name + "." + result.TestMethod.Name;
		LogMessage logMessage = Create(LogMessageType.TestResult, message);
		MarkUnitTestMessage(logMessage);
		LogMessageWriter.DecorateNameProperty(logMessage, result.TestMethod.Name);
		LogMessageWriter.DecorateTestGranularity(logMessage, TestGranularity.TestScenario);
		logMessage[UnitTestLogDecorator.ScenarioResult] = result;
		logMessage[UnitTestLogDecorator.TestMethodMetadata] = result.TestMethod;
		logMessage[UnitTestLogDecorator.TestClassMetadata] = result.TestClass;
		LogMessageWriter.DecorateTestOutcome(logMessage, result2);
		Enqueue(logMessage);
	}

	public void TestMethodStage(ITestMethod method, TestStage stage)
	{
		TestGranularity granularity = TestGranularity.TestScenario;
		LogMessage logMessage = Create(LogMessageType.TestExecution, method.Name);
		MarkUnitTestMessage(logMessage);
		LogMessageWriter.DecorateNameProperty(logMessage, method.Name);
		LogMessageWriter.DecorateTestGranularity(logMessage, granularity);
		logMessage[UnitTestLogDecorator.TestMethodMetadata] = method;
		LogMessageWriter.DecorateTestStage(logMessage, stage);
		Enqueue(logMessage);
	}

	public void UnitTestHarnessStage(UnitTestHarness harness, string name, TestStage stage)
	{
		LogMessage logMessage = Create(LogMessageType.TestExecution, name);
		MarkUnitTestMessage(logMessage);
		LogMessageWriter.DecorateNameProperty(logMessage, name);
		LogMessageWriter.DecorateTestGranularity(logMessage, TestGranularity.Harness);
		logMessage[UnitTestLogDecorator.UnitTestHarness] = harness;
		LogMessageWriter.DecorateTestStage(logMessage, stage);
		Enqueue(logMessage);
	}
}
