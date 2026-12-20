using System.Windows;
using System.Windows.Data;
using System.Windows.Interactivity;
using Expression.Samples.Interactivity.DataHelpers;

namespace Expression.Samples.Interactivity;

public class DataTrigger : TriggerBase<FrameworkElement>
{
	private BindingListener listener;

	private object bindingValue;

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(DataTrigger), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleValueChanged));

	public static readonly DependencyProperty BindingProperty = DependencyProperty.Register("Binding", typeof(Binding), typeof(DataTrigger), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleBindingChanged));

	public static readonly DependencyProperty TriggerOnRisingProperty = DependencyProperty.Register("TriggerOnRising", typeof(bool), typeof(DataTrigger), new PropertyMetadata((object)true));

	private bool isTrue;

	public bool TriggerOnRising
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(TriggerOnRisingProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TriggerOnRisingProperty, (object)value);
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

	private bool IsTrue
	{
		get
		{
			return isTrue;
		}
		set
		{
			if (isTrue != value)
			{
				isTrue = value;
				if (IsTrue == TriggerOnRising)
				{
					InvokeActions(bindingValue);
				}
			}
		}
	}

	public DataTrigger()
	{
		listener = new BindingListener(HandleBindingValueChanged);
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
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		DependencyPropertyChangedEventArgs eventArgs = e.EventArgs;
		bindingValue = eventArgs.NewValue;
		CheckState();
	}

	private static void HandleBindingChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((DataTrigger)(object)sender).OnBindingChanged(e);
	}

	protected virtual void OnBindingChanged(DependencyPropertyChangedEventArgs e)
	{
		listener.Binding = Binding;
	}

	private static void HandleValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((DataTrigger)(object)sender).OnValueChanged(e);
	}

	protected virtual void OnValueChanged(DependencyPropertyChangedEventArgs e)
	{
		CheckState();
	}

	private void CheckState()
	{
		if (Value == null || bindingValue == null)
		{
			IsTrue = object.Equals(bindingValue, Value);
			return;
		}
		ConverterHelper.ConvertToType(Value, bindingValue.GetType());
		IsTrue = object.Equals(bindingValue, ConverterHelper.ConvertToType(Value, bindingValue.GetType()));
	}

	static DataTrigger()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
	}
}
