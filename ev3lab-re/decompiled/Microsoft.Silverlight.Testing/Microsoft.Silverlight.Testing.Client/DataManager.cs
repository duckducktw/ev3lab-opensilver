using System;
using System.Collections.Generic;
using Microsoft.Silverlight.Testing.Harness;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Client;

public class DataManager
{
	private UnitTestHarness _h;

	private TestRunData _d;

	private Dictionary<IAssembly, TestAssemblyData> _assemblyData;

	private Dictionary<ITestClass, TestClassData> _classData;

	private Dictionary<ITestMethod, TestMethodData> _methodData;

	private TestMethodData _lastResult;

	private TestMethodData _lastFailingResult;

	protected UnitTestHarness UnitTestHarness => _h;

	public TestRunData Data => _d;

	private DataManager(UnitTestHarness harness)
	{
		_d = new TestRunData(harness);
		_h = harness;
		_assemblyData = new Dictionary<IAssembly, TestAssemblyData>(2);
		_classData = new Dictionary<ITestClass, TestClassData>(50);
		_methodData = new Dictionary<ITestMethod, TestMethodData>(300);
	}

	public static DataManager Create(UnitTestHarness harness)
	{
		return new DataManager(harness);
	}

	public virtual void Hook()
	{
		if (_h == null)
		{
			throw new ArgumentNullException("Harness");
		}
		_h.TestMethodStarting += OnTestMethodStarting;
		_h.TestMethodCompleted += OnTestMethodCompleted;
		_h.TestClassStarting += OnTestClassStarting;
		_h.TestClassCompleted += OnTestClassCompleted;
		_h.TestRunStarting += OnTestRunStarting;
	}

	public virtual void Unhook()
	{
		_h.TestMethodStarting -= OnTestMethodStarting;
		_h.TestMethodCompleted -= OnTestMethodCompleted;
		_h.TestClassStarting -= OnTestClassStarting;
		_h.TestClassCompleted -= OnTestClassCompleted;
		_h.TestRunStarting -= OnTestRunStarting;
	}

	private void OnTestRunStarting(object sender, TestRunStartingEventArgs e)
	{
		if (_d != null && e != null)
		{
			_d.Title = e.TestHarnessName;
			_d.TotalScenarios = _h.TestMethodCount;
		}
	}

	private void OnTestClassStarting(object sender, TestClassStartingEventArgs e)
	{
		TestClassData classModel = GetClassModel(e.TestClass);
		classModel.IsExpanded = true;
		_d.CurrentTest = e.TestClass.Name;
	}

	private void OnTestClassCompleted(object sender, TestClassCompletedEventArgs e)
	{
		GetClassModel(e.TestClass)?.CollapseUnlessFailures();
	}

	private void OnTestMethodStarting(object sender, TestMethodStartingEventArgs e)
	{
		TestClassData classModel = GetClassModel(e.TestClass);
		TestMethodData methodModel = GetMethodModel(e.TestMethod, classModel);
		if (!classModel.IsExpanded)
		{
			classModel.IsExpanded = true;
		}
		methodModel.IsRunning = true;
		_d.CurrentTestMethod = e.TestMethod.Name;
	}

	private void OnTestMethodCompleted(object sender, TestMethodCompletedEventArgs e)
	{
		ScenarioResult result = e.Result;
		if (result == null)
		{
			throw new InvalidOperationException("The result was not present.");
		}
		ProcessResult(result);
	}

	private void ProcessResult(ScenarioResult result)
	{
		TestClassData classModel = GetClassModel(result.TestClass);
		TestMethodData methodModel = GetMethodModel(result.TestMethod, classModel);
		methodModel.IsRunning = false;
		methodModel.IsNotable = !methodModel.Passed;
		if (_d != null)
		{
			methodModel.PreviousResult = _lastResult;
			_lastResult = methodModel;
			_d.RunScenarios++;
			if (result.Result != TestOutcome.Passed)
			{
				_d.FailedScenarios++;
				methodModel.PreviousFailingResult = _lastFailingResult;
				_lastFailingResult = methodModel;
				methodModel.IsChecked = true;
			}
			methodModel.Result = result;
		}
	}

	public TestAssemblyData GetAssemblyModel(IAssembly assembly)
	{
		if (!_assemblyData.TryGetValue(assembly, out var value))
		{
			value = new TestAssemblyData(assembly);
			_assemblyData.Add(assembly, value);
			_d.TestAssemblies.Add(value);
		}
		return value;
	}

	public TestClassData GetClassModel(ITestClass testClass)
	{
		if (!_classData.TryGetValue(testClass, out var value))
		{
			TestAssemblyData assemblyModel = GetAssemblyModel(testClass.Assembly);
			value = new TestClassData(testClass, assemblyModel);
			_classData.Add(testClass, value);
			assemblyModel.TestClasses.Add(value);
		}
		return value;
	}

	public TestMethodData GetMethodModel(ITestMethod testMethod, TestClassData parentTestClass)
	{
		if (!_methodData.TryGetValue(testMethod, out var value))
		{
			value = new TestMethodData(testMethod, parentTestClass);
			_methodData.Add(testMethod, value);
			parentTestClass.TestMethods.Add(value);
		}
		return value;
	}
}
