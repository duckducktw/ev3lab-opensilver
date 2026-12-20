using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace NationalInstruments.Core.Logging;

public class Log : ILog
{
	private readonly List<WeakReference> _children = new List<WeakReference>();

	private readonly string _fullName;

	private readonly string _name;

	private readonly ILog _parent;

	public static DateTime StartTime { get; private set; }

	public static ILog Global { get; private set; }

	public string Name => _name;

	public string FullName => _fullName;

	public ILog Parent => _parent;

	public ReadOnlyCollection<ILog> Children
	{
		get
		{
			lock (_children)
			{
				_children.DeleteWhere((WeakReference reference) => !reference.IsAlive);
				return (from reference in _children
					select reference.Target as ILog into log
					where log != null
					select log).ToList().AsReadOnly();
			}
		}
	}

	public virtual bool HasEventListeners
	{
		get
		{
			if (LineAppended == null && AssertionFailed == null)
			{
				return ErrorReported != null;
			}
			return true;
		}
	}

	public bool WriteLineEnabled { get; set; }

	public event EventHandler<LineAppendedEventArgs> LineAppended;

	public event EventHandler<AssertionFailedEventArgs> AssertionFailed;

	public event EventHandler<ErrorReportedEventArgs> ErrorReported;

	static Log()
	{
		Reset(withDefaultLoggingBehavior: true);
	}

	internal static void Reset(bool withDefaultLoggingBehavior)
	{
		StartTime = DateTime.UtcNow;
		Global = new Log("Global");
		if (withDefaultLoggingBehavior)
		{
			DefaultLoggingConfiguration.Setup();
		}
	}

	public static void WriteLine()
	{
		Global.WriteLine();
	}

	public static void WriteLine(object value)
	{
		Global.WriteLine(value);
	}

	public static void WriteLine(string message)
	{
		Global.WriteLine(message);
	}

	public static void WriteLine(string format, params object[] args)
	{
		Global.WriteLine(format, args);
	}

	public static void Assert(bool condition)
	{
		Global.Assert(condition);
	}

	public static void Assert(bool condition, string message)
	{
		Global.Assert(condition, message);
	}

	public static void ReportError(Exception exception, string message)
	{
		Global.ReportError(exception, message);
	}

	private Log(string name)
	{
		name.VerifyArgumentIsNotNull("name");
		_parent = null;
		_name = name;
		_fullName = _name;
		WriteLineEnabled = true;
	}

	public Log(ILog parent, string name)
	{
		parent.VerifyArgumentIsNotNull("parent");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		if (name.Contains("."))
		{
			throw new ArgumentException("Name cannot contain a period.");
		}
		_parent = parent;
		_name = name;
		if (_parent == Global)
		{
			_fullName = _name;
		}
		else
		{
			_fullName = _parent.FullName + "." + _name;
		}
		WriteLineEnabled = true;
		_parent.AddChildLog(this);
	}

	public virtual ILog AddChildLog(string name)
	{
		name.VerifyArgumentIsNotNull("name");
		return new Log(this, name);
	}

	public ILog AddChildLog(ILog log)
	{
		log.VerifyArgumentIsNotNull("log");
		bool flag;
		lock (_children)
		{
			flag = !Children.Contains(log);
			if (flag)
			{
				_children.Add(new WeakReference(log));
			}
		}
		if (flag)
		{
			PropagateChildEventsToSelf(log);
		}
		return log;
	}

	private string GetChildrenNames()
	{
		GC.Collect();
		List<string> list = Children.Select((ILog log) => log.Name).ToList();
		if (!list.Any())
		{
			return "(none)";
		}
		return string.Join(", ", list);
	}

	protected virtual void OnLineAppended(LineAppendedEventArgs e)
	{
		e.VerifyArgumentIsNotNull("e");
		LineAppended?.Invoke(this, e);
	}

	protected virtual void OnAssertionFailed(AssertionFailedEventArgs e)
	{
		e.VerifyArgumentIsNotNull("e");
		AssertionFailed?.Invoke(this, e);
	}

	protected virtual void OnErrorReported(ErrorReportedEventArgs e)
	{
		e.VerifyArgumentIsNotNull("e");
		ErrorReported?.Invoke(this, e);
	}

	protected virtual void PropagateChildEventsToSelf(ILog child)
	{
		child.VerifyArgumentIsNotNull("child");
		child.LineAppended += (object sender, LineAppendedEventArgs e) =>
		{
			if (WriteLineEnabled)
			{
				OnLineAppended(e);
			}
		};
		child.AssertionFailed += (object sender, AssertionFailedEventArgs e) =>
		{
			OnAssertionFailed(e);
		};
		child.ErrorReported += (object sender, ErrorReportedEventArgs e) =>
		{
			OnErrorReported(e);
		};
	}

	void ILog.WriteLine(string message)
	{
		if (WriteLineEnabled)
		{
			OnLineAppended(new LineAppendedEventArgs(DateTime.UtcNow, Thread.CurrentThread, this, message ?? string.Empty));
		}
	}

	void ILog.Assert(bool condition, string message)
	{
		if (!condition)
		{
			AssertionFailedEventArgs e = new AssertionFailedEventArgs(DateTime.UtcNow, Thread.CurrentThread, this, message ?? string.Empty, GetUserStackTrace(1));
			WriteLine(e.FullMessage);
			OnAssertionFailed(e);
		}
	}

	void ILog.ReportError(Exception exception, string message)
	{
		ErrorReportedEventArgs e = new ErrorReportedEventArgs(DateTime.UtcNow, Thread.CurrentThread, this, message ?? string.Empty, exception);
		WriteLine(e.FullMessage);
		OnErrorReported(e);
	}

	private StackTrace GetUserStackTrace(int initialFramesToSkip)
	{
		return new StackTrace();
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "FullName = {0}, WriteLineEnabled = {1}, Children = {2}", new object[3]
		{
			FullName,
			WriteLineEnabled,
			GetChildrenNames()
		});
	}
}
