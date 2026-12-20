using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.DataLogExperiment.ViewModels;

public class ModeSelectorCategoryWithAutoIDViewModel : INotifyPropertyChanged, IWeakEventListener
{
	private const string AutoIDStatusPropertyName = "AutoIDStatus";

	public const string IsConfigurationValidPropertyName = "IsConfigurationValid";

	private PortClaimerModel _portClaimerModel;

	private DatalogExpPortConfigInfo _portConfigModel;

	private string _autoIDStatus;

	public ModeSelectorCategory ModeSelectorCategory { get; set; }

	public string AutoIDStatus
	{
		get
		{
			return _autoIDStatus;
		}
		set
		{
			if (value != _autoIDStatus)
			{
				_autoIDStatus = value;
				NotifyPropertyChanged("AutoIDStatus");
			}
		}
	}

	public string DisplayName => ModeSelectorCategory.DisplayName;

	public bool IsConfigurationValid => _portConfigModel.ConfigurationIsOK;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public ModeSelectorCategoryWithAutoIDViewModel(DatalogExpPortConfigInfo portConfigModel, ModeSelectorCategory modeSelectorCategory)
	{
		_portConfigModel = portConfigModel;
		ModeSelectorCategory = modeSelectorCategory;
		_portClaimerModel = portConfigModel.PortClaimerModel;
		CalculateAutoIDStatus(null);
		PropertyChangedEventManager.AddListener(_portConfigModel, this, string.Empty);
	}

	public void CalculateAutoIDStatus(PortWithAutoIDViewModel portWithAutoIDViewModel)
	{
		string port = string.Empty;
		if (portWithAutoIDViewModel != null)
		{
			port = DatalogExpPortConfigInfo.AddLayerToPort(portWithAutoIDViewModel.Port);
		}
		AutoIDStatus = _portClaimerModel.IsHardwareAvailable(ModeSelectorCategory.PolyGroup, port);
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
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is DatalogExpPortConfigInfo)
		{
			ModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
		}
		return true;
	}

	private void ModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "IsValid":
		case "IsConflicting":
			NotifyPropertyChanged("IsConfigurationValid");
			break;
		}
	}
}
