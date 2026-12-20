using System.Collections.ObjectModel;
using System.Text;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Client;

public class TestClassData : PropertyChangedBase, IProvideResultReports
{
	private TestAssemblyData _parent;

	private ObservableCollection<TestMethodData> _methods;

	private bool _expanded;

	private bool _passed = true;

	public TestAssemblyData Parent => _parent;

	public string Name { get; private set; }

	public string Namespace { get; private set; }

	public ObservableCollection<TestMethodData> TestMethods => _methods;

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
			if (!_passed)
			{
				Parent.Passed = _passed;
			}
		}
	}

	public TestClassData(ITestClass testClass, TestAssemblyData parent)
	{
		_methods = new ObservableCollection<TestMethodData>();
		_parent = parent;
		Name = testClass.Name;
		Namespace = testClass.Namespace;
	}

	public void CollapseUnlessFailures()
	{
		bool flag = true;
		foreach (TestMethodData method in _methods)
		{
			if (!method.Passed)
			{
				flag = false;
				break;
			}
		}
		IsExpanded = !flag;
	}

	public string GetResultReport()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Test Class: ");
		stringBuilder.AppendLine(Name);
		stringBuilder.AppendLine(Namespace);
		stringBuilder.AppendLine(Passed ? "Passed" : "Failed");
		foreach (TestMethodData testMethod in TestMethods)
		{
			stringBuilder.AppendLine(testMethod.GetResultReport());
		}
		stringBuilder.AppendLine("--------------------------------------------------------------------------------");
		stringBuilder.AppendLine();
		return stringBuilder.ToString();
	}
}
