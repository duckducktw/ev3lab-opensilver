using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Silverlight.Testing.Service;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Harness;

public class VisualStudioLogProvider : LogProvider, ITestSettingsLogProvider
{
	private class Writer
	{
		private const string DateTimeFormat = "o";

		private const string DefaultTestTypeId = "13cdc9d9-ddb5-4fa4-a97d-d965ccfc6d4b";

		private readonly string ResultsXmlNamespace = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010";

		private Dictionary<string, Guid> _testLists;

		private List<SimpleXElement> _pendingElements;

		private int _total;

		private Dictionary<TestOutcome, int> _outcomes = new Dictionary<TestOutcome, int>();

		public DateTime Started { get; set; }

		public DateTime Created { get; set; }

		public DateTime Finished { get; set; }

		protected SimpleXElement TestRun { get; private set; }

		public string UnitTestTestTypeId { get; set; }

		protected SimpleXElement TestRunConfiguration { get; private set; }

		protected SimpleXElement Counters { get; private set; }

		protected SimpleXElement TestDefinitions { get; private set; }

		protected SimpleXElement TestLists { get; private set; }

		protected SimpleXElement TestEntries { get; private set; }

		protected SimpleXElement Times { get; private set; }

		protected SimpleXElement ResultSummary { get; private set; }

		protected SimpleXElement Results { get; private set; }

		public string TestRunId
		{
			set
			{
				TestRun.SetAttributeValue("id", value);
			}
		}

		public string TestRunName
		{
			set
			{
				TestRun.SetAttributeValue("name", value);
			}
		}

		public string TestRunUser
		{
			set
			{
				TestRun.SetAttributeValue("runUser", value);
			}
		}

		public string TestRunConfigurationName
		{
			set
			{
				TestRunConfiguration.SetAttributeValue("name", value);
			}
		}

		public string TestRunConfigurationId
		{
			set
			{
				TestRunConfiguration.SetAttributeValue("id", value);
			}
		}

		public TestOutcome RunOutcome
		{
			set
			{
				ResultSummary.SetAttributeValue("outcome", value.ToString());
			}
		}

		public string TestRunConfigurationDescription
		{
			set
			{
				TestRunConfiguration.SetElementValue("Description", value, ResultsXmlNamespace);
			}
		}

		public Writer()
		{
			_pendingElements = new List<SimpleXElement>();
			_testLists = new Dictionary<string, Guid>();
			UnitTestTestTypeId = "13cdc9d9-ddb5-4fa4-a97d-d965ccfc6d4b";
			Created = DateTime.Now;
			CreateInitialDocument();
		}

		private void FinalizeContent()
		{
			Times.SetAttributeValue("creation", ToDateString(Created));
			Times.SetAttributeValue("queuing", ToDateString(Created));
			Times.SetAttributeValue("start", ToDateString(Started));
			Times.SetAttributeValue("finish", ToDateString(Finished));
			foreach (string key in _testLists.Keys)
			{
				SimpleXElement simpleXElement = CreateElement("TestList");
				simpleXElement.SetAttributeValue("name", key);
				simpleXElement.SetAttributeValue("id", _testLists[key].ToString());
				TestLists.Add(simpleXElement);
			}
			_testLists.Clear();
		}

		private static string ToDateString(DateTime dateTime)
		{
			return dateTime.ToString("o", CultureInfo.InvariantCulture);
		}

		public string GetXmlAsString()
		{
			FinalizeContent();
			return TestRun.ToString();
		}

		private void CreateInitialDocument()
		{
			TestRun = CreateElement("TestRun");
			TestRunConfiguration = CreateElement("TestSettings");
			TestRun.Add(TestRunConfiguration);
			ResultSummary = CreateElement("ResultSummary");
			Counters = CreateElement("Counters");
			ResultSummary.Add(Counters);
			TestRun.Add(ResultSummary);
			Times = CreateElement("Times");
			TestRun.Add(Times);
			TestDefinitions = CreateElement("TestDefinitions");
			TestRun.Add(TestDefinitions);
			TestLists = CreateElement("TestLists");
			TestRun.Add(TestLists);
			TestEntries = CreateElement("TestEntries");
			TestRun.Add(TestEntries);
			Results = CreateElement("Results");
			TestRun.Add(Results);
			RunOutcome = TestOutcome.NotExecuted;
		}

		private SimpleXElement CreateElement(string name)
		{
			return new SimpleXElement(name, ResultsXmlNamespace);
		}

		public void IncrementResults(TestOutcome outcome)
		{
			if (_total == 0)
			{
				RunOutcome = outcome;
			}
			_total++;
			Counters.SetAttributeValue("total", _total.ToString(CultureInfo.InvariantCulture));
			if (!_outcomes.ContainsKey(outcome))
			{
				_outcomes[outcome] = 0;
			}
			_outcomes[outcome]++;
			string text = outcome.ToString();
			string attribute = text.Substring(0, 1).ToLower(CultureInfo.InvariantCulture) + text.Substring(1);
			Counters.SetAttributeValue(attribute, _outcomes[outcome].ToString(CultureInfo.InvariantCulture));
		}

		public void AddTestMethodResult(ITestMethod test, string storage, string codeBase, string adapterTypeName, string className, string testListName, string computerName, DateTime startTime, DateTime endTime, TestOutcome outcome)
		{
			if (test == null)
			{
				throw new ArgumentNullException("test");
			}
			string name = test.Name;
			string value = Guid.NewGuid().ToString();
			string value2 = Guid.NewGuid().ToString();
			string testListGuid = GetTestListGuid(testListName);
			SimpleXElement simpleXElement = CreateElement("UnitTest");
			simpleXElement.SetAttributeValue("name", name);
			simpleXElement.SetAttributeValue("storage", storage);
			simpleXElement.SetAttributeValue("id", value);
			SimpleXElement simpleXElement2 = CreateElement("Owners");
			SimpleXElement simpleXElement3 = CreateElement("Owner");
			string value3 = test.Owner ?? string.Empty;
			simpleXElement3.SetAttributeValue("name", value3);
			simpleXElement2.Add(simpleXElement3);
			simpleXElement.Add(simpleXElement2);
			if (!string.IsNullOrEmpty(test.Description))
			{
				SimpleXElement simpleXElement4 = CreateElement("Description");
				simpleXElement4.SetValue(test.Description);
				simpleXElement.Add(simpleXElement4);
			}
			SimpleXElement simpleXElement5 = CreateElement("Execution");
			simpleXElement5.SetAttributeValue("id", value2);
			simpleXElement.Add(simpleXElement5);
			SimpleXElement simpleXElement6 = CreateElement("TestMethod");
			simpleXElement6.SetAttributeValue("codeBase", codeBase);
			simpleXElement6.SetAttributeValue("adapterTypeName", adapterTypeName);
			simpleXElement6.SetAttributeValue("className", className);
			simpleXElement6.SetAttributeValue("name", name);
			simpleXElement.Add(simpleXElement6);
			TestDefinitions.Add(simpleXElement);
			SimpleXElement simpleXElement7 = CreateElement("TestEntry");
			simpleXElement7.SetAttributeValue("testId", value);
			simpleXElement7.SetAttributeValue("executionId", value2);
			simpleXElement7.SetAttributeValue("testListId", testListGuid);
			TestEntries.Add(simpleXElement7);
			SimpleXElement simpleXElement8 = CreateElement("UnitTestResult");
			simpleXElement8.SetAttributeValue("executionId", value2);
			simpleXElement8.SetAttributeValue("testId", value);
			simpleXElement8.SetAttributeValue("testName", name);
			simpleXElement8.SetAttributeValue("computerName", computerName);
			simpleXElement8.SetAttributeValue("duration", endTime.Subtract(startTime).ToString());
			simpleXElement8.SetAttributeValue("startTime", ToDateString(startTime));
			simpleXElement8.SetAttributeValue("endTime", ToDateString(endTime));
			simpleXElement8.SetAttributeValue("testType", UnitTestTestTypeId);
			simpleXElement8.SetAttributeValue("outcome", outcome.ToString());
			simpleXElement8.SetAttributeValue("testListId", testListGuid.ToString());
			foreach (SimpleXElement pendingElement in _pendingElements)
			{
				simpleXElement8.Add(pendingElement);
			}
			_pendingElements.Clear();
			Results.Add(simpleXElement8);
		}

		public void AddPendingWriteLine(string line)
		{
			SimpleXElement simpleXElement = CreateElement("StdOut");
			simpleXElement.SetValue(line);
			AddPendingOutput(simpleXElement);
		}

		public void AddPendingErrorMessage(string message)
		{
			SimpleXElement simpleXElement = CreateElement("ErrorInfo");
			SimpleXElement simpleXElement2 = CreateElement("Message");
			simpleXElement2.SetValue(message);
			simpleXElement.Add(simpleXElement2);
			AddPendingOutput(simpleXElement);
		}

		public void AddPendingException(Exception e)
		{
			SimpleXElement simpleXElement = CreateElement("ErrorInfo");
			SimpleXElement simpleXElement2 = CreateElement("Message");
			simpleXElement2.SetValue(e.Message);
			simpleXElement.Add(simpleXElement2);
			if (!string.IsNullOrEmpty(e.StackTrace))
			{
				SimpleXElement simpleXElement3 = CreateElement("StackTrace");
				simpleXElement3.SetValue(e.StackTrace);
				simpleXElement.Add(simpleXElement3);
			}
			AddPendingOutput(simpleXElement);
		}

		private void AddPendingOutput(SimpleXElement element)
		{
			SimpleXElement simpleXElement = CreateElement("Output");
			simpleXElement.Add(element);
			_pendingElements.Add(simpleXElement);
		}

		private string GetTestListGuid(string testListName)
		{
			if (!_testLists.TryGetValue(testListName, out var value))
			{
				value = Guid.NewGuid();
				_testLists[testListName] = value;
			}
			return value.ToString();
		}
	}

	private const string DefaultTestResultsFilename = "TestResults.trx";

	private const string DefaultTestAdapterTypeName = "Microsoft.VisualStudio.TestTools.TestTypes.Unit.UnitTestAdapter, Microsoft.VisualStudio.QualityTools.Tips.UnitTest.Adapter, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";

	private const string DefaultTestListName = "Unit tests";

	private const string DefaultComputerName = "Unknown";

	private const string DefaultUserName = "Unknown";

	private const string DefaultTestRunConfigurationName = "Local Test Run";

	private const string DefaultTestRunConfigurationDescription = "This is a default test run configuration for a local test run.";

	private Writer _writer;

	public string TestResultsFileName { get; set; }

	public string TestAdapterTypeName { get; set; }

	public string TestRunId { get; set; }

	public string TestListName { get; set; }

	public string ComputerName { get; set; }

	public string UserName { get; set; }

	public string TestRunConfigurationName { get; set; }

	public string TestRunConfigurationDescription { get; set; }

	public string TestRunNamePrefix { get; set; }

	public string TestRunConfigurationId { get; set; }

	protected string CurrentAssemblyName { get; private set; }

	public VisualStudioLogProvider()
	{
		TestResultsFileName = "TestResults.trx";
		TestAdapterTypeName = "Microsoft.VisualStudio.TestTools.TestTypes.Unit.UnitTestAdapter, Microsoft.VisualStudio.QualityTools.Tips.UnitTest.Adapter, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";
		TestListName = "Unit tests";
		ComputerName = "Unknown";
		UserName = "Unknown";
		TestRunConfigurationName = "Local Test Run";
		TestRunConfigurationDescription = "This is a default test run configuration for a local test run.";
		TestRunNamePrefix = string.Empty;
		_writer = new Writer();
		RegisterLogHandlers();
	}

	private void RegisterLogHandlers()
	{
		RegisterConditionalHandler(UnitTestMessageConditional.IsTestRunFilterMessage, TestRunFilterSelected);
		RegisterConditionalHandler(UnitTestMessageConditional.IsUnitTestStartMessage(UnitTestLogDecorator.TestAssemblyMetadata), TestAssemblyStart);
		RegisterConditionalHandler(UnitTestMessageConditional.HasUnitTestOutcome, ProcessResult);
		RegisterConditionalHandler(UnitTestMessageConditional.IsExceptionLogMessage, ProcessException);
		RegisterConditionalHandler(UnitTestMessageConditional.IsIncorrectExceptionLogMessage, ProcessIncorrectException);
		RegisterConditionalHandler(UnitTestMessageConditional.IsKnownBug, ProcessBug);
	}

	private void TestAssemblyStart(LogMessage l)
	{
		IAssembly assembly = (IAssembly)l[UnitTestLogDecorator.TestAssemblyMetadata];
		_writer.Started = DateTime.Now;
		CurrentAssemblyName = assembly.Name;
		SetTestRunConfiguration(assembly);
	}

	private void ProcessIncorrectException(LogMessage l)
	{
		_writer.AddPendingErrorMessage(l.ToString());
	}

	private void ProcessException(LogMessage l)
	{
		Exception e = (Exception)l[UnitTestLogDecorator.ActualException];
		_writer.AddPendingException(e);
	}

	private void SetTestRunConfiguration(IAssembly assembly)
	{
		_writer.TestRunConfigurationDescription = TestRunConfigurationDescription;
		_writer.TestRunConfigurationId = TestRunConfigurationId ?? NewGuid();
		_writer.TestRunConfigurationName = TestRunConfigurationName;
		_writer.TestRunId = TestRunId ?? NewGuid();
		_writer.TestRunName = GenerateTestRunName(assembly);
		_writer.TestRunUser = UserName;
	}

	protected virtual string GenerateTestRunName(IAssembly assembly)
	{
		string text = DateTime.Now.ToString("s", CultureInfo.InvariantCulture);
		string text2 = TestRunNamePrefix ?? string.Empty;
		if (text2.Length > 0)
		{
			text2 += " ";
		}
		return text2 + text;
	}

	private static string NewGuid()
	{
		return Guid.NewGuid().ToString();
	}

	private void ProcessResult(LogMessage logMessage)
	{
		if (logMessage.HasDecorator(UnitTestLogDecorator.TestMethodMetadata))
		{
			TestOutcome outcome = (TestOutcome)logMessage[LogDecorator.TestOutcome];
			ITestMethod test = (ITestMethod)logMessage[UnitTestLogDecorator.TestMethodMetadata];
			ITestClass testClass = (ITestClass)logMessage[UnitTestLogDecorator.TestClassMetadata];
			ScenarioResult scenarioResult = (ScenarioResult)logMessage[UnitTestLogDecorator.ScenarioResult];
			string currentAssemblyName = CurrentAssemblyName;
			string currentAssemblyName2 = CurrentAssemblyName;
			string testAdapterTypeName = TestAdapterTypeName;
			string name = testClass.Name;
			string testListName = TestListName;
			string computerName = ComputerName;
			DateTime started = scenarioResult.Started;
			DateTime finished = scenarioResult.Finished;
			_writer.AddTestMethodResult(test, currentAssemblyName, currentAssemblyName2, testAdapterTypeName, name, testListName, computerName, started, finished, outcome);
			_writer.IncrementResults(outcome);
		}
	}

	private void ProcessBug(LogMessage l)
	{
		_writer.AddPendingWriteLine(l.Message);
	}

	private void TestRunFilterSelected(LogMessage logMessage)
	{
		TestRunFilter testRunFilter = (TestRunFilter)logMessage[UnitTestLogDecorator.TestRunFilter];
		TestListName = testRunFilter.TestRunName;
	}

	public void WriteLogFile(UnitTestHarness harness)
	{
		_writer.Finished = DateTime.Now;
		harness.WriteLogFile(TestResultsFileName, _writer.GetXmlAsString());
	}

	public void Initialize(UnitTestSettings settings)
	{
		UnitTestHarness uth = settings.TestHarness;
		if (uth != null)
		{
			uth.Publishing += (object o, EventArgs e) =>
			{
				WriteLogFile(uth);
			};
			if (uth.TestService != null)
			{
				string uniqueTestRunIdentifier = uth.TestService.UniqueTestRunIdentifier;
				if (!string.IsNullOrEmpty(uniqueTestRunIdentifier))
				{
					TestRunId = uniqueTestRunIdentifier;
				}
			}
		}
		if (settings.Parameters.TryGetValue("log", out var value))
		{
			TestResultsFileName = value;
		}
		List<string> list = new List<string>();
		if (settings.Parameters.TryGetValue("testRunNamePrefix", out var value2))
		{
			list.Add(value2);
		}
		if (settings.Parameters.TryGetValue("userName", out var value3))
		{
			list.Add(value3);
			UserName = value3;
		}
		if (settings.Parameters.TryGetValue("computerName", out var value4))
		{
			list.Add(value4);
			ComputerName = value4;
		}
		for (int num = 0; num < list.Count; num++)
		{
			if (TestRunNamePrefix.Length > 0)
			{
				TestRunNamePrefix += "_";
			}
			TestRunNamePrefix += list[num];
		}
	}
}
