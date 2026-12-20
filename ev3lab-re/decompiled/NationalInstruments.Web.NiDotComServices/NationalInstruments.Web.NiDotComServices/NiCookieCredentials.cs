using System.Diagnostics.CodeAnalysis;
using System.Windows.Browser;
using NationalInstruments.Web.NiDotComServices.Base;

namespace NationalInstruments.Web.NiDotComServices;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class NiCookieCredentials : Credentials
{
	private string _profileId;

	private string _rmac;

	private string _upsid;

	public string ProfileId => _profileId;

	public string Rmac => _rmac;

	public string Upsid => _upsid;

	public NiCookieCredentials()
	{
		if (HtmlPage.IsEnabled)
		{
			CookieHelper cookieHelper = new CookieHelper(HtmlPage.Document.Cookies);
			_profileId = cookieHelper.GetCookie("profile_id");
			_rmac = cookieHelper.GetCookie("rmac");
			_upsid = cookieHelper.GetCookie("upsid");
		}
	}

	public NiCookieCredentials(string profileId, string rmac, string upsid)
	{
		_profileId = profileId;
		_rmac = rmac;
		_upsid = upsid;
	}
}
