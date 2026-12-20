using System;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public static class ExecutionHelper
{
	private static Dispatcher _uiDispatcher;

	public static Dispatcher UIDispatcher
	{
		get
		{
			if (_uiDispatcher == null)
			{
				_uiDispatcher = ((DependencyObject)Deployment.Current).Dispatcher;
			}
			return _uiDispatcher;
		}
	}

	public static object XamlLoad(string xamlValue)
	{
		return XamlReader.Load(xamlValue);
	}

	public static object XamlLoadInUI(string xamlValue)
	{
		object value = null;
		Dispatcher uIDispatcher = UIDispatcher;
		if (uIDispatcher.CheckAccess())
		{
			value = XamlLoad(xamlValue);
		}
		else
		{
			ManualResetEvent wait = new ManualResetEvent(initialState: false);
			try
			{
				uIDispatcher.BeginInvoke((Action)(() =>
				{
					value = XamlLoad(xamlValue);
					wait.Set();
				}));
				wait.WaitOne();
			}
			finally
			{
				if (wait != null)
				{
					((IDisposable)wait).Dispose();
				}
			}
		}
		return value;
	}
}
