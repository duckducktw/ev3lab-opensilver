namespace Microsoft.Silverlight.Testing.Harness;

public class TestHarnessState
{
	public int Failures { get; protected set; }

	public int TotalScenarios { get; protected set; }

	public bool Failed => Failures > 0;

	public void IncrementFailures()
	{
		Failures++;
	}

	public void IncrementTotalScenarios()
	{
		TotalScenarios++;
	}
}
