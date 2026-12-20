using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.PluginInterfaces;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
[MetadataAttribute]
public class PluginTypeAttribute : Attribute
{
	private readonly PluginType _pluginType;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
	public PluginType PluginType => _pluginType;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "plugin", Justification = "TODO")]
	public PluginTypeAttribute(PluginType pluginType)
	{
		_pluginType = pluginType;
	}
}
