using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting.Web;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class AspNetDevelopmentServerHostAttribute : Attribute
{
	private string m_pathToWebApp;

	private string m_webAppRoot;

	public string PathToWebApp => m_pathToWebApp;

	public string WebAppRoot => m_webAppRoot;

	public AspNetDevelopmentServerHostAttribute(string pathToWebApp)
		: this(pathToWebApp, null)
	{
	}

	public AspNetDevelopmentServerHostAttribute(string pathToWebApp, string webAppRoot)
	{
		m_pathToWebApp = pathToWebApp;
		m_webAppRoot = webAppRoot;
	}
}
