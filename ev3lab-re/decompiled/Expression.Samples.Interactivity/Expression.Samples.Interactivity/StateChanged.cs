using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Interactivity;

namespace Expression.Samples.Interactivity;

public class StateChanged : TriggerBase<FrameworkElement>
{
	public static readonly DependencyProperty StateNameProperty = DependencyProperty.Register("StateName", typeof(string), typeof(StateChanged), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty CompletedProperty = DependencyProperty.Register("Completed", typeof(bool), typeof(StateChanged), new PropertyMetadata((object)false));

	private IList<VisualStateGroup> vsgs;

	public bool Completed
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(CompletedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CompletedProperty, (object)value);
		}
	}

	public string StateName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(StateNameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StateNameProperty, (object)value);
		}
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			vsgs = GoToStateBase.FindVSM(AssociatedObject);
			foreach (VisualStateGroup vsg in vsgs)
			{
				if (Completed)
				{
					vsg.CurrentStateChanged += HandleStateChanged;
				}
				else
				{
					vsg.CurrentStateChanging += HandleStateChanged;
				}
			}
		}));
	}

	protected override void OnDetaching()
	{
		base.OnDetaching();
		foreach (VisualStateGroup vsg in vsgs)
		{
			if (Completed)
			{
				vsg.CurrentStateChanged -= HandleStateChanged;
			}
			else
			{
				vsg.CurrentStateChanging -= HandleStateChanged;
			}
		}
	}

	private void HandleStateChanged(object sender, VisualStateChangedEventArgs e)
	{
		if (string.IsNullOrEmpty(StateName) || string.Compare(StateName, e.NewState.Name, StringComparison.CurrentCultureIgnoreCase) == 0)
		{
			InvokeActions(e);
		}
	}

	static StateChanged()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
	}
}
