namespace NationalInstruments.Web.NiDotComServices;

public class Session
{
	private string _authToken;

	private string _secret;

	private string _rememberMeToken;

	private UserDetails _userDetails;

	public string AuthToken => _authToken;

	public string Secret => _secret;

	public string RememberMeToken => _rememberMeToken;

	public UserDetails UserDetails => _userDetails;

	public Session(string authToken, string secret, UserDetails userDetails)
		: this(authToken, secret, null, userDetails)
	{
	}

	public Session(string authToken, string secret, string rememberMeToken, UserDetails userDetails)
	{
		_authToken = authToken;
		_secret = secret;
		_rememberMeToken = rememberMeToken;
		_userDetails = userDetails;
	}
}
