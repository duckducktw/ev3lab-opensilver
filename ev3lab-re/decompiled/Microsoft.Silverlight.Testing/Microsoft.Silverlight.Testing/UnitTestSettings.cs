using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing;

public class UnitTestSettings
{
	private const string TagExpressionKey = "tagExpression";

	private const bool DefaultSortTestMethods = true;

	private const bool DefaultSortTestClasses = true;

	private TestServiceProvider _testService;

	public IDictionary<string, string> Parameters { get; private set; }

	public IDictionary<string, object> Components { get; private set; }

	public IList<LogProvider> LogProviders { get; private set; }

	public IList<string> SampleTags { get; set; }

	public IList<Assembly> TestAssemblies { get; private set; }

	internal bool TestServiceSetterCalled { get; set; }

	public TestServiceProvider TestService
	{
		get
		{
			return _testService;
		}
		set
		{
			_testService = value;
			TestServiceSetterCalled = true;
		}
	}

	public UnitTestHarness TestHarness { get; set; }

	public string TestServiceHostname { get; set; }

	public int TestServicePort { get; set; }

	public string TestServicePath { get; set; }

	public bool StartRunImmediately { get; set; }

	public Type TestPanelType { get; set; }

	public bool SortTestMethods { get; set; }

	public bool SortTestClasses { get; set; }

	public bool ShowTagExpressionEditor { get; set; }

	public string TagExpression
	{
		get
		{
			if (Parameters.TryGetValue("tagExpression", out var value))
			{
				return value;
			}
			return null;
		}
		set
		{
			Parameters["tagExpression"] = value;
		}
	}

	public Collection<string> TestClassesToRun { get; private set; }

	public UnitTestSettings()
	{
		SampleTags = new List<string>();
		Components = new Dictionary<string, object>();
		LogProviders = new List<LogProvider>();
		Parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		TestAssemblies = new List<Assembly>();
		TestService = new TestServiceProvider();
		SortTestMethods = true;
		SortTestClasses = true;
		TestClassesToRun = new Collection<string>();
		ShowTagExpressionEditor = true;
		TestServiceHostname = "localhost";
		TestServicePath = "/externalInterface/";
		TestServicePort = 8000;
	}
}
