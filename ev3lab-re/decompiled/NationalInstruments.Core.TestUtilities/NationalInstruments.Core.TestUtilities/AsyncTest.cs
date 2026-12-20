using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using Microsoft.Silverlight.Testing;
using Microsoft.Silverlight.Testing.Harness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NationalInstruments.Core.Logging;
using NationalInstruments.Core.Logging.Appenders;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.Core.TestUtilities;

public class AsyncTest : SilverlightTest
{
	private IDisposable _trackPerformanceCounters;

	private List<string> _finalRecordedFailures;

	private List<LoggingEventArgs> _failingLoggingEvents;

	private List<LoggingEventArgs> _whiteListedLoggingEvents;

	private readonly List<WeakReference> _weakReferences = new List<WeakReference>();

	public ILog TestLog { get; private set; }

	public StringAppender TestContextAppender { get; private set; }

	public ReadOnlyCollection<string> FinalRecordedFailures => _finalRecordedFailures.AsReadOnly();

	public ReadOnlyCollection<LoggingEventArgs> FailingLoggingEvents
	{
		get
		{
			lock (_failingLoggingEvents)
			{
				return _failingLoggingEvents.AsReadOnly();
			}
		}
	}

	public ReadOnlyCollection<LoggingEventArgs> WhiteListedLoggingEvents
	{
		get
		{
			lock (_whiteListedLoggingEvents)
			{
				return _whiteListedLoggingEvents.AsReadOnly();
			}
		}
	}

	public bool RedirectFinalRecordedFailuresToResult { get; set; }

	public TestContext TestContext { get; set; }

	public bool ReportLeaks { get; set; }

	public bool DebugLeaks { get; set; }

	protected WorkItem StartupAction { get; private set; }

	public object Result { get; set; }

	public AsyncTest()
	{
		PlatformDirectory.DisableDirectorySupport = true;
	}

	public IDisposable ExpectWriteLines(ILog log, Func<LineAppendedEventArgs, bool> filter, int expectedMatches, string failureMessage)
	{
		if (expectedMatches < 0)
		{
			throw new ArgumentOutOfRangeException("expectedMatches");
		}
		ExpectWriteLinesAppender appender = new ExpectWriteLinesAppender(filter, expectedMatches, failureMessage, _finalRecordedFailures, _whiteListedLoggingEvents);
		return log.UseAppender(appender);
	}

	public IDisposable ExpectOneOrMoreWriteLines(ILog log, Func<LineAppendedEventArgs, bool> filter, string failureMessage)
	{
		ExpectWriteLinesAppender appender = new ExpectWriteLinesAppender(filter, -1, failureMessage, _finalRecordedFailures, _whiteListedLoggingEvents);
		return log.UseAppender(appender);
	}

	private void StartTestLog()
	{
		bool flag = CleanTestLog();
		Result = null;
		RedirectFinalRecordedFailuresToResult = false;
		_finalRecordedFailures = new List<string>();
		_failingLoggingEvents = new List<LoggingEventArgs>();
		_whiteListedLoggingEvents = new List<LoggingEventArgs>();
		Func<LoggingEventArgs, string> formatter = null;
		if (GetType().GetMethod(TestContext.TestName).GetCustomAttributes(typeof(AutomatedGridTestAttribute), inherit: true).FirstOrDefault() is AutomatedGridTestAttribute automatedGridTestAttribute)
		{
			switch (automatedGridTestAttribute.Version)
			{
			case 1:
				formatter = (LoggingEventArgs e) => e.Message.StartsWith(LogExtensions.MeasurementLinePrefix) ? string.Format("BEGIN DATA{0}    {1}{0}END DATA", Environment.NewLine, e.Message.Substring(LogExtensions.MeasurementLinePrefix.Length)) : e.FullMessage;
				break;
			case 2:
				formatter = (LoggingEventArgs e) => e.FullMessage;
				break;
			default:
				Assert.Fail("Invalid AutomatedGridTestAttribute version: " + automatedGridTestAttribute.Version);
				break;
			}
		}
		else
		{
			formatter = (LoggingEventArgs e) => e.FullMessage;
		}
		Log.Reset(withDefaultLoggingBehavior: false);
		Log.Global.LineAppended += TestBase.TraceWrite;
		Log.Global.AssertionFailed += AddFailingLoggingEvent;
		Log.Global.ErrorReported += AddFailingLoggingEvent;
		TestContextAppender = new StringAppender
		{
			Formatter = formatter
		};
		TestLog = Log.Global.AddChildLog("Test");
		TestLog.LineAppended += TestContextAppender.LineAppended;
		if (!flag)
		{
			TestLog.WriteLine("AsyncTest was not cleaned up correctly from the previous test! This test might behave in unexpected ways...");
		}
		if (TestEnvironment.MemoryProfilingEnabled)
		{
			MemoryProfiler.Initialize();
		}
		if (TestEnvironment.PerformanceCountersEnabled)
		{
			PerformanceCounters.Initialize();
		}
		_trackPerformanceCounters = TestLog.MeasurePerformanceCounters(performGarbageCollection: true, "Overall", new object[0]);
	}

	private void EndTestLog()
	{
		if (CleanTestLog())
		{
			string text = TestContextAppender.ToString();
			if (Application.Current.IsRunningOutOfBrowser)
			{
				MyDocumentsLogger.WriteLog(text);
				PropertyInfo property = ((object)Application.Current).GetType().GetProperty("Port");
				if ((object)property != null)
				{
					int num = (int)property.GetValue(Application.Current, null);
					if (num != 0)
					{
						SocketLogger.SendLog(num, text);
					}
				}
			}
			else
			{
				TestContext.WriteLine(text, new object[0]);
			}
		}
		if (_finalRecordedFailures == null)
		{
			return;
		}
		IEnumerable<string> collection = from entry in _failingLoggingEvents.Except(_whiteListedLoggingEvents)
			select "Error  ->  " + entry.ToString();
		_finalRecordedFailures.AddRange(collection);
		if (_finalRecordedFailures.Any())
		{
			string arg = string.Join(Environment.NewLine, _finalRecordedFailures);
			string text2 = $"Failures were recorded during this test:{Environment.NewLine}{arg}";
			if (RedirectFinalRecordedFailuresToResult)
			{
				Result = text2;
			}
			else
			{
				Assert.Fail(text2);
			}
		}
		_finalRecordedFailures = null;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Scope = "sender", Justification = "It's really not used.")]
	private void AddFailingLoggingEvent(object sender, LoggingEventArgs e)
	{
		lock (_failingLoggingEvents)
		{
			_failingLoggingEvents.Add(e);
		}
	}

	private bool CleanTestLog()
	{
		if (_trackPerformanceCounters != null)
		{
			_trackPerformanceCounters.Dispose();
			_trackPerformanceCounters = null;
		}
		if (TestEnvironment.PerformanceCountersEnabled)
		{
			PerformanceCounters.Cleanup();
		}
		if (TestEnvironment.MemoryProfilingEnabled)
		{
			MemoryProfiler.Cleanup();
		}
		if (ReportLeaks)
		{
			CheckForMemoryLeaks();
		}
		_weakReferences.Clear();
		bool result = false;
		if (TestLog != null)
		{
			result = true;
			TestLog = null;
		}
		return result;
	}

	[TestInitialize]
	public void MyTestInitialize()
	{
		OnTestInitialize();
	}

	protected virtual void OnTestInitialize()
	{
		StartupAction = null;
	}

	[TestCleanup]
	public void MyTestCleanup()
	{
		OnTestCleanup();
	}

	protected virtual void OnTestCleanup()
	{
	}

	public override void TestComplete()
	{
		EndTestLog();
		GC.Collect();
		GC.WaitForPendingFinalizers();
		base.TestComplete();
	}

	public void RecordAssert(bool condition, string message)
	{
		TestLog.Assert(condition, message);
	}

	public void RecordFailure(string message)
	{
		TestLog.AssertFail(message);
	}

	public void RecordException(Exception exception, string message)
	{
		if (exception != null)
		{
			TestLog.ReportError(exception, message);
		}
	}

	public void AddLeakCheck(object reference)
	{
		_weakReferences.Add(new WeakReference(reference));
	}

	public void AddLeakChecks(IEnumerable references)
	{
		foreach (object reference in references)
		{
			AddLeakCheck(reference);
		}
	}

	[SuppressMessage("Microsoft.Reliability", "CA2001:AvoidCallingProblematicMethods", MessageId = "System.GC.Collect", Justification = "This is a diagnostic method")]
	private void CheckForMemoryLeaks()
	{
		GC.Collect();
		GC.WaitForPendingFinalizers();
		List<WeakReference> source = _weakReferences.Where((WeakReference reference) => reference.IsAlive).ToList();
		if (source.Any())
		{
			if (DebugLeaks)
			{
				Thread.Sleep(30000);
			}
			string arg = string.Join(Environment.NewLine, source.Select((WeakReference obj) => GetDebugString(obj.Target)));
			string message = $"Leaked {Enumerable.Count(source)} objects:{Environment.NewLine}{arg}";
			TestLog.ReportError(message);
		}
	}

	protected virtual string GetDebugString(object value)
	{
		return value.ToString();
	}

	public virtual void EnqueueEnumerable(Func<IEnumerable<int>> seriesOfSteps)
	{
		EnqueueWorkItem(new EnumerableWorkItem(seriesOfSteps));
	}

	public virtual void TestReadyToStart()
	{
		EnqueueWorkItem(StartupAction);
	}

	protected void InitializeCallback()
	{
		Console.WriteLine("[Test: " + TestContext.TestName + "] ");
		StartTestLog();
	}

	public void BeginTest(Action startupAction)
	{
		BeginTest(new CallbackWorkItem(startupAction));
	}

	public void BeginTest(WorkItem startupAction)
	{
		Assert.IsNull(StartupAction, "BeginTest must only be called once per test.");
		EnqueueCallback(InitializeCallback);
		StartupAction = startupAction;
		EnqueueCallback(TestReadyToStart);
		if (DebugLeaks)
		{
			Run();
		}
		else
		{
			UITestStartHelper.StartTest(this, Run);
		}
	}

	protected virtual void Run()
	{
		TestBase.SetupTestEnvironment();
	}

	public IEnumerable<int> Yield(TimeSpan yieldTime)
	{
		DateTime start = DateTime.UtcNow;
		do
		{
			yield return 1;
		}
		while (DateTime.UtcNow.Subtract(start).CompareTo(yieldTime) < 0);
	}

	public IEnumerable<int> Yield(int msToYield)
	{
		foreach (int item in Yield(new TimeSpan(0, 0, 0, 0, msToYield)))
		{
			_ = item;
			yield return 1;
		}
	}

	public IEnumerable<int> YieldUntil(Func<bool> waitTillTrue, string failureMessage)
	{
		foreach (int item in YieldUntil(waitTillTrue, 5000, failureMessage))
		{
			_ = item;
			yield return 1;
		}
	}

	public IEnumerable<int> YieldUntil(Func<bool> waitTillTrue, int msToYield, string failureMessage)
	{
		DateTime finish = DateTime.UtcNow.Add(new TimeSpan(0, 0, 0, 0, msToYield));
		while (!waitTillTrue())
		{
			yield return 1;
			if (DateTime.UtcNow.CompareTo(finish) >= 0)
			{
				Assert.Fail(failureMessage);
				break;
			}
		}
	}
}
