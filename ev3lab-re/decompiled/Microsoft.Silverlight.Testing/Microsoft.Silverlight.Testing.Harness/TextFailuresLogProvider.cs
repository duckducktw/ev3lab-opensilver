using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Microsoft.Silverlight.Testing.Harness;

public class TextFailuresLogProvider : LogProvider
{
	private List<ScenarioResult> _failures;

	public TextFailuresLogProvider()
	{
		_failures = new List<ScenarioResult>();
		RegisterLogHandlers();
	}

	public string GetFailuresLog()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_failures.Count.ToString(CultureInfo.InvariantCulture));
		stringBuilder.AppendLine(" non-passing results:");
		stringBuilder.AppendLine();
		foreach (ScenarioResult failure in _failures)
		{
			stringBuilder.AppendLine(failure.ToString());
		}
		return stringBuilder.ToString();
	}

	private void RegisterLogHandlers()
	{
		RegisterConditionalHandler(UnitTestMessageConditional.HasUnitTestOutcome, ProcessResult);
	}

	private void ProcessResult(LogMessage logMessage)
	{
		if (logMessage.HasDecorator(UnitTestLogDecorator.TestMethodMetadata))
		{
			ScenarioResult scenarioResult = (ScenarioResult)logMessage[UnitTestLogDecorator.ScenarioResult];
			if (scenarioResult.Result != TestOutcome.Passed)
			{
				_failures.Add(scenarioResult);
			}
		}
	}
}
