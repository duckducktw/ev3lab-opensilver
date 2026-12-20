using System;
using System.ComponentModel.Composition;

namespace NationalInstruments.ContextHelp.HelpBroker;

[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class ConfigurationItemsAttribute : Attribute
{
	private readonly string _configurationItems;

	public string ConfigurationItems => _configurationItems;

	public ConfigurationItemsAttribute(string configurationItems)
	{
		_configurationItems = configurationItems;
	}
}
