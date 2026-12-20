using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Windows;
using System.Windows.Data;
using System.Windows.Interactivity;
using Expression.Samples.Interactivity.DataHelpers;

using EventTrigger = System.Windows.Interactivity.EventTrigger;
namespace Expression.Samples.Interactivity;

public class DataEventTrigger : TriggerBase<FrameworkElement>
{
	public static readonly DependencyProperty SourceProperty = DependencyProperty.Register("Source", typeof(Binding), typeof(DataEventTrigger), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleSourceChanged));

	public static readonly DependencyProperty EventNameProperty = DependencyProperty.Register("EventName", typeof(string), typeof(DataEventTrigger), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleEventNameChanged));

	private BindingListener listener;

	private EventInfo currentEvent;

	private Delegate currentDelegate;

	private object currentTarget;

	public Binding Source
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Binding)((DependencyObject)this).GetValue(SourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SourceProperty, (object)value);
		}
	}

	public string EventName
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(EventNameProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(EventNameProperty, (object)value);
		}
	}

	public DataEventTrigger()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		listener = new BindingListener(HandleBindingValueChanged);
		listener.Binding = new Binding();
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

	private static void HandleEventNameChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((DataEventTrigger)(object)sender).OnEventNameChanged(e);
	}

	protected virtual void OnEventNameChanged(DependencyPropertyChangedEventArgs e)
	{
		UpdateHandler();
	}

	private static void HandleSourceChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((DataEventTrigger)(object)sender).OnSourceChanged(e);
	}

	protected virtual void OnSourceChanged(DependencyPropertyChangedEventArgs e)
	{
		listener.Binding = Source;
	}

	private void HandleBindingValueChanged(object sender, BindingChangedEventArgs e)
	{
		UpdateHandler();
	}

	private void UpdateHandler()
	{
		if ((object)currentEvent != null)
		{
			currentEvent.RemoveEventHandler(currentTarget, currentDelegate);
			currentEvent = null;
			currentTarget = null;
			currentDelegate = null;
		}
		currentTarget = listener.Value;
		if (currentTarget != null && !string.IsNullOrEmpty(EventName))
		{
			Type type = currentTarget.GetType();
			currentEvent = type.GetEvent(EventName);
			if ((object)currentEvent != null)
			{
				((object)this).GetType().GetMethod("OnEvent", BindingFlags.Instance | BindingFlags.NonPublic);
				currentDelegate = GetDelegate(currentEvent, OnMethod);
				currentEvent.AddEventHandler(currentTarget, currentDelegate);
			}
		}
	}

	private Delegate GetDelegate(EventInfo eventInfo, Action action)
	{
		if (typeof(EventHandler).IsAssignableFrom(eventInfo.EventHandlerType))
		{
			MethodInfo method = ((object)this).GetType().GetMethod("OnEvent", BindingFlags.Instance | BindingFlags.NonPublic);
			return Delegate.CreateDelegate(eventInfo.EventHandlerType, this, method);
		}
		Type eventHandlerType = eventInfo.EventHandlerType;
		ParameterInfo[] parameters = eventHandlerType.GetMethod("Invoke").GetParameters();
		IEnumerable<ParameterExpression> source = parameters.Select((ParameterInfo p) => System.Linq.Expressions.Expression.Parameter(p.ParameterType, "x"));
		MethodCallExpression body = System.Linq.Expressions.Expression.Call(System.Linq.Expressions.Expression.Constant(action), action.GetType().GetMethod("Invoke"));
		LambdaExpression lambdaExpression = System.Linq.Expressions.Expression.Lambda(body, source.ToArray());
		return Delegate.CreateDelegate(eventHandlerType, lambdaExpression.Compile(), "Invoke", ignoreCase: false);
	}

	private void OnMethod()
	{
		InvokeActions(null);
	}

	private void OnEvent(object sender, EventArgs e)
	{
		InvokeActions(e);
	}

	static DataEventTrigger()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
	}
}
