using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using NationalInstruments.ContextHelp.HelpBroker;
using NationalInstruments.ContextHelp.HelpDataSource;

namespace NationalInstruments.ContextHelp.ConfigurationSettings;

[Export(typeof(ContextHelpConfigurationManager))]
public class ContextHelpConfigurationManager
{
	private Dictionary<string, ContextHelpConfiguration> _configurationSettings;

	[Import(typeof(ContextHelpFramework))]
	public ContextHelpFramework HelpFramework { get; set; }

	public ContextHelpConfigurationManager()
	{
		_configurationSettings = new Dictionary<string, ContextHelpConfiguration>();
	}

	internal void AddConfiguration(string domainId, ContextHelpConfiguration configuration)
	{
		if (domainId == null)
		{
			domainId = string.Empty;
		}
		if (!_configurationSettings.ContainsKey(domainId))
		{
			_configurationSettings.Add(domainId, configuration);
		}
	}

	internal void AddConfiguration(string domainId, IList<ContextHelpConfigurationItem> configurationItems)
	{
		if (domainId == null)
		{
			domainId = string.Empty;
		}
		if (!_configurationSettings.ContainsKey(domainId))
		{
			ContextHelpConfiguration contextHelpConfiguration = new ContextHelpConfiguration();
			contextHelpConfiguration.AddConfigurationItems(configurationItems);
			_configurationSettings.Add(domainId, contextHelpConfiguration);
		}
		else
		{
			_configurationSettings[domainId].AddConfigurationItems(configurationItems);
		}
	}

	internal ContextHelpInfo GetContextHelpInfo(string helpId, string domainId)
	{
		if (domainId == null)
		{
			domainId = string.Empty;
		}
		ContextHelpInfo result = null;
		if (_configurationSettings.ContainsKey(domainId))
		{
			result = _configurationSettings[domainId].GetContextHelpInfo(helpId);
		}
		return result;
	}

	internal IHelpBroker GetHelpBroker(string helpId, string domainId)
	{
		ContextHelpInfo contextHelpInfo = GetContextHelpInfo(helpId, domainId);
		if (!string.IsNullOrEmpty(domainId) && string.IsNullOrEmpty(contextHelpInfo.Broker))
		{
			contextHelpInfo = GetContextHelpInfo(helpId, string.Empty);
		}
		if (contextHelpInfo == null)
		{
			return null;
		}
		IHelpBroker helpBroker = HelpFramework.BrokerFactory.GetHelpBroker(contextHelpInfo.Broker, domainId);
		if (helpBroker != null)
		{
			helpBroker.SourceInfo = new HelpSourceInfo(contextHelpInfo.Location, contextHelpInfo.ContentType, helpId);
		}
		return helpBroker;
	}

	internal void Initialize()
	{
		ContextHelpConfiguration contextHelpConfiguration = null;
		foreach (Lazy<IHelpBroker, IHelpBrokerMetadata> helpBroker in HelpFramework.BrokerFactory.HelpBrokers)
		{
			IEnumerable<string> configurationItems = helpBroker.Metadata.ConfigurationItems;
			if (configurationItems == null)
			{
				continue;
			}
			if (_configurationSettings.ContainsKey(helpBroker.Metadata.DomainId))
			{
				contextHelpConfiguration = _configurationSettings[helpBroker.Metadata.DomainId];
			}
			else
			{
				contextHelpConfiguration = new ContextHelpConfiguration();
				_configurationSettings.Add(helpBroker.Metadata.DomainId, contextHelpConfiguration);
			}
			foreach (string item in configurationItems)
			{
				if (!string.IsNullOrEmpty(item))
				{
					string[] array = item.Trim().Split(new char[1] { ',' });
					ContextHelpConfigurationItem contextHelpConfigurationItem = new ContextHelpConfigurationItem();
					contextHelpConfigurationItem.HelpIdNamespace = array[0];
					contextHelpConfigurationItem.Broker = helpBroker.Metadata.Name;
					switch (array.Length)
					{
					case 3:
						contextHelpConfigurationItem.Location = array[2];
						goto case 2;
					case 2:
						contextHelpConfigurationItem.ContentType = array[1];
						break;
					}
					contextHelpConfiguration.AddConfigurationItem(contextHelpConfigurationItem);
				}
			}
		}
		contextHelpConfiguration.SortConfigurationItems();
	}
}
