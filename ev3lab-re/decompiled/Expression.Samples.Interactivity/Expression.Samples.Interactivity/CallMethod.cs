using System;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Interactivity;

using EventTrigger = System.Windows.Interactivity.EventTrigger;
namespace Expression.Samples.Interactivity;

[DefaultTrigger(typeof(UIElement), typeof(EventTrigger), "MouseLeftButtonDown")]
[DefaultTrigger(typeof(ButtonBase), typeof(EventTrigger), "Click")]
public class CallMethod : TargetedTriggerAction<DependencyObject>
{
	public static readonly DependencyProperty MethodNameProperty = DependencyProperty.Register("MethodName", typeof(string), typeof(CallMethod), new PropertyMetadata((PropertyChangedCallback)OnMethodNameChanged));

	private MethodInfo methodInfo;

	public string MethodName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(MethodNameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MethodNameProperty, (object)value);
		}
	}

	private static void OnMethodNameChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		CallMethod callMethod = (CallMethod)(object)sender;
		callMethod.UpdateMethodInfo();
	}

	protected override void Invoke(object parameter)
	{
		if ((object)methodInfo != null)
		{
			ParameterInfo[] parameters = methodInfo.GetParameters();
			if (parameters.Length == 0)
			{
				methodInfo.Invoke(Target, null);
			}
			else if (parameters.Length == 2 && AssociatedObject != null && parameter != null && parameters[0].ParameterType.IsAssignableFrom(((object)AssociatedObject).GetType()) && parameters[1].ParameterType.IsAssignableFrom(parameter.GetType()))
			{
				methodInfo.Invoke(Target, new object[2] { AssociatedObject, parameter });
			}
		}
	}

	protected override void OnTargetChanged(DependencyObject oldTarget, DependencyObject newTarget)
	{
		base.OnTargetChanged(oldTarget, newTarget);
		UpdateMethodInfo();
	}

	private void UpdateMethodInfo()
	{
		if (Target != null && !string.IsNullOrEmpty(MethodName))
		{
			Type type = ((object)Target).GetType();
			MethodInfo method = type.GetMethod(MethodName, Type.EmptyTypes);
			if ((object)method == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, ExceptionStringTable.CallMethodActionMethodDoesNotExistMessage, new object[2] { MethodName, type.Name }));
			}
			if (method.GetParameters().Length != 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, ExceptionStringTable.CallMethodActionZeroParametersOnlyMessage, new object[0]));
			}
			methodInfo = method;
		}
		else
		{
			methodInfo = null;
		}
	}

	static CallMethod()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
