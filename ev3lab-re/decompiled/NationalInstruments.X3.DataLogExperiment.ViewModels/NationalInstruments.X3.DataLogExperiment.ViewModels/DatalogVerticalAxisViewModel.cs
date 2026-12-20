using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.DataLogExperiment.ViewModels;

public class DatalogVerticalAxisViewModel : INotifyPropertyChanged, IWeakEventListener
{
	public const string IsAutoScalePropertyName = "IsAutoScale";

	public const string HardwareIconPathPropertyName = "HardwareIconPath";

	public const string PortPropertyName = "Port";

	public const string TriggerColorPropertyName = "TriggerColor";

	public const string TriggerLockPropertyName = "TriggerLock";

	public const string IsTrigger0EnabledPropertyName = "IsTrigger0Enabled";

	public const string IsTrigger1EnabledPropertyName = "IsTrigger1Enabled";

	public const string Trigger0ValuePropertyName = "Trigger0Value";

	public const string Trigger1ValuePropertyName = "Trigger1Value";

	public const string IsZone0EnabledPropertyName = "IsZone0Enabled";

	public const string IsZone1EnabledPropertyName = "IsZone1Enabled";

	public const string IsZone2EnabledPropertyName = "IsZone2Enabled";

	public const string Zone0VINamePropertyName = "Zone0VIName";

	public const string Zone1VINamePropertyName = "Zone1VIName";

	public const string Zone2VINamePropertyName = "Zone2VIName";

	public const string EnabledZoneSymbol0PropertyName = "EnabledZoneSymbol0";

	public const string EnabledZoneSymbol1PropertyName = "EnabledZoneSymbol1";

	public const string EnabledZoneSymbol2PropertyName = "EnabledZoneSymbol2";

	public const string ShowEnabledTriggersPropertyName = "ShowEnabledTriggers";

	public const string IDPropertyName = "ID";

	public const string UnitPropertyName = "Unit";

	public const string LabelPropertyName = "Label";

	public const string OrientationPropertyName = "Orientation";

	public const string RangePropertyName = "Range";

	public const string IsSelectedPropertyName = "IsSelected";

	public const string NamePropertyName = "Name";

	public const string ModePropertyName = "Mode";

	public const string BlockDefinitionPropertyName = "BlockDefinition";

	public const string IsCalculatedAxisPropertyName = "IsCalculatedAxis";

	private bool _showEnabledTriggers;

	public DatalogVerticalAxisModel DatalogVerticalAxisModel { get; set; }

	public DataLogExperimentDataService DatalogExperimentModel { get; set; }

	private IClient Client { get; set; }

	public bool IsAutoScale => DatalogVerticalAxisModel.IsAutoScale;

	public Uri HardwareIconPath
	{
		get
		{
			if (DatalogVerticalAxisModel.IsCalculatedAxis)
			{
				return new Uri("/NationalInstruments.X3.DataLogExperiment.Views;component/DataLoggingPortal/Resources/CalculatedAxisIcon.png", UriKind.Relative);
			}
			if (DatalogVerticalAxisModel.IsGenericAxis)
			{
				return new Uri("/NationalInstruments.X3.DataLogExperiment.Views;component/DataLoggingPortal/Resources/GenericAxisIcon.png", UriKind.Relative);
			}
			if (!string.IsNullOrEmpty(DatalogVerticalAxisModel.HardwareIconPath))
			{
				return Client.GetUriForFileRead(DatalogVerticalAxisModel.HardwareIconPath);
			}
			return null;
		}
	}

	public string Port => PortClaimerModel.GetPorts(DatalogVerticalAxisModel.Port);

	public SolidColorBrush TriggerColor => ColorHelpers.ConvertHexStringToSolidColorBrush(DatalogVerticalAxisModel.Color);

	public bool TriggerLock
	{
		get
		{
			return DatalogVerticalAxisModel.TriggerLock;
		}
		set
		{
			if (value != DatalogVerticalAxisModel.TriggerLock)
			{
				DatalogVerticalAxisModel.TriggerLock = value;
			}
		}
	}

	public bool IsTrigger0Enabled => DatalogVerticalAxisModel.IsTrigger0Enabled;

	public bool IsTrigger1Enabled => DatalogVerticalAxisModel.IsTrigger1Enabled;

	public double Trigger0Value
	{
		get
		{
			return DatalogVerticalAxisModel.Trigger0Value;
		}
		set
		{
			using IActiveTransaction activeTransaction = DatalogVerticalAxisModel.TransactionManager.BeginTransaction("Change Trigger0Value", TransactionPurpose.User);
			DatalogVerticalAxisModel.Trigger0Value = value;
			activeTransaction.Commit();
		}
	}

	public double Trigger1Value
	{
		get
		{
			return DatalogVerticalAxisModel.Trigger1Value;
		}
		set
		{
			using IActiveTransaction activeTransaction = DatalogVerticalAxisModel.TransactionManager.BeginTransaction("Change Trigger1Value", TransactionPurpose.User);
			DatalogVerticalAxisModel.Trigger1Value = value;
			activeTransaction.Commit();
		}
	}

	public bool IsZone0Enabled
	{
		get
		{
			return DatalogVerticalAxisModel.IsZone0Enabled;
		}
		set
		{
			DatalogVerticalAxisModel.IsZone0Enabled = value;
		}
	}

	public bool IsZone1Enabled
	{
		get
		{
			return DatalogVerticalAxisModel.IsZone1Enabled;
		}
		set
		{
			DatalogVerticalAxisModel.IsZone1Enabled = value;
		}
	}

	public bool IsZone2Enabled
	{
		get
		{
			return DatalogVerticalAxisModel.IsZone2Enabled;
		}
		set
		{
			DatalogVerticalAxisModel.IsZone2Enabled = value;
		}
	}

	public string Zone0VIName => DatalogVerticalAxisModel.Zone0VIName;

	public string Zone1VIName => DatalogVerticalAxisModel.Zone1VIName;

	public string Zone2VIName => DatalogVerticalAxisModel.Zone2VIName;

	public string EnabledZoneSymbol0 => DatalogVerticalAxisModel.EnabledZoneSymbol0;

	public string EnabledZoneSymbol1 => DatalogVerticalAxisModel.EnabledZoneSymbol1;

	public string EnabledZoneSymbol2 => DatalogVerticalAxisModel.EnabledZoneSymbol2;

	public bool ShowEnabledTriggers
	{
		get
		{
			return _showEnabledTriggers;
		}
		set
		{
			if (value != _showEnabledTriggers)
			{
				_showEnabledTriggers = value;
				NotifyPropertyChanged("ShowEnabledTriggers");
			}
		}
	}

	public string ID
	{
		get
		{
			return DatalogVerticalAxisModel.ID;
		}
		set
		{
			DatalogVerticalAxisModel.ID = value;
		}
	}

	public string Unit
	{
		get
		{
			return DatalogVerticalAxisModel.Unit;
		}
		set
		{
			DatalogVerticalAxisModel.Unit = value;
		}
	}

	public string Label
	{
		get
		{
			return DatalogVerticalAxisModel.Label;
		}
		set
		{
			DatalogVerticalAxisModel.Label = value;
		}
	}

	public Orientation Orientation
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return DatalogVerticalAxisModel.Orientation;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			DatalogVerticalAxisModel.Orientation = value;
		}
	}

	public Range<double> Range
	{
		get
		{
			return new Range<double>(DatalogVerticalAxisModel.Range.Item1, DatalogVerticalAxisModel.Range.Item2);
		}
		set
		{
			using IActiveTransaction transaction = ((DatalogVerticalAxisModel.TransactionManager != null && DatalogVerticalAxisModel.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? DatalogVerticalAxisModel.TransactionManager.BeginTransaction("Change axis range", TransactionPurpose.User) : null);
			DatalogVerticalAxisModel.Range = new Tuple<double, double>(value.Minimum, value.Maximum);
			transaction.CheckNullCommit();
		}
	}

	public bool IsSelected
	{
		get
		{
			return DatalogVerticalAxisModel.IsSelected;
		}
		set
		{
			DatalogVerticalAxisModel.IsSelected = value;
		}
	}

	public string Name
	{
		get
		{
			return DatalogVerticalAxisModel.Name;
		}
		set
		{
			DatalogVerticalAxisModel.Name = value;
		}
	}

	public string Mode => DatalogVerticalAxisModel.Mode;

	public BlockDefinition BlockDefinition => DatalogVerticalAxisModel.BlockDefinition;

	public bool IsCalculatedAxis
	{
		get
		{
			return DatalogVerticalAxisModel.IsCalculatedAxis;
		}
		set
		{
			DatalogVerticalAxisModel.IsCalculatedAxis = value;
		}
	}

	public double FitToScaleMin => DatalogVerticalAxisModel.FitToScaleMin;

	public double FitToScaleMax => DatalogVerticalAxisModel.FitToScaleMax;

	public string ToolTipDisplayName => DatalogVerticalAxisModel.ToolTipDisplayName;

	public bool IsGenericAxis => DatalogVerticalAxisModel.IsGenericAxis;

	public bool UsingBlockShortDisplayName => DatalogVerticalAxisModel.UsingBlockShortDisplayName;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public DatalogVerticalAxisViewModel(DatalogVerticalAxisModel datalogVerticalAxisModel, DataLogExperimentDataService datalogExperimentModel, IClient client)
	{
		DatalogVerticalAxisModel = datalogVerticalAxisModel;
		DatalogExperimentModel = datalogExperimentModel;
		Client = client;
		ShowEnabledTriggers = true;
		PropertyChangedEventManager.AddListener(DatalogVerticalAxisModel, this, string.Empty);
	}

	public void ToggleAxisScaleFit(bool isAutoScale, Range<double> range)
	{
		using IActiveTransaction transaction = ((DatalogVerticalAxisModel.TransactionManager != null && DatalogVerticalAxisModel.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? DatalogVerticalAxisModel.TransactionManager.BeginTransaction("Change axis range", TransactionPurpose.User) : null);
		DatalogVerticalAxisModel.Range = new Tuple<double, double>(range.Minimum, range.Maximum);
		DatalogVerticalAxisModel.IsAutoScale = isAutoScale;
		transaction.CheckNullCommit();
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
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is DatalogVerticalAxisModel)
		{
			ModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
		}
		return true;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void ModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "IsTrigger0Enabled":
			NotifyPropertyChanged("IsTrigger0Enabled");
			break;
		case "IsTrigger1Enabled":
			NotifyPropertyChanged("IsTrigger1Enabled");
			break;
		case "Trigger0Value":
			NotifyPropertyChanged("Trigger0Value");
			break;
		case "Trigger1Value":
			NotifyPropertyChanged("Trigger1Value");
			break;
		case "IsZone0Enabled":
			NotifyPropertyChanged("IsZone0Enabled");
			break;
		case "IsZone1Enabled":
			NotifyPropertyChanged("IsZone1Enabled");
			break;
		case "IsZone2Enabled":
			NotifyPropertyChanged("IsZone2Enabled");
			break;
		case "Zone0VIName":
			NotifyPropertyChanged("Zone0VIName");
			break;
		case "Zone1VIName":
			NotifyPropertyChanged("Zone1VIName");
			break;
		case "Zone2VIName":
			NotifyPropertyChanged("Zone2VIName");
			break;
		case "EnabledZoneSymbol0":
			NotifyPropertyChanged("EnabledZoneSymbol0");
			break;
		case "EnabledZoneSymbol1":
			NotifyPropertyChanged("EnabledZoneSymbol1");
			break;
		case "EnabledZoneSymbol2":
			NotifyPropertyChanged("EnabledZoneSymbol2");
			break;
		case "TriggerLock":
			NotifyPropertyChanged("TriggerLock");
			break;
		case "Unit":
			NotifyPropertyChanged("Unit");
			break;
		case "ID":
			NotifyPropertyChanged("ID");
			break;
		case "Range":
			NotifyPropertyChanged("Range");
			break;
		case "Name":
			NotifyPropertyChanged("Name");
			break;
		case "Orientation":
			NotifyPropertyChanged("Orientation");
			break;
		case "HardwareIconPath":
			NotifyPropertyChanged("HardwareIconPath");
			break;
		case "Color":
			NotifyPropertyChanged("TriggerColor");
			break;
		case "IsAutoScale":
			NotifyPropertyChanged("IsAutoScale");
			break;
		case "IsCalculatedAxis":
			NotifyPropertyChanged("IsCalculatedAxis");
			break;
		case "IsSelected":
			NotifyPropertyChanged("IsSelected");
			break;
		case "Mode":
			NotifyPropertyChanged("Mode");
			break;
		case "BlockDefinition":
			NotifyPropertyChanged("BlockDefinition");
			break;
		}
	}
}
