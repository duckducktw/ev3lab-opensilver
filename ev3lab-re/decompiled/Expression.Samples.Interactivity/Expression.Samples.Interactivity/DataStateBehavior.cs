using System.Windows;
using System.Windows.Data;
using System.Windows.Interactivity;
using Expression.Samples.Interactivity.DataHelpers;

namespace Expression.Samples.Interactivity;

public class DataStateBehavior : Behavior<FrameworkElement>
{
	public static readonly DependencyProperty BindingProperty = DependencyProperty.Register("Binding", typeof(Binding), typeof(DataStateBehavior), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleBindingChanged));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(DataStateBehavior), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleValueChanged));

	public static readonly DependencyProperty TrueStateProperty = DependencyProperty.Register("TrueState", typeof(string), typeof(DataStateBehavior), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty FalseStateProperty = DependencyProperty.Register("FalseState", typeof(string), typeof(DataStateBehavior), new PropertyMetadata((PropertyChangedCallback)null));

	private BindingListener listener;

	private bool? isTrue;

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

	public object Value
	{
		get
		{
			return ((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, value);
		}
	}

	public string FalseState
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(FalseStateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FalseStateProperty, (object)value);
		}
	}

	public string TrueState
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TrueStateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TrueStateProperty, (object)value);
		}
	}

	private bool? IsTrue
	{
		get
		{
			return isTrue;
		}
		set
		{
			if (isTrue == value)
			{
				return;
			}
			isTrue = value;
			if (IsTrue.HasValue)
			{
				FrameworkElement val = GoToStateBase.FindTargetElement(AssociatedObject);
				if (val == null)
				{
					IsTrue = null;
				}
				else if (IsTrue.Value)
				{
					GoToStateBase.GoToState(val, TrueState, useTransitions: true);
				}
				else
				{
					GoToStateBase.GoToState(val, FalseState, useTransitions: true);
				}
			}
		}
	}

	public DataStateBehavior()
	{
		listener = new BindingListener(HandleBindingValueChanged);
	}

	private static void HandleBindingChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((DataStateBehavior)(object)sender).OnBindingChanged(e);
	}

	protected virtual void OnBindingChanged(DependencyPropertyChangedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		listener.Binding = (Binding)e.NewValue;
	}

	private static void HandleValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((DataStateBehavior)(object)sender).OnValueChanged(e);
	}

	protected virtual void OnValueChanged(DependencyPropertyChangedEventArgs e)
	{
		CheckState();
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
		if (Value == null || listener.Value == null)
		{
			IsTrue = object.Equals(listener.Value, Value);
			return;
		}
		ConverterHelper.ConvertToType(Value, listener.Value.GetType());
		IsTrue = object.Equals(listener.Value, ConverterHelper.ConvertToType(Value, listener.Value.GetType()));
	}

	static DataStateBehavior()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
	}
}
