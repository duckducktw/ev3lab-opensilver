using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Web.NiDotComServices;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class RememberMeTokenCredentials : Credentials
{
	private string _rememberMeToken;

	public string RememberMeToken => _rememberMeToken;

	public RememberMeTokenCredentials(string rememberMeToken)
	{
		_rememberMeToken = rememberMeToken;
	}
}
