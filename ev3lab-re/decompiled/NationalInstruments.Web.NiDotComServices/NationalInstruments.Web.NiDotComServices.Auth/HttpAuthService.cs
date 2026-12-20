using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using NationalInstruments.Web.NiDotComServices.Base;
using NationalInstruments.Web.NiDotComServices.Endpoints;

namespace NationalInstruments.Web.NiDotComServices.Auth;

public class HttpAuthService : BaseAuthService
{
	private class LoginHttpServiceRequest : HttpServiceRequest
	{
		[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "rememberMe", Justification = "TODO")]
		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
		public LoginHttpServiceRequest(Uri uri, string httpMethod, Credentials credentials, bool rememberMe, ServiceState serviceState)
			: base(uri, serviceState, httpMethod, useMethodOverride: false)
		{
			if (credentials is UsernamePasswordCredentials)
			{
				UsernamePasswordCredentials usernamePasswordCredentials = (UsernamePasswordCredentials)credentials;
				string s = usernamePasswordCredentials.Username + ":" + usernamePasswordCredentials.Password;
				byte[] bytes = Encoding.UTF8.GetBytes(s);
				Request.Headers["x-ni-auth"] = Convert.ToBase64String(bytes);
			}
			else if (!(credentials is RememberMeTokenCredentials) && credentials != null)
			{
				throw new NotSupportedException("Unknown credential type");
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login", Justification = "TODO")]
	protected class HttpLoginCall : BaseLoginCall
	{
		public HttpLoginCall(Credentials credentials, bool rememberMe, ServiceState serviceState, IEndpointService endpointService)
			: base(credentials, rememberMe, serviceState, endpointService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			string httpMethod = "POST";
			Uri baseUri = ServiceState.ServiceEndpoints["login"];
			if (Credentials is RememberMeTokenCredentials)
			{
				baseUri = new Uri(baseUri, new Uri("rememberme/" + Uri.EscapeDataString(((RememberMeTokenCredentials)Credentials).RememberMeToken) + "/login", UriKind.Relative));
			}
			else
			{
				baseUri = ((!RememberMe) ? new Uri(baseUri, new Uri("login", UriKind.Relative)) : new Uri(baseUri, new Uri("rememberme", UriKind.Relative)));
			}
			return new LoginHttpServiceRequest(baseUri, httpMethod, Credentials, RememberMe, ServiceState);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Logout", Justification = "TODO")]
	protected class HttpLogoutCall : BaseLogoutCall
	{
		public HttpLogoutCall(ServiceState serviceState, IEndpointService endpointService)
			: base(serviceState, endpointService)
		{
		}

		public override IServiceRequest CreateRequest()
		{
			Uri baseUri = ServiceState.ServiceEndpoints["login"];
			baseUri = ((!(ServiceState.Credentials is RememberMeTokenCredentials rememberMeTokenCredentials)) ? new Uri(baseUri, new Uri("login/" + Uri.EscapeDataString(ServiceState.Session.AuthToken), UriKind.Relative)) : new Uri(baseUri, new Uri("rememberme/" + Uri.EscapeDataString(rememberMeTokenCredentials.RememberMeToken), UriKind.Relative)));
			return new HttpServiceRequest(baseUri, ServiceState, "DELETE", useMethodOverride: true);
		}
	}

	public HttpAuthService(ServiceState serviceState, IEndpointService endpointService)
		: base(serviceState, endpointService)
	{
	}

	protected override BaseLoginCall LoginCall(Credentials credentials, bool rememberMe)
	{
		return new HttpLoginCall(credentials, rememberMe, ServiceState, EndpointService);
	}

	protected override BaseLogoutCall LogoutCall()
	{
		return new HttpLogoutCall(ServiceState, EndpointService);
	}
}
