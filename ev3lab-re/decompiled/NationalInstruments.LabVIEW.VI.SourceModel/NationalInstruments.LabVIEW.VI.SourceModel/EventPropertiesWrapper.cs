using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class EventPropertiesWrapper
{
	public static readonly PropertyIdentifier EventsIdentifier = new PropertyIdentifier("Events", typeof(EventProperties));

	public static EventContainer GetEvents(DependencyObject obj)
	{
		return obj.GetValue(EventProperties.EventsProperty) as EventContainer;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "l", Justification = "TODO")]
	public static void SetEvents(DependencyObject obj, EventContainer l)
	{
		obj.SetValue(EventProperties.EventsProperty, (object)l);
	}
}
