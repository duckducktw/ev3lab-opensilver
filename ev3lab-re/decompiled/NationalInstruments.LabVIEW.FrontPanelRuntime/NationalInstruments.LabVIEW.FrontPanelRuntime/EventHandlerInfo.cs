using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Windows;
using System.Windows.Input;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class EventHandlerInfo
{
	private string _eventName;

	private FrontPanelRunTimeSupport _runtime;

	public void RegisterForEvent(FrontPanelRunTimeSupport runtime, FrameworkElement f, string name)
	{
		_eventName = name;
		_runtime = runtime;
		Type type = ((object)f).GetType();
		System.Reflection.EventInfo[] events = type.GetEvents(BindingFlags.Instance | BindingFlags.Public);
		System.Reflection.EventInfo[] array = events;
		foreach (System.Reflection.EventInfo eventInfo in array)
		{
			if (eventInfo.Name == name)
			{
				MethodInfo method = GetType().GetMethod("GenericHandler", BindingFlags.Instance | BindingFlags.Public);
				eventInfo.AddEventHandler(f, Delegate.CreateDelegate(eventInfo.EventHandlerType, this, method));
			}
		}
	}

	public void RegisterForMouseRoutedEvent(FrontPanelRunTimeSupport runtime, FrameworkElement f, RoutedEvent e, string name)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		_eventName = name;
		_runtime = runtime;
		MouseButtonEventHandler val = MouseRoutedHandler;
		((UIElement)f).AddHandler(e, (Delegate)(object)val, true);
	}

	private void MouseRoutedHandler(object sender, MouseButtonEventArgs e)
	{
		_runtime.DoGenericEventAction(sender, _eventName, (EventArgs)(object)e);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	public void GenericHandler(object sender, EventArgs e)
	{
		_runtime.DoGenericEventAction(sender, _eventName, e);
	}
}
