using System;
using System.Text;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class ScenarioResult
{
	public DateTime Started { get; set; }

	public DateTime Finished { get; set; }

	public ITestMethod TestMethod { get; private set; }

	public ITestClass TestClass { get; private set; }

	public TestOutcome Result { get; set; }

	public Exception Exception { get; private set; }

	public ScenarioResult(ITestMethod method, ITestClass testClass, TestOutcome result, Exception exception)
	{
		TestClass = testClass;
		TestMethod = method;
		Exception = exception;
		Result = result;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Started: " + Started);
		stringBuilder.AppendLine("Finished: " + Finished);
		stringBuilder.AppendLine("Duration: " + Finished.Subtract(Started));
		stringBuilder.AppendLine("TestMethod: " + TestMethod.ToString());
		stringBuilder.AppendLine("TestClass: " + TestClass.ToString());
		stringBuilder.AppendLine("Result: " + Result);
		if (Exception != null)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("Exception:");
			stringBuilder.AppendLine(Exception.Message);
			stringBuilder.AppendLine(Exception.StackTrace);
		}
		return stringBuilder.ToString();
	}
}
