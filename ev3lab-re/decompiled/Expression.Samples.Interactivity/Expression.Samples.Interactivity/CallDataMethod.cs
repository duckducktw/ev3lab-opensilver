using System.Reflection;
using System.Windows;
using System.Windows.Data;
using System.Windows.Interactivity;
using Expression.Samples.Interactivity.DataHelpers;

namespace Expression.Samples.Interactivity;

public class CallDataMethod : TriggerAction<FrameworkElement>
{
	private BindingListener listener = new BindingListener
	{
		Binding = new Binding()
	};

	public static readonly DependencyProperty TargetProperty = DependencyProperty.Register("Target", typeof(Binding), typeof(CallDataMethod), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleTargetBindingChanged));

	public static readonly DependencyProperty MethodProperty = DependencyProperty.Register("Method", typeof(string), typeof(CallDataMethod), new PropertyMetadata((PropertyChangedCallback)null));

	public Binding Target
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Binding)((DependencyObject)this).GetValue(TargetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TargetProperty, (object)value);
		}
	}

	public string Method
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(MethodProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MethodProperty, (object)value);
		}
	}

	protected override void Invoke(object parameter)
	{
		object obj = ((Target != null) ? listener.Value : AssociatedObject.DataContext);
		if (obj == null)
		{
			return;
		}
		MethodInfo method = obj.GetType().GetMethod(Method);
		if ((object)method != null)
		{
			ParameterInfo[] parameters = method.GetParameters();
			if (parameters.Length == 0)
			{
				method.Invoke(obj, null);
			}
			else if (parameters.Length == 2 && AssociatedObject != null && parameter != null && parameters[0].ParameterType.IsAssignableFrom(((object)AssociatedObject).GetType()) && parameters[1].ParameterType.IsAssignableFrom(parameter.GetType()))
			{
				method.Invoke(obj, new object[2] { AssociatedObject, parameter });
			}
		}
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

	private static void HandleTargetBindingChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((CallDataMethod)(object)sender).OnTargetBindingChanged(e);
	}

	protected virtual void OnTargetBindingChanged(DependencyPropertyChangedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		listener.Binding = (Binding)e.NewValue;
	}

	public CallDataMethod()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
	}

	static CallDataMethod()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
	}
}
