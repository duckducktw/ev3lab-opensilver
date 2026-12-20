using System;
using System.Collections.Generic;

namespace NationalInstruments.ContextHelp.ConfigurationSettings;

public class ContextHelpConfiguration
{
	private List<ContextHelpConfigurationItem> _configurationItems;

	private HashSet<string> _addedHelpIds;

	public ContextHelpConfiguration()
	{
		_configurationItems = new List<ContextHelpConfigurationItem>();
		_addedHelpIds = new HashSet<string>();
	}

	internal void AddConfigurationItem(ContextHelpConfigurationItem configurationItem)
	{
		if (!_addedHelpIds.Contains(configurationItem.HelpIdNamespace) && !string.IsNullOrEmpty(configurationItem.HelpIdNamespace))
		{
			_configurationItems.Add(configurationItem);
			_addedHelpIds.Add(configurationItem.HelpIdNamespace);
		}
	}

	internal void AddConfigurationItems(IList<ContextHelpConfigurationItem> configurationItems)
	{
		foreach (ContextHelpConfigurationItem configurationItem in configurationItems)
		{
			AddConfigurationItem(configurationItem);
		}
	}

	internal ContextHelpInfo GetContextHelpInfo(string helpId)
	{
		if (string.IsNullOrEmpty(helpId))
		{
			return null;
		}
		string text = null;
		string text2 = null;
		string text3 = null;
		foreach (ContextHelpConfigurationItem configurationItem in _configurationItems)
		{
			string value = configurationItem.HelpIdNamespace.TrimEnd(new char[2] { '*', '.' }).TrimStart(new char[2] { '*', '.' });
			if (helpId.StartsWith(value, StringComparison.Ordinal))
			{
				text = ((configurationItem.Broker == null) ? text : configurationItem.Broker);
				text2 = ((configurationItem.ContentType == null) ? text2 : configurationItem.ContentType);
				text3 = ((configurationItem.Location == null) ? text3 : configurationItem.Location);
			}
			if (configurationItem.HelpIdNamespace.Equals(helpId, StringComparison.OrdinalIgnoreCase))
			{
				break;
			}
		}
		ContextHelpInfo contextHelpInfo = new ContextHelpInfo();
		contextHelpInfo.HelpId = helpId;
		contextHelpInfo.Broker = text;
		contextHelpInfo.ContentType = text2;
		contextHelpInfo.Location = text3;
		return contextHelpInfo;
	}

	internal void SortConfigurationItems()
	{
		_configurationItems.Sort(SortOnHelpIdNamespace);
	}

	internal int SortOnHelpIdNamespace(ContextHelpConfigurationItem x, ContextHelpConfigurationItem y)
	{
		return string.Compare(x.HelpIdNamespace, y.HelpIdNamespace, StringComparison.OrdinalIgnoreCase);
	}
}
