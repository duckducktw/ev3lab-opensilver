using System;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Divelements.SandRibbon;

public abstract class RibbonControl : ContentControl
{
	public static readonly DependencyProperty CommandProperty;

	public static readonly DependencyProperty CommandParameterProperty;

	private EventHandler<ActivateEventArgs> x5b7f6ddd07ded8cd;

	[Category("Activation")]
	public object CommandParameter
	{
		get
		{
			return ((DependencyObject)this).GetValue(CommandParameterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CommandParameterProperty, value);
		}
	}

	[Category("Activation")]
	public ICommand Command
	{
		get
		{
			return (ICommand)((DependencyObject)this).GetValue(CommandProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CommandProperty, (object)value);
		}
	}

	public event EventHandler<ActivateEventArgs> Activate
	{
		add
		{
			EventHandler<ActivateEventArgs> eventHandler = x5b7f6ddd07ded8cd;
			EventHandler<ActivateEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ActivateEventArgs> value2 = (EventHandler<ActivateEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x5b7f6ddd07ded8cd, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<ActivateEventArgs> eventHandler = x5b7f6ddd07ded8cd;
			EventHandler<ActivateEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<ActivateEventArgs> value2 = (EventHandler<ActivateEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x5b7f6ddd07ded8cd, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	static RibbonControl()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(RibbonControl), new PropertyMetadata((object)null, (PropertyChangedCallback)x2b1f4f4697e5ae02));
		CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(RibbonControl), new PropertyMetadata((object)null, (PropertyChangedCallback)xb8176c3c2a95b4d0));
	}

	protected virtual void OnActivate(ActivateEventArgs e)
	{
		Ribbon.xbef4bcbbda14cf39((UIElement)(object)this);
		if (x5b7f6ddd07ded8cd != null)
		{
			x5b7f6ddd07ded8cd(this, e);
		}
		if (Command != null)
		{
			xdf8cd2685f83d9b7();
		}
	}

	private void xdf8cd2685f83d9b7()
	{
		Command.Execute(CommandParameter);
	}

	private void x31c96da8ac24c0f9()
	{
		if (Command == null || Command.CanExecute(CommandParameter))
		{
			((Control)this).IsEnabled = true;
		}
		else
		{
			((Control)this).IsEnabled = false;
		}
	}

	private void xb0edaae2c72c6380(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		x31c96da8ac24c0f9();
	}

	private static void xb8176c3c2a95b4d0(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonControl ribbonControl = (RibbonControl)(object)x4bbc2c453c470189;
		if (ribbonControl.Command != null)
		{
			ribbonControl.x31c96da8ac24c0f9();
		}
	}

	private static void x2b1f4f4697e5ae02(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		RibbonControl ribbonControl = (RibbonControl)(object)x4bbc2c453c470189;
		ICommand xbd6b630400f = (ICommand)xfbf34718e704c6bc.OldValue;
		ICommand x2b89a0041fe = (ICommand)xfbf34718e704c6bc.NewValue;
		ribbonControl.x2b1f4f4697e5ae02(xbd6b630400f, x2b89a0041fe);
	}

	private void x2b1f4f4697e5ae02(ICommand xbd6b630400f59997, ICommand x2b89a0041fe96077)
	{
		if (xbd6b630400f59997 != null)
		{
			xbd6b630400f59997.CanExecuteChanged -= xb0edaae2c72c6380;
		}
		if (x2b89a0041fe96077 != null)
		{
			x2b89a0041fe96077.CanExecuteChanged += xb0edaae2c72c6380;
		}
		x31c96da8ac24c0f9();
	}
}
