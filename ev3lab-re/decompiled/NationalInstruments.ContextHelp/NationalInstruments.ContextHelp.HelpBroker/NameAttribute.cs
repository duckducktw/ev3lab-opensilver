using System;
using System.ComponentModel.Composition;

namespace NationalInstruments.ContextHelp.HelpBroker;

[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class NameAttribute : Attribute
{
	private readonly string _name;

	public string Name => _name;

	public NameAttribute(string name)
	{
		_name = name;
	}
}
