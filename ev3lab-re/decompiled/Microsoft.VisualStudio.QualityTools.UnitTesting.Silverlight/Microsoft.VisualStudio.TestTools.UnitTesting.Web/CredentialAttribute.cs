using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting.Web;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class CredentialAttribute : Attribute
{
	private string m_userName;

	private string m_password;

	private string m_domain = string.Empty;

	public string UserName => m_userName;

	public string Password => m_password;

	public string Domain => m_domain;

	public CredentialAttribute(string userName, string password)
	{
		m_userName = userName;
		m_password = password;
	}

	public CredentialAttribute(string userName, string password, string domain)
		: this(userName, password)
	{
		m_domain = domain;
	}
}
