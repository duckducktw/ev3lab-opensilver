using System;
using System.Collections.ObjectModel;
using Microsoft.Silverlight.Testing.Harness;

namespace Microsoft.Silverlight.Testing.Client;

public class TestRunData : PropertyChangedBase
{
	private UnitTestHarness _harness;

	private TestApplicationInformation _information;

	private ObservableCollection<TestAssemblyData> _assemblies;

	private string _title;

	private int _total;

	private string _currentTestMethod;

	private string _currentTest;

	private int _runScenarios;

	private int _failedScenarios;

	private bool _running;

	public TestApplicationInformation TestApplicationInformation => _information;

	public UnitTestHarness UnitTestHarness => _harness;

	public ObservableCollection<TestAssemblyData> TestAssemblies => _assemblies;

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
			NotifyPropertyChanged("Title");
		}
	}

	public int TotalScenarios
	{
		get
		{
			return _total;
		}
		set
		{
			_total = value;
			NotifyPropertyChanged("TotalScenarios");
			NotifyPropertyChanged("PassedScenarios");
		}
	}

	public string CurrentTestMethod
	{
		get
		{
			return _currentTestMethod;
		}
		set
		{
			_currentTestMethod = value;
			NotifyPropertyChanged("CurrentTestMethod");
		}
	}

	public string CurrentTest
	{
		get
		{
			return _currentTest;
		}
		set
		{
			_currentTest = value;
			NotifyPropertyChanged("CurrentTest");
		}
	}

	public int RunScenarios
	{
		get
		{
			return _runScenarios;
		}
		set
		{
			_runScenarios = value;
			NotifyPropertyChanged("RunScenarios");
			NotifyPropertyChanged("PassedScenarios");
		}
	}

	public int FailedScenarios
	{
		get
		{
			return _failedScenarios;
		}
		set
		{
			_failedScenarios = value;
			NotifyPropertyChanged("FailedScenarios");
			NotifyPropertyChanged("PassedScenarios");
			if (value == 1)
			{
				Passed = false;
				NotifyPropertyChanged("Passed");
			}
		}
	}

	public bool PassedAndComplete
	{
		get
		{
			if (Passed)
			{
				return RunScenarios > 0;
			}
			return false;
		}
	}

	public bool Passed { get; private set; }

	public int PassedScenarios => _runScenarios - _failedScenarios;

	public bool IsDispatcherRunning => _harness.IsDispatcherRunning;

	public bool IsRunning
	{
		get
		{
			return _running;
		}
		private set
		{
			_running = value;
			NotifyPropertyChanged("IsRunning");
		}
	}

	public TestRunData(UnitTestHarness unitTestHarness)
	{
		Passed = true;
		_assemblies = new ObservableCollection<TestAssemblyData>();
		_harness = unitTestHarness;
		_information = new TestApplicationInformation();
		UnitTestHarness harness = _harness;
		EventHandler<TestAssemblyStartingEventArgs> value = (object x, TestAssemblyStartingEventArgs xe) =>
		{
			IsRunning = true;
		};
		harness.TestAssemblyStarting += value;
		_harness.TestAssemblyCompleted += (object x, TestAssemblyCompletedEventArgs xe) =>
		{
			IsRunning = false;
			NotifyPropertyChanged("PassedAndComplete");
		};
		_harness.IsDispatcherRunningChanged += (object x, EventArgs xe) =>
		{
			NotifyPropertyChanged("IsDispatcherRunning");
		};
	}
}
