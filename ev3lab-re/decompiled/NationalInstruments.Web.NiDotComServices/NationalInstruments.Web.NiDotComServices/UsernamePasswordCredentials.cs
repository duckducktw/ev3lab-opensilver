using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Web.NiDotComServices;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class UsernamePasswordCredentials : Credentials
{
	private string _username;

	private string _password;

	public string Username => _username;

	public string Password => _password;

	public UsernamePasswordCredentials(string username, string password)
	{
		_username = username;
		_password = password;
	}
}
