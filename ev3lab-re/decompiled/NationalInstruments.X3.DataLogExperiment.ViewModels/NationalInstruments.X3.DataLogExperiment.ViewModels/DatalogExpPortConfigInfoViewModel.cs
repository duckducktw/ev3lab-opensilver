using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.DataLogExperiment.ViewModels;

public class DatalogExpPortConfigInfoViewModel : INotifyPropertyChanged, IWeakEventListener
{
	public const string AvailableSensorsPropertyName = "AvailableSensors";

	public const string ModesListPropertyName = "ModesList";

	public const string PortsListPropertyName = "PortsList";

	public const string AvailablePlotColorsPropertyName = "AvailablePlotColors";

	public const string SelectedHardwarePropertyName = "SelectedHardware";

	public const string SelectedHardwareIconPathPropertyName = "SelectedHardwareIconPath";

	public const string SelectedModePropertyName = "SelectedMode";

	public const string SelectedPortPropertyName = "SelectedPort";

	public const string SelectedPlotColorPropertyName = "SelectedPlotColor";

	public const string IsPortConfiguredPropertyName = "IsPortConfigured";

	public const string IsConflictPropertyName = "IsConflict";

	public const string IsValidPropertyName = "IsValid";

	private ObservableCollection<ModeSelectorCategoryWithAutoIDViewModel> _availableSensors;

	private ObservableCollection<ModeSelectorBlockWithAutoIDViewModel> _modesList;

	private ObservableCollection<PortWithAutoIDViewModel> _portsList;

	private ObservableCollection<SolidColorBrush> _availablePlotColors;

	private bool _isConflict;

	public IClient Client { get; set; }

	public PortClaimerModel PortClaimerModel { get; set; }

	public DatalogExpPortConfigInfo PortConfigModel { get; private set; }

	public DataLogExperimentDataService DatalogExperimentModel { get; private set; }

	public ObservableCollection<ModeSelectorCategoryWithAutoIDViewModel> AvailableSensors => _availableSensors;

	public ObservableCollection<ModeSelectorBlockWithAutoIDViewModel> ModesList => _modesList;

	public ObservableCollection<PortWithAutoIDViewModel> PortsList => _portsList;

	public ObservableCollection<SolidColorBrush> AvailablePlotColors => _availablePlotColors;

	public ModeSelectorCategoryWithAutoIDViewModel SelectedHardware
	{
		get
		{
			if (PortConfigModel.SelectedHardware != null)
			{
				foreach (ModeSelectorCategoryWithAutoIDViewModel availableSensor in AvailableSensors)
				{
					if (PortConfigModel.SelectedHardware.DisplayName == availableSensor.ModeSelectorCategory.DisplayName)
					{
						return availableSensor;
					}
				}
			}
			return null;
		}
		set
		{
			using IActiveTransaction activeTransaction = PortConfigModel.TransactionManager.BeginTransaction("Change selected hardware in experiment configuration", TransactionPurpose.User);
			PortConfigModel.TransactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.TransactionItems);
			DatalogExperimentModel.ConfigurationManager.ModifyConfiguration(PortConfigModel, "SelectedHardware", value.ModeSelectorCategory);
			CalculateAutoIDStatuses();
			CalculateConflict();
			activeTransaction.Commit();
		}
	}

	public Uri SelectedHardwareIconPath
	{
		get
		{
			if (!string.IsNullOrEmpty(PortConfigModel.SelectedHardwareIconPath))
			{
				return Client.GetUriForFileRead(PortConfigModel.SelectedHardwareIconPath);
			}
			return null;
		}
	}

	public ModeSelectorBlockWithAutoIDViewModel SelectedMode
	{
		get
		{
			if (PortConfigModel.SelectedMode != null)
			{
				foreach (ModeSelectorBlockWithAutoIDViewModel modes in ModesList)
				{
					if (PortConfigModel.SelectedMode.DisplayName == modes.ModeSelectorBlock.DisplayName)
					{
						return modes;
					}
				}
			}
			return null;
		}
		set
		{
			if (value != null)
			{
				using (IActiveTransaction transaction = ((PortConfigModel.TransactionManager != null && PortConfigModel.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? PortConfigModel.TransactionManager.BeginTransaction("Change selected mode in experiment configuration", TransactionPurpose.User) : null))
				{
					DatalogExperimentModel.ConfigurationManager.ModifyConfiguration(PortConfigModel, "SelectedMode", value.ModeSelectorBlock);
					transaction.CheckNullCommit();
				}
			}
		}
	}

	public PortWithAutoIDViewModel SelectedPort
	{
		get
		{
			foreach (PortWithAutoIDViewModel ports in PortsList)
			{
				if (PortClaimerModel.GetPorts(PortConfigModel.SelectedPort) == ports.DisplayName)
				{
					return ports;
				}
			}
			return null;
		}
		set
		{
			if (value != null)
			{
				using (IActiveTransaction activeTransaction = PortConfigModel.TransactionManager.BeginTransaction("Change selected port in experiment configuration", TransactionPurpose.User))
				{
					PortConfigModel.TransactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.TransactionItems);
					DatalogExperimentModel.ConfigurationManager.ModifyConfiguration(PortConfigModel, "SelectedPort", "1" + '.' + value.Port);
					CalculateAutoIDStatuses();
					CalculateConflict();
					activeTransaction.Commit();
				}
			}
		}
	}

	public SolidColorBrush SelectedPlotColor
	{
		get
		{
			return AvailablePlotColors.Where((SolidColorBrush t) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				return ((object)t.Color/*cast due to constrained. prefix*/).ToString() == PortConfigModel.SelectedPlotColor;
			}).FirstOrDefault();
		}
		set
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			using IActiveTransaction activeTransaction = PortConfigModel.TransactionManager.BeginTransaction("Change selected plot color in experiment configuration", TransactionPurpose.User);
			PortConfigModel.TransactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.TransactionItems);
			DatalogExperimentModel.ConfigurationManager.ModifyConfiguration(PortConfigModel, "SelectedPlotColor", ((object)value.Color/*cast due to constrained. prefix*/).ToString());
			activeTransaction.Commit();
		}
	}

	public bool IsPortConfigured
	{
		get
		{
			return PortConfigModel.IsPortConfigured;
		}
		set
		{
			PortConfigModel.IsPortConfigured = value;
		}
	}

	public bool IsConflict
	{
		get
		{
			return _isConflict;
		}
		set
		{
			_isConflict = value;
			NotifyPropertyChanged("IsConflict");
		}
	}

	public bool IsValid => PortConfigModel.IsValid;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public DatalogExpPortConfigInfoViewModel(DatalogExpPortConfigInfo portConfigModel, DataLogExperimentDataService datalogExperimentModel, IClient client)
	{
		PortConfigModel = portConfigModel;
		DatalogExperimentModel = datalogExperimentModel;
		Client = client;
		PortClaimerModel = portConfigModel.PortClaimerModel;
		_availableSensors = new ObservableCollection<ModeSelectorCategoryWithAutoIDViewModel>();
		foreach (ModeSelectorCategory availableSensor in PortConfigModel.AvailableSensors)
		{
			ModeSelectorCategoryWithAutoIDViewModel modeSelectorCategoryWithAutoIDViewModel = new ModeSelectorCategoryWithAutoIDViewModel(PortConfigModel, availableSensor);
			modeSelectorCategoryWithAutoIDViewModel.CalculateAutoIDStatus(null);
			_availableSensors.Add(modeSelectorCategoryWithAutoIDViewModel);
		}
		NotifyPropertyChanged("AvailableSensors");
		_modesList = new ObservableCollection<ModeSelectorBlockWithAutoIDViewModel>();
		foreach (ModeSelectorBlock modes in PortConfigModel.ModesList)
		{
			ModeSelectorBlockWithAutoIDViewModel item = new ModeSelectorBlockWithAutoIDViewModel(PortConfigModel, modes);
			_modesList.Add(item);
		}
		NotifyPropertyChanged("ModesList");
		_portsList = new ObservableCollection<PortWithAutoIDViewModel>();
		foreach (string ports in PortConfigModel.PortsList)
		{
			PortWithAutoIDViewModel portWithAutoIDViewModel = new PortWithAutoIDViewModel(portConfigModel, ports);
			portWithAutoIDViewModel.CalculateAutoIDStatus(null);
			_portsList.Add(portWithAutoIDViewModel);
		}
		NotifyPropertyChanged("PortsList");
		CalculateAutoIDStatuses();
		CalculateConflict();
		_availablePlotColors = new ObservableCollection<SolidColorBrush>();
		foreach (string availablePlotColor in PortConfigModel.AvailablePlotColors)
		{
			_availablePlotColors.Add(ColorHelpers.ConvertHexStringToSolidColorBrush(availablePlotColor));
		}
		NotifyPropertyChanged("AvailablePlotColors");
		PropertyChangedEventManager.AddListener(PortConfigModel, this, string.Empty);
		PropertyChangedEventManager.AddListener(PortClaimerModel, this, string.Empty);
		PropertyChangedEventManager.AddListener(DatalogExperimentModel.ConfigurationManager, this, string.Empty);
		PortConfigModel.ModesList.CollectionChanged += ModesList_CollectionChanged;
	}

	private void ModesList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		NotifyPropertyChanged("ModesList");
	}

	public void RemoveConfigInfo()
	{
		using IActiveTransaction activeTransaction = PortConfigModel.TransactionManager.BeginTransaction("Remove config info", TransactionPurpose.User);
		DatalogExperimentModel.ConfigurationManager.RemoveConfigInfo(PortConfigModel);
		activeTransaction.Commit();
	}

	private void CalculateConflict()
	{
		if (SelectedPort != null)
		{
			PortClaim portClaim = PortClaimerModel.GetPortClaim(SelectedPort.Port);
			if (portClaim == null)
			{
				IsConflict = false;
			}
			else if (portClaim.PortStatus == PortClaimerPortStatus.NotConfigured)
			{
				IsConflict = false;
			}
			else
			{
				IsConflict = !PortClaimerModel.IsPortClaimValid(SelectedPort.Port, SelectedHardware.ModeSelectorCategory.PolyGroup);
			}
		}
		else
		{
			IsConflict = false;
		}
	}

	private void CalculateAutoIDStatuses()
	{
		foreach (ModeSelectorCategoryWithAutoIDViewModel availableSensor in AvailableSensors)
		{
			availableSensor.CalculateAutoIDStatus(SelectedPort);
		}
		foreach (PortWithAutoIDViewModel ports in PortsList)
		{
			ports.CalculateAutoIDStatus(SelectedHardware);
		}
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			if (sender is DatalogExpPortConfigInfo)
			{
				ModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
			else if (sender is PortClaimerModel)
			{
				PortClaimerModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
			else if (sender is DatalogExperimentConfigurationManager)
			{
				ConfigurationManagerPropertyChanged(sender, (PropertyChangedEventArgs)e);
			}
		}
		return true;
	}

	private void ModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "SelectedHardware":
			ModesList.Clear();
			foreach (ModeSelectorBlock modes in PortConfigModel.ModesList)
			{
				ModeSelectorBlockWithAutoIDViewModel item = new ModeSelectorBlockWithAutoIDViewModel(PortConfigModel, modes);
				_modesList.Add(item);
			}
			PortsList.Clear();
			foreach (string ports in PortConfigModel.PortsList)
			{
				PortWithAutoIDViewModel portWithAutoIDViewModel = new PortWithAutoIDViewModel(PortConfigModel, ports);
				portWithAutoIDViewModel.CalculateAutoIDStatus(SelectedHardware);
				_portsList.Add(portWithAutoIDViewModel);
			}
			NotifyPropertyChanged("ModesList");
			NotifyPropertyChanged("SelectedMode");
			NotifyPropertyChanged("PortsList");
			NotifyPropertyChanged("SelectedPort");
			NotifyPropertyChanged("SelectedHardware");
			break;
		case "SelectedHardwareIconPath":
			NotifyPropertyChanged("SelectedHardwareIconPath");
			break;
		case "SelectedMode":
			NotifyPropertyChanged("SelectedMode");
			break;
		case "SelectedPort":
			NotifyPropertyChanged("SelectedPort");
			break;
		case "SelectedPlotColor":
			NotifyPropertyChanged("SelectedPlotColor");
			break;
		case "ModesList":
			NotifyPropertyChanged("ModesList");
			break;
		case "IsPortConfigured":
			NotifyPropertyChanged("IsPortConfigured");
			break;
		case "AvailablePlotColors":
			NotifyPropertyChanged("AvailablePlotColors");
			break;
		case "IsValid":
			NotifyPropertyChanged("IsValid");
			break;
		case "PortsList":
			NotifyPropertyChanged("PortsList");
			break;
		}
	}

	private void PortClaimerModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName.Contains("ClaimManager"))
		{
			CalculateAutoIDStatuses();
			CalculateConflict();
		}
	}

	private void ConfigurationManagerPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		string text;
		if ((text = propertyName) != null && text == "ConfigInfoList")
		{
			NotifyPropertyChanged("ConfigInfoList");
		}
	}
}
