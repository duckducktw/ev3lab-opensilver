using System.Diagnostics;
using System.Reflection;

namespace NationalInstruments.Core;

[DebuggerDisplay("{XmlNamespace}")]
public sealed class XmlnsDefinition
{
	public string XmlNamespace { get; private set; }

	public string ClrNamespace { get; private set; }

	public Assembly Assembly { get; private set; }

	public XmlnsDefinition(string xmlNamespace, string clrNamespace, Assembly assembly)
	{
		XmlNamespace = xmlNamespace;
		ClrNamespace = clrNamespace;
		Assembly = assembly;
	}
}
