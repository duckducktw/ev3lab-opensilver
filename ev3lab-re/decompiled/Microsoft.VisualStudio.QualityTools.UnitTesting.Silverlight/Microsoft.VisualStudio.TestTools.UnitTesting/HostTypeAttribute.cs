using System;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class HostTypeAttribute : Attribute
{
	private string m_hostType;

	private string m_hostData;

	public string HostType => m_hostType;

	public string HostData => m_hostData;

	public HostTypeAttribute(string hostType)
	{
		m_hostType = hostType;
	}

	public HostTypeAttribute(string hostType, string hostData)
	{
		m_hostType = hostType;
		m_hostData = hostData;
	}
}
