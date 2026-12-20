using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Markup;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

[ContentProperty("Events")]
public class EventContainer
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public List<EventInfo> Events { get; set; }

	public EventContainer()
	{
		Events = new List<EventInfo>();
	}
}
