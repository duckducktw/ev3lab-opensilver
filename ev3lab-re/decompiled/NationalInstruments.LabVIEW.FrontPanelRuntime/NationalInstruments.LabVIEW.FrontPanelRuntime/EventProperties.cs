using System.Windows;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public sealed class EventProperties
{
	public static readonly DependencyProperty EventsProperty = DependencyProperty.RegisterAttached("Events", typeof(EventContainer), typeof(EventProperties), (PropertyMetadata)null);

	private EventProperties()
	{
	}

	public static EventContainer GetEvents(DependencyObject obj)
	{
		return (EventContainer)obj.GetValue(EventsProperty);
	}

	public static void SetEvents(DependencyObject obj, object value)
	{
		obj.SetValue(EventsProperty, value);
	}
}
