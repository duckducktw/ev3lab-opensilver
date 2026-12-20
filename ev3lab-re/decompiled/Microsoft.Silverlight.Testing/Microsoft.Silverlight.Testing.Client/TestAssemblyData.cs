using System;
using System.Collections.ObjectModel;
using System.Text;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Client;

public class TestAssemblyData : PropertyChangedBase, IProvideResultReports
{
	private bool _expanded;

	private bool _passed = true;

	private ObservableCollection<TestClassData> _classes;

	public bool IsExpanded
	{
		get
		{
			return _expanded;
		}
		set
		{
			bool expanded = _expanded;
			_expanded = value;
			if (expanded != _expanded)
			{
				NotifyPropertyChanged("IsExpanded");
			}
		}
	}

	public bool? IsChecked { get; set; }

	public bool Passed
	{
		get
		{
			return _passed;
		}
		set
		{
			bool passed = _passed;
			_passed = value;
			if (passed != _passed)
			{
				NotifyPropertyChanged("Passed");
			}
		}
	}

	public string Name { get; private set; }

	public ObservableCollection<TestClassData> TestClasses => _classes;

	public TestAssemblyData(IAssembly testAssembly)
	{
		if (testAssembly == null)
		{
			throw new ArgumentNullException("testAssembly");
		}
		_classes = new ObservableCollection<TestClassData>();
		Name = testAssembly.Name;
		IsExpanded = true;
	}

	public string GetResultReport()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Test Assembly: ");
		stringBuilder.AppendLine(Name);
		stringBuilder.AppendLine(Passed ? "Passed" : "Failed");
		foreach (TestClassData testClass in TestClasses)
		{
			stringBuilder.AppendLine(testClass.GetResultReport());
		}
		return stringBuilder.ToString();
	}
}
