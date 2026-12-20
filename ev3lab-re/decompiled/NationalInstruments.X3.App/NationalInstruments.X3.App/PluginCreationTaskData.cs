using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.App;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class PluginCreationTaskData
{
	public string UniqueID { get; set; }

	public EventHandler<PluginComposedEventArgs> PluginComposedEventHandler { get; set; }
}
