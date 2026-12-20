using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;

namespace NationalInstruments.X3.PluginInterfaces;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
public abstract class InstancedPluginType<T> : IInstancedPluginType where T : class, new()
{
	[Import]
	public ICompositionHost Host { get; set; }

	public abstract string UserVisibleName { get; }

	public object Create()
	{
		return Host.CreateInstance<T>();
	}
}
