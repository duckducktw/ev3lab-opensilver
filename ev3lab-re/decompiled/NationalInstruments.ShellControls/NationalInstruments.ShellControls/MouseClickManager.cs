using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace NationalInstruments.ShellControls;

public class MouseClickManager
{
	private MouseButtonEventHandler m__click;

	private MouseButtonEventHandler m__doubleClick;

	private readonly DispatcherTimer _clickTimer;

	private MouseButtonEventArgs _clickArgs;

	private bool Clicked { get; set; }

	public int DoubleClickTimeout { get; set; }

	private event MouseButtonEventHandler _click
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			MouseButtonEventHandler val = this.m__click;
			MouseButtonEventHandler val2;
			do
			{
				val2 = val;
				MouseButtonEventHandler value2 = (MouseButtonEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m__click, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			MouseButtonEventHandler val = this.m__click;
			MouseButtonEventHandler val2;
			do
			{
				val2 = val;
				MouseButtonEventHandler value2 = (MouseButtonEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m__click, value2, val2);
			}
			while (val != val2);
		}
	}

	private event MouseButtonEventHandler _doubleClick
	{
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			MouseButtonEventHandler val = this.m__doubleClick;
			MouseButtonEventHandler val2;
			do
			{
				val2 = val;
				MouseButtonEventHandler value2 = (MouseButtonEventHandler)Delegate.Combine((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m__doubleClick, value2, val2);
			}
			while (val != val2);
		}
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			MouseButtonEventHandler val = this.m__doubleClick;
			MouseButtonEventHandler val2;
			do
			{
				val2 = val;
				MouseButtonEventHandler value2 = (MouseButtonEventHandler)Delegate.Remove((Delegate?)(object)val2, (Delegate?)(object)value);
				val = Interlocked.CompareExchange(ref this.m__doubleClick, value2, val2);
			}
			while (val != val2);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event MouseButtonEventHandler Click
	{
		add
		{
			_click += value;
		}
		remove
		{
			_click -= value;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event MouseButtonEventHandler DoubleClick
	{
		add
		{
			_doubleClick += value;
		}
		remove
		{
			_doubleClick -= value;
		}
	}

	public MouseClickManager(int doubleClickTimeout)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		Clicked = false;
		DoubleClickTimeout = doubleClickTimeout;
		_clickTimer = new DispatcherTimer();
		_clickTimer.Interval = new TimeSpan(0, 0, 0, 0, DoubleClickTimeout);
		_clickTimer.Tick += ResetClick;
		_clickArgs = null;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void HandleClick(object sender, MouseButtonEventArgs e)
	{
		lock (this)
		{
			if (Clicked)
			{
				_clickArgs = null;
				_clickTimer.Stop();
				Clicked = false;
				OnDoubleClick(sender, e);
			}
			else
			{
				Clicked = true;
				_clickArgs = e;
				_clickTimer.Start();
			}
		}
	}

	private void ResetClick(object sender, EventArgs e)
	{
		lock (this)
		{
			_clickTimer.Stop();
			if (Clicked)
			{
				Clicked = false;
				OnClick(this, _clickArgs);
			}
			_clickArgs = null;
		}
	}

	private void OnClick(object sender, MouseButtonEventArgs e)
	{
		if (this.m__click != null)
		{
			((DependencyObject)((sender is Control) ? sender : null)).Dispatcher.BeginInvoke((Delegate)(object)this.m__click, new object[2] { sender, e });
		}
	}

	private void OnDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (this.m__doubleClick != null)
		{
			this.m__doubleClick.Invoke(sender, e);
		}
	}
}
