using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting.Web;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class AspNetDevelopmentServerAttribute : Attribute
{
	private string m_name;

	private string m_pathToWebApp;

	private string m_webAppRoot;

	public string Name => m_name;

	public string PathToWebApp => m_pathToWebApp;

	public string WebAppRoot => m_webAppRoot;

	public AspNetDevelopmentServerAttribute(string name, string pathToWebApp)
		: this(name, pathToWebApp, null)
	{
	}

	public AspNetDevelopmentServerAttribute(string name, string pathToWebApp, string webAppRoot)
	{
		m_pathToWebApp = pathToWebApp;
		m_webAppRoot = webAppRoot;
		m_name = name;
	}
}
