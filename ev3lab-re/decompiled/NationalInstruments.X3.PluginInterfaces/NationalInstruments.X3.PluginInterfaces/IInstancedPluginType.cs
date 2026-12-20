using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.PluginInterfaces;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public interface IInstancedPluginType
{
	string UserVisibleName { get; }

	object Create();
}
