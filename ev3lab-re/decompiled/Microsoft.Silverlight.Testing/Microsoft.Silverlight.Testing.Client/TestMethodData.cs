using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using Microsoft.Silverlight.Testing.Harness;
using Microsoft.Silverlight.Testing.UnitTesting.Metadata;

namespace Microsoft.Silverlight.Testing.Client;

public class TestMethodData : PropertyChangedBase, IProvideResultReports
{
	private ITestMethod _metadata;

	private TestClassData _parent;

	private bool _isRunning;

	private ScenarioResult _result;

	private TestMethodData _previous;

	private TestMethodData _next;

	private TestMethodData _previousFailure;

	private TestMethodData _nextFailure;

	private List<string> _knownBugs;

	private List<string> _fixedBugs;

	private bool _isNotable;

	private bool _checked;

	private bool _expanded;

	public ScenarioResult Result
	{
		get
		{
			return _result;
		}
		set
		{
			_result = value;
			EvaluateNotable();
			NotifyPropertyChanged("Result");
			NotifyPropertyChanged("Passed");
			NotifyPropertyChanged("HasOutcome");
			NotifyPropertyChanged("ReadableElapsedTime");
			NotifyPropertyChanged("SimplifiedExceptionName");
			NotifyPropertyChanged("SimplifiedExpectedExceptionName");
			CheckForKnownBugs();
			if (!Passed)
			{
				Parent.Passed = false;
			}
		}
	}

	public string ExceptionMessage => Result.Exception.Message.Replace("&lt;", "<").Replace("&gt;", ">");

	public List<string> KnownBugs
	{
		get
		{
			return _knownBugs;
		}
		private set
		{
			_knownBugs = value;
			NotifyPropertyChanged("KnownBugs");
		}
	}

	public List<string> FixedBugs
	{
		get
		{
			return _fixedBugs;
		}
		private set
		{
			_fixedBugs = value;
			NotifyPropertyChanged("FixedBugs");
		}
	}

	public string SimplifiedExpectedExceptionName
	{
		get
		{
			if (_result != null && _result.TestMethod != null && _result.TestMethod.ExpectedException != null && (object)_result.TestMethod.ExpectedException.ExceptionType != null)
			{
				return _result.TestMethod.ExpectedException.ExceptionType.Name;
			}
			return null;
		}
	}

	public string SimplifiedExceptionStackTrace
	{
		get
		{
			if (_result != null && _result.Exception != null && _result.Exception.StackTrace != null)
			{
				string stackTrace = _result.Exception.StackTrace;
				int num = stackTrace.IndexOf("   at Microsoft.Silverlight.Testing.Harness.CompositeWorkItem.Invoke(WorkItem& usedWorkItem)");
				if (num >= 0)
				{
					return stackTrace.Substring(0, num);
				}
				return stackTrace;
			}
			return null;
		}
	}

	public string SimplifiedExceptionName
	{
		get
		{
			if (_result != null && _result.Exception != null)
			{
				Type type = _result.Exception.GetType();
				return type.Name;
			}
			return null;
		}
	}

	public bool HasOutcome => _result != null;

	public bool Passed
	{
		get
		{
			if (_result != null)
			{
				return _result.Result == TestOutcome.Passed;
			}
			return true;
		}
	}

	public bool IsRunning
	{
		get
		{
			return _isRunning;
		}
		set
		{
			bool isRunning = _isRunning;
			_isRunning = value;
			if (isRunning != _isRunning)
			{
				NotifyPropertyChanged("IsRunning");
			}
			EvaluateNotable();
		}
	}

	public bool IsNotable
	{
		get
		{
			return _isNotable;
		}
		set
		{
			bool isNotable = _isNotable;
			_isNotable = value;
			if (value != isNotable)
			{
				NotifyPropertyChanged("IsNotable");
			}
		}
	}

	public TestClassData Parent => _parent;

	public ITestMethod Metadata => _metadata;

	public string Name => _metadata.Name;

	public Visibility HasDescriptionVisibility
	{
		get
		{
			if (string.IsNullOrEmpty(_metadata.Description))
			{
				return (Visibility)1;
			}
			return (Visibility)0;
		}
	}

	public string ReadableElapsedTime
	{
		get
		{
			if (_result != null)
			{
				return TimeHelper.ElapsedReadableTime(_result.Started, _result.Finished);
			}
			return string.Empty;
		}
	}

	public string Description
	{
		get
		{
			string text = _metadata.Description;
			if (string.IsNullOrEmpty(text))
			{
				text = "(No description)";
			}
			return text;
		}
	}

	public bool IsChecked
	{
		get
		{
			return _checked;
		}
		set
		{
			bool flag = _checked;
			_checked = value;
			if (flag != _checked)
			{
				NotifyPropertyChanged("IsChecked");
			}
		}
	}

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

	public TestMethodData PreviousResult
	{
		get
		{
			return _previous;
		}
		set
		{
			_previous = value;
			if (_previous != null)
			{
				_previous._next = this;
			}
		}
	}

	public TestMethodData NextResult
	{
		get
		{
			return _next;
		}
		set
		{
			_next = value;
		}
	}

	public TestMethodData PreviousFailingResult
	{
		get
		{
			return _previousFailure;
		}
		set
		{
			_previousFailure = value;
			if (_previousFailure != null)
			{
				_previousFailure._nextFailure = this;
			}
		}
	}

	public TestMethodData NextFailingResult
	{
		get
		{
			return _nextFailure;
		}
		set
		{
			_nextFailure = value;
		}
	}

	public TestMethodData(ITestMethod testMethod, TestClassData parent)
	{
		if (testMethod == null)
		{
			throw new ArgumentNullException("testMethod");
		}
		_parent = parent;
		_metadata = testMethod;
	}

	private void CheckForKnownBugs()
	{
		List<string> list = new List<string>(2);
		List<string> list2 = new List<string>(2);
		ICollection<Attribute> attributes = ReflectionUtility.GetAttributes(_metadata, typeof(BugAttribute), inherit: false);
		if (attributes != null && attributes.Count > 0)
		{
			foreach (Attribute item in attributes)
			{
				BugAttribute bugAttribute = (BugAttribute)item;
				if (bugAttribute.Fixed)
				{
					list2.Add(bugAttribute.Description);
				}
				else
				{
					list.Add(bugAttribute.Description);
				}
			}
		}
		if (list.Count > 0)
		{
			KnownBugs = list;
		}
		if (list2.Count > 0)
		{
			FixedBugs = list2;
		}
	}

	private void EvaluateNotable()
	{
		bool flag = IsRunning || !Passed;
		if (flag != IsNotable)
		{
			IsNotable = flag;
		}
		if (IsExpanded != flag)
		{
			IsExpanded = flag;
		}
	}

	public string GetResultReport()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Test Method: ");
		stringBuilder.AppendLine(Name);
		stringBuilder.AppendLine(Result.ToString());
		stringBuilder.AppendLine(Passed ? "Passed" : "Failed");
		return stringBuilder.ToString();
	}
}
