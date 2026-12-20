using System.Collections.Generic;
using System.Windows;
using System.Windows.Data;
using System.Windows.Interactivity;
using System.Windows.Markup;
using Expression.Samples.Interactivity.DataHelpers;

namespace Expression.Samples.Interactivity;

[ContentProperty("States")]
public class DataStateSwitchBehavior : Behavior<FrameworkElement>
{
	public static readonly DependencyProperty BindingProperty = DependencyProperty.Register("Binding", typeof(Binding), typeof(DataStateSwitchBehavior), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleBindingChanged));

	public static readonly DependencyProperty StatesProperty = DependencyProperty.Register("States", typeof(List<DataStateSwitchCase>), typeof(DataStateSwitchBehavior), new PropertyMetadata((PropertyChangedCallback)null));

	private BindingListener listener;

	public Binding Binding
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Binding)((DependencyObject)this).GetValue(BindingProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BindingProperty, (object)value);
		}
	}

	public List<DataStateSwitchCase> States
	{
		get
		{
			return (List<DataStateSwitchCase>)((DependencyObject)this).GetValue(StatesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StatesProperty, (object)value);
		}
	}

	public DataStateSwitchBehavior()
	{
		listener = new BindingListener(HandleBindingValueChanged);
		States = new List<DataStateSwitchCase>();
	}

	private static void HandleBindingChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((DataStateSwitchBehavior)(object)sender).OnBindingChanged(e);
	}

	protected virtual void OnBindingChanged(DependencyPropertyChangedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		listener.Binding = (Binding)e.NewValue;
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		listener.Element = AssociatedObject;
	}

	protected override void OnDetaching()
	{
		base.OnDetaching();
		listener.Element = null;
	}

	private void HandleBindingValueChanged(object sender, BindingChangedEventArgs e)
	{
		CheckState();
	}

	private void CheckState()
	{
		foreach (DataStateSwitchCase state in States)
		{
			if (state.IsValid(listener.Value))
			{
				FrameworkElement val = GoToStateBase.FindTargetElement(AssociatedObject);
				if (val != null)
				{
					GoToStateBase.GoToState(val, state.State, useTransitions: true);
				}
				break;
			}
		}
	}

	static DataStateSwitchBehavior()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
	}
}
