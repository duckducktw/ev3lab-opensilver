using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Web.NiDotComServices.Base;

namespace NationalInstruments.Web.NiDotComServices.Auth;

public interface IAuthService
{
	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
	void Login(Credentials credentials, bool rememberMe, ServiceCompletedAction<SessionStatusXml> onComplete);

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Logout", Justification = "TODO")]
	void Logout(ServiceCompletedAction<bool> onComplete);
}
