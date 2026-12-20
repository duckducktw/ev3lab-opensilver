using System;
using System.ComponentModel.Composition;

namespace NationalInstruments.ContextHelp.HelpBroker;

[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class DomainIdAttribute : Attribute
{
	private readonly string _domainId;

	public string DomainId => _domainId;

	public DomainIdAttribute(string domainId)
	{
		_domainId = domainId;
	}
}
