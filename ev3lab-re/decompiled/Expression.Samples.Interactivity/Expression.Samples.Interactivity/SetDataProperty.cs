using System.Windows;
using System.Windows.Data;
using System.Windows.Interactivity;
using Expression.Samples.Interactivity.DataHelpers;

namespace Expression.Samples.Interactivity;

public class SetDataProperty : TriggerAction<FrameworkElement>
{
	public static readonly DependencyProperty BindingProperty = DependencyProperty.Register("Binding", typeof(Binding), typeof(SetDataProperty), new PropertyMetadata((PropertyChangedCallback)HandleBindingChanged));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(SetDataProperty), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty IncrementProperty = DependencyProperty.Register("Increment", typeof(bool), typeof(SetDataProperty), new PropertyMetadata((object)false));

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

	public bool Increment
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IncrementProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IncrementProperty, (object)value);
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

	public SetDataProperty()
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

	protected override void Invoke(object parameter)
	{
		object value = listener.Value;
		if (value != null)
		{
			object obj = ConverterHelper.ConvertToType(Value, value.GetType());
			if (Increment)
			{
				obj = FluidBindProperty.Add(value, obj);
			}
			listener.Value = obj;
		}
		else
		{
			listener.Value = Value;
		}
	}

	private void HandleBindingValueChanged(object sender, BindingChangedEventArgs e)
	{
	}

	private static void HandleBindingChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((SetDataProperty)(object)sender).OnBindingChanged(e);
	}

	protected virtual void OnBindingChanged(DependencyPropertyChangedEventArgs e)
	{
		listener.Binding = Binding;
	}

	static SetDataProperty()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
	}
}
