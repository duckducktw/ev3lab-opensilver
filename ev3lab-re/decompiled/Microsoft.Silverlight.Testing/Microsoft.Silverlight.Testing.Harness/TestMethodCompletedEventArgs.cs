namespace Microsoft.Silverlight.Testing.Harness;

public class TestMethodCompletedEventArgs : UnitTestHarnessEventArgs
{
	public ScenarioResult Result { get; private set; }

	public TestMethodCompletedEventArgs(ScenarioResult result)
		: this(result, result.TestClass.Assembly.TestHarness)
	{
	}

	public TestMethodCompletedEventArgs(ScenarioResult result, UnitTestHarness harness)
		: base(harness)
	{
		Result = result;
	}
}
