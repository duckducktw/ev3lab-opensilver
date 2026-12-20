namespace NationalInstruments.Core.Logging;

public static class DefaultLoggingConfiguration
{
	public static void Setup()
	{
		if (!((Log)Log.Global).HasEventListeners)
		{
			Log.Global.LineAppended += DefaultLineAppended;
			Log.Global.AssertionFailed += DefaultAssertionFailed;
			Log.Global.ErrorReported += DefaultErrorReported;
		}
	}

	public static void Cleanup()
	{
	}

	public static void DefaultLineAppended(object sender, LineAppendedEventArgs e)
	{
	}

	public static void DefaultAssertionFailed(object sender, AssertionFailedEventArgs e)
	{
	}

	public static void DefaultErrorReported(object sender, ErrorReportedEventArgs e)
	{
	}
}
