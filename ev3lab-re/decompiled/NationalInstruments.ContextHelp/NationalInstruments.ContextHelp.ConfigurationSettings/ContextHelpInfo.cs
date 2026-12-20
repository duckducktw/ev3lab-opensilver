using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.ContextHelp.ConfigurationSettings;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ContextHelpInfo
{
	public string HelpId { get; set; }

	public string Broker { get; set; }

	public string ContentType { get; set; }

	public string Location { get; set; }
}
