using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Web.NiDotComServices;

public abstract class Credentials
{
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Username", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "username", Justification = "TODO")]
	public static Credentials CreateFromUsernamePassword(string username, string password)
	{
		return new UsernamePasswordCredentials(username, password);
	}

	public static Credentials CreateFromRememberMeToken(string rememberMeToken)
	{
		return new RememberMeTokenCredentials(rememberMeToken);
	}

	public static Credentials CreateFromNICookies()
	{
		return new NiCookieCredentials();
	}
}
