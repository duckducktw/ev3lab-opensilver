using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.DataLogExperiment.ViewModels;

public class PortWithAutoIDViewModel : INotifyPropertyChanged, IWeakEventListener
{
	private const string AutoIDStatusPropertyName = "AutoIDStatus";

	public const string IsConfigurationValidPropertyName = "IsConfigurationValid";

	private PortClaimerModel _portClaimerModel;

	private DatalogExpPortConfigInfo _portConfigModel;

	private string _autoIDStatus;

	public string Port { get; set; }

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

	public string DisplayName => Port;

	public bool IsConflict => AutoIDStatus == "Conflict";

	public bool IsConfigurationValid => _portConfigModel.ConfigurationIsOK;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public PortWithAutoIDViewModel(DatalogExpPortConfigInfo portConfigModel, string port)
	{
		_portConfigModel = portConfigModel;
		Port = PortClaimerModel.GetPorts(port);
		_portClaimerModel = portConfigModel.PortClaimerModel;
		CalculateAutoIDStatus(null);
		PropertyChangedEventManager.AddListener(_portConfigModel, this, string.Empty);
	}

	public void CalculateAutoIDStatus(ModeSelectorCategoryWithAutoIDViewModel modeSelectorCategoryWithAutoIDViewModel)
	{
		if (modeSelectorCategoryWithAutoIDViewModel != null)
		{
			AutoIDStatus = _portClaimerModel.IsHardwareAvailable(modeSelectorCategoryWithAutoIDViewModel.ModeSelectorCategory.PolyGroup, DatalogExpPortConfigInfo.AddLayerToPort(Port));
		}
		else
		{
			AutoIDStatus = "Unknown";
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
