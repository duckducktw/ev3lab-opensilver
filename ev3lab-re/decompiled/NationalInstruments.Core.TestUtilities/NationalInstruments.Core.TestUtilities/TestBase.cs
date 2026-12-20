using Microsoft.VisualStudio.TestTools.UnitTesting;
using NationalInstruments.Core.Logging;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.Core.TestUtilities;

[TestClass]
public class TestBase
{
	protected internal bool TestForceFailure;

	private LoggingEventArgs _failure;

	public TestContext TestContext { get; set; }

	public bool LoggedAssertsAndErrorsFail { get; set; }

	public ILog TestLog { get; private set; }

	public TestBase()
	{
		LoggedAssertsAndErrorsFail = true;
		SetupTestEnvironment();
	}

	internal static void SetupTestEnvironment()
	{
		PlatformDirectory.DisableDirectorySupport = true;
		NIMessageBox.Mode = NIMessageBoxModes.Assert;
		UIPosition.AssertOnFallingBackToMousePosition = true;
		DebugSupport.FailTestIfInternalErrorReported = true;
		PlatformClipboard.InternalOnly = true;
		PreferencesHelper.InMemoryOnly = true;
		PreferencesHelper.ClearInMemoryPreferences();
	}

	[TestInitialize]
	public void MyTestInitialize()
	{
		StartTestLog();
		OnTestInitialize();
	}

	[TestCleanup]
	public void MyTestCleanup()
	{
		OnTestCleanup();
		EndTestLog();
	}

	protected virtual void OnTestInitialize()
	{
	}

	protected virtual void OnTestCleanup()
	{
	}

	private void StartTestLog()
	{
		_failure = null;
		Log.Reset(withDefaultLoggingBehavior: false);
		Log.Global.LineAppended += TraceWrite;
		if (LoggedAssertsAndErrorsFail)
		{
			Log.Global.AssertionFailed += FailTest;
			Log.Global.ErrorReported += FailTest;
		}
		TestLog = Log.Global.AddChildLog("Test");
		TestLog.LineAppended += TestContextWrite;
	}

	private void EndTestLog()
	{
		if (TestContext.CurrentTestOutcome == UnitTestOutcome.Passed && _failure != null)
		{
			if (TestForceFailure)
			{
				TestContext.WriteLine("Force fail worked!", new object[0]);
			}
			else
			{
				Assert.Fail("The test reported a failure but the AssertFailedException was unexpectedly caught. Latest Failure: " + _failure);
			}
		}
		else if (TestForceFailure)
		{
			Assert.Fail("Did not force fail the test as expected.");
		}
	}

	private void FailTest(object source, LoggingEventArgs e)
	{
		_failure = e;
		Assert.Fail(e.FullMessage);
	}

	internal static void TraceWrite(object source, LoggingEventArgs e)
	{
	}

	private void TestContextWrite(object source, LoggingEventArgs e)
	{
		TestContext.WriteLine(e.ToString(), new object[0]);
	}
}
