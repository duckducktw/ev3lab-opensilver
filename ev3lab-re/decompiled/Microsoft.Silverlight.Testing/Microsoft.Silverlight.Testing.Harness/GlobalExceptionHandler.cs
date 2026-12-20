using System;
using System.Windows;

namespace Microsoft.Silverlight.Testing.Harness;

public class GlobalExceptionHandler
{
	private EventHandler _eventHandler;

	private bool _attached;

	public bool AttachGlobalHandler
	{
		get
		{
			return _attached;
		}
		set
		{
			if (value != _attached)
			{
				_attached = value;
				UpdateAttachment();
			}
		}
	}

	public GlobalExceptionHandler(EventHandler eventHandler)
	{
		if (eventHandler == null)
		{
			throw new ArgumentNullException("eventHandler");
		}
		_eventHandler = eventHandler;
	}

	public static void ChangeExceptionBubbling(EventArgs e, bool exceptionHandled)
	{
		ApplicationUnhandledExceptionEventArgs e2 = (ApplicationUnhandledExceptionEventArgs)(object)((e is ApplicationUnhandledExceptionEventArgs) ? e : null);
		if (e2 != null)
		{
			e2.Handled = exceptionHandled;
		}
	}

	public static Exception GetExceptionObject(EventArgs e)
	{
		ApplicationUnhandledExceptionEventArgs e2 = (ApplicationUnhandledExceptionEventArgs)(object)((e is ApplicationUnhandledExceptionEventArgs) ? e : null);
		if (e2 == null)
		{
			return null;
		}
		return e2.ExceptionObject;
	}

	private void OnGlobalException(object sender, ApplicationUnhandledExceptionEventArgs e)
	{
		_eventHandler(sender, (EventArgs)(object)e);
	}

	private void UpdateAttachment()
	{
		if (_attached)
		{
			AttachHandler();
		}
		else
		{
			DetachHandler();
		}
	}

	private void AttachHandler()
	{
		Application.Current.UnhandledException += OnGlobalException;
	}

	private void DetachHandler()
	{
		Application.Current.UnhandledException -= OnGlobalException;
	}
}
