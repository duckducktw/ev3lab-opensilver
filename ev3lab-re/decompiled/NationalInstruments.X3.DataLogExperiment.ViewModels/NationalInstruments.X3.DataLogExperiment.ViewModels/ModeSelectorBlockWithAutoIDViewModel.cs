using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.DataLogExperiment.ViewModels;

public class ModeSelectorBlockWithAutoIDViewModel : INotifyPropertyChanged, IWeakEventListener
{
	public const string IsConfigurationValidPropertyName = "IsConfigurationValid";

	private DatalogExpPortConfigInfo _portConfigModel;

	public ModeSelectorBlock ModeSelectorBlock { get; set; }

	public string DisplayName => ModeSelectorBlock.DisplayName;

	public bool IsConfigurationValid => _portConfigModel.ConfigurationIsOK;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public ModeSelectorBlockWithAutoIDViewModel(DatalogExpPortConfigInfo portConfigModel, ModeSelectorBlock modeSelectorBlock)
	{
		_portConfigModel = portConfigModel;
		ModeSelectorBlock = modeSelectorBlock;
		PropertyChangedEventManager.AddListener(_portConfigModel, this, string.Empty);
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
