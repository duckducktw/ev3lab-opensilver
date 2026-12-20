using System.Windows;
using System.Windows.Data;
using System.Windows.Interactivity;
using Expression.Samples.Interactivity.DataHelpers;

namespace Expression.Samples.Interactivity;

public class PropertyChangedTrigger : TriggerBase<FrameworkElement>
{
	public static readonly DependencyProperty BindingProperty = DependencyProperty.Register("Binding", typeof(Binding), typeof(PropertyChangedTrigger), new PropertyMetadata((PropertyChangedCallback)HandleBindingChanged));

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

	public PropertyChangedTrigger()
	{
		listener = new BindingListener(HandleBindingValueChanged);
	}

	private void HandleBindingValueChanged(object sender, BindingChangedEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		InvokeActions(e.EventArgs);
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

	private static void HandleBindingChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((PropertyChangedTrigger)(object)sender).OnBindingChanged(e);
	}

	protected virtual void OnBindingChanged(DependencyPropertyChangedEventArgs e)
	{
		listener.Binding = Binding;
	}

	static PropertyChangedTrigger()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
