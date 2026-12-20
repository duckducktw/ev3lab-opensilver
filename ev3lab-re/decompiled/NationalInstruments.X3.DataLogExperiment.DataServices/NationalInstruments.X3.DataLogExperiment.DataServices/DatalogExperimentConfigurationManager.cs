using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogExperimentConfigurationManager : Content, IWeakEventListener
{
	private const int MaxNumberOfConfigurations = 8;

	public const string ConfigInfoListPropertyName = "ConfigInfoList";

	public const string IsConfiguredPropertyName = "IsConfigured";

	private DataLogExperimentDataService _dataService;

	private PortClaimerModel _portClaimerModel;

	private ModeSelectorCategory _rootCategory;

	private TypeFilteredCollection<DatalogExpPortConfigInfo, Element> _configInfoList;

	private bool _isConfigured;

	public List<ModeSelectorCategory> AvailableSensors { get; private set; }

	public List<DatalogExpPortConfigInfo> ConfiguredEntries
	{
		get
		{
			List<DatalogExpPortConfigInfo> configInfos = new List<DatalogExpPortConfigInfo>();
			ConfigInfoList.ForEach((DatalogExpPortConfigInfo configInfo) =>
			{
				if (configInfo.SelectedHardware != null && configInfo.SelectedMode != null && configInfo.SelectedPort != null)
				{
					configInfos.Add(configInfo);
				}
			});
			return configInfos;
		}
	}

	public List<DatalogExpPortConfigInfo> UniqueConfiguredEntries
	{
		get
		{
			List<DatalogExpPortConfigInfo> configInfos = new List<DatalogExpPortConfigInfo>();
			ConfigInfoList.ForEach((DatalogExpPortConfigInfo configInfo) =>
			{
				if (configInfo.SelectedHardware != null && configInfo.SelectedMode != null && configInfo.SelectedPort != null && configInfo.IsUnique)
				{
					configInfos.Add(configInfo);
				}
			});
			return configInfos;
		}
	}

	public List<DatalogExpPortConfigInfo> SortedUniqueConfiguredEntries => UniqueConfiguredEntries.OrderByDescending((DatalogExpPortConfigInfo x) => x.SelectedMode.BlockDefinition.PolyGroup.Hardware.EV3AutoID != "-1").ToList();

	public DatalogExpPortConfigInfo UnconfiguredEntry
	{
		get
		{
			DatalogExpPortConfigInfo datalogExpPortConfigInfo = ConfigInfoList.Last();
			if (datalogExpPortConfigInfo.SelectedHardware == null)
			{
				return datalogExpPortConfigInfo;
			}
			return null;
		}
	}

	public TypeFilteredCollection<DatalogExpPortConfigInfo, Element> ConfigInfoList
	{
		get
		{
			return _configInfoList;
		}
		private set
		{
			if (value != _configInfoList)
			{
				_configInfoList = value;
			}
		}
	}

	public bool IsConfigured
	{
		get
		{
			return _isConfigured;
		}
		set
		{
			if (value != _isConfigured)
			{
				bool isConfigured = _isConfigured;
				_isConfigured = value;
				TransactionRecruiter.EnlistPropertyItem(this, "IsConfigured", isConfigured, _isConfigured, (bool d, TransactionItemCallbackReason _) =>
				{
					_isConfigured = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public DatalogExperimentConfigurationManager(DataLogExperimentDataService dataService, ModeSelectorCategory rootCategory, PortClaimerModel portClaimerModel)
	{
		_dataService = dataService;
		_portClaimerModel = portClaimerModel;
		_rootCategory = rootCategory;
		AvailableSensors = new List<ModeSelectorCategory>();
		List<ModeSelectorCategory> categories = rootCategory.Categories;
		Action<ModeSelectorCategory> action = (ModeSelectorCategory category) =>
		{
			AvailableSensors.Add(category);
		};
		categories.ForEach(action);
		ConfigInfoList = new TypeFilteredCollection<DatalogExpPortConfigInfo, Element>(Children);
		AddConfiguration();
		IsConfigured = false;
	}

	private void AddConfiguration()
	{
		if (ConfigInfoList.Count < 8)
		{
			DatalogExpPortConfigInfo datalogExpPortConfigInfo = new DatalogExpPortConfigInfo(_dataService, _rootCategory, _portClaimerModel);
			ConfigInfoList.Add(datalogExpPortConfigInfo);
			PropertyChangedEventManager.AddListener(datalogExpPortConfigInfo, this, string.Empty);
		}
	}

	public void RemoveConfigInfo(DatalogExpPortConfigInfo configInfo)
	{
		ConfigInfoList.Remove(configInfo);
		ValidateConfigurations();
		IsConfigured = UpdateIsConfiguredProperty();
		if (UnconfiguredEntry == null)
		{
			AddConfiguration();
		}
	}

	public void ModifyConfiguration(DatalogExpPortConfigInfo configuration, string propertyName, object value)
	{
		if (configuration != null)
		{
			bool flag = configuration.SelectedHardware == null;
			SetConfigurationPropertyValue(configuration, propertyName, value);
			if (flag && configuration.SelectedHardware != null)
			{
				AddConfiguration();
			}
			IsConfigured = UpdateIsConfiguredProperty();
		}
	}

	public bool DoesConfigurationExist(string id)
	{
		foreach (DatalogExpPortConfigInfo configInfo in ConfigInfoList)
		{
			if (configInfo.ID == id)
			{
				return true;
			}
		}
		return false;
	}

	public void Reset()
	{
		ConfigInfoList.Clear();
		AddConfiguration();
	}

	private void SetConfigurationPropertyValue(DatalogExpPortConfigInfo configuration, string propertyName, object value)
	{
		bool flag = false;
		switch (propertyName)
		{
		case "SelectedHardware":
			configuration.SelectedHardware = (ModeSelectorCategory)value;
			flag = true;
			break;
		case "SelectedMode":
			configuration.SelectedMode = (ModeSelectorBlock)value;
			flag = true;
			break;
		case "SelectedPort":
			configuration.SelectedPort = (string)value;
			flag = true;
			break;
		case "SelectedPlotColor":
			configuration.SelectedPlotColor = (string)value;
			break;
		case "SelectedHardwareIconPath":
			configuration.SelectedHardwareIconPath = (string)value;
			break;
		case "IsPortConfigured":
			configuration.IsPortConfigured = (bool)value;
			break;
		}
		if (flag)
		{
			ValidateConfigurations();
		}
	}

	private void ValidateConfigurations()
	{
		DetermineValidConfigurations();
		DetermineUniqueConfigurations();
		DetermineConflictingConfigurations();
	}

	private bool IsConfigurationValid(DatalogExpPortConfigInfo configuration)
	{
		if (configuration.SelectedMode.BlockDefinition.PolyGroup.Hardware.EV3AutoID == "-1")
		{
			return true;
		}
		PortClaim portClaim = _portClaimerModel.GetPortClaim(configuration.SelectedPort);
		if (portClaim != null && portClaim.IsPortClaimed)
		{
			if (portClaim.Block.PolyGroupName == configuration.SelectedMode.BlockDefinition.PolyGroupName)
			{
				return true;
			}
			foreach (string alternativePolyGroupName in configuration.SelectedMode.BlockDefinition.PolyGroup.Hardware.AlternativePolyGroupNames)
			{
				if (portClaim.Block.PolyGroupName == alternativePolyGroupName)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public void DetermineValidConfigurations()
	{
		foreach (DatalogExpPortConfigInfo configuredEntry in ConfiguredEntries)
		{
			configuredEntry.IsValid = IsConfigurationValid(configuredEntry);
		}
	}

	private void DetermineUniqueConfigurations()
	{
		List<DatalogExpPortConfigInfo> list = new List<DatalogExpPortConfigInfo>();
		foreach (DatalogExpPortConfigInfo configuredEntry in ConfiguredEntries)
		{
			bool flag = true;
			foreach (DatalogExpPortConfigInfo item in list)
			{
				if (configuredEntry.SelectedMode.BlockDefinition.PolyGroupName == item.SelectedMode.BlockDefinition.PolyGroupName && configuredEntry.SelectedMode.BlockDefinition.Mode == item.SelectedMode.BlockDefinition.Mode && configuredEntry.SelectedPort == item.SelectedPort)
				{
					flag = false;
				}
			}
			configuredEntry.IsUnique = flag;
			if (flag)
			{
				list.Add(configuredEntry);
			}
		}
	}

	private void DetermineConflictingConfigurations()
	{
		List<DatalogExpPortConfigInfo> list = new List<DatalogExpPortConfigInfo>();
		List<DatalogExpPortConfigInfo> list2 = new List<DatalogExpPortConfigInfo>();
		foreach (DatalogExpPortConfigInfo config in ConfiguredEntries)
		{
			if (list2.Contains(config))
			{
				continue;
			}
			list.Clear();
			list = ConfiguredEntries.Where((DatalogExpPortConfigInfo t) => t.SelectedPort == config.SelectedPort).ToList();
			bool flag = false;
			foreach (DatalogExpPortConfigInfo item in list)
			{
				if (item.SelectedMode.BlockDefinition.PolyGroupName != config.SelectedMode.BlockDefinition.PolyGroupName)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				foreach (DatalogExpPortConfigInfo item2 in list)
				{
					if (item2 != config && item2.SelectedMode.BlockDefinition.HardwareModeInfo.DataloggingModeID != config.SelectedMode.BlockDefinition.HardwareModeInfo.DataloggingModeID)
					{
						flag = true;
						break;
					}
				}
			}
			foreach (DatalogExpPortConfigInfo item3 in list)
			{
				list2.Add(item3);
				item3.IsConflicting = flag;
			}
		}
	}

	private bool UpdateIsConfiguredProperty()
	{
		if (ConfigInfoList.Count > 0 && ConfigInfoList[0].SelectedHardware != null)
		{
			return true;
		}
		return false;
	}

	public bool DoesSingleDatasetSensorConfigurationConflict(BlockDefinition blockDefinition, string port)
	{
		List<DatalogExpPortConfigInfo> list = ConfiguredEntries.Where((DatalogExpPortConfigInfo t) => t.SelectedPort == port).ToList();
		foreach (DatalogExpPortConfigInfo item in list)
		{
			if (item.SelectedMode.BlockDefinition.PolyGroupName != blockDefinition.PolyGroupName)
			{
				return true;
			}
		}
		foreach (DatalogExpPortConfigInfo item2 in list)
		{
			if (item2.SelectedMode.BlockDefinition.HardwareModeInfo.DataloggingModeID != blockDefinition.HardwareModeInfo.DataloggingModeID)
			{
				return true;
			}
		}
		return !_portClaimerModel.IsPortClaimValid(port, blockDefinition.PolyGroup);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is DatalogExpPortConfigInfo)
		{
			ConfigInfoPropertyChanged(sender, (PropertyChangedEventArgs)e);
		}
		return true;
	}

	private void ConfigInfoPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		_ = e.PropertyName;
		OnPropertyChanged(e.PropertyName);
	}
}
