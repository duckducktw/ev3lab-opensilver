using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.DataLogExperiment.DataServices;

namespace NationalInstruments.X3.DataLogExperiment.ViewModels;

public class DatalogDataSetViewModel : INotifyPropertyChanged, IWeakEventListener
{
	public const string HardwareIconPathPropertyName = "HardwareIconPath";

	public const string UnitsPropertyName = "Units";

	public const string SelectedUnitPropertyName = "SelectedUnit";

	public const string IDPropertyName = "ID";

	public const string NamePropertyName = "Name";

	public const string PortPropertyName = "Port";

	public const string SensorPropertyName = "Sensor";

	public const string ColorPropertyName = "Color";

	public const string PlotVisibilityPropertyName = "PlotVisibility";

	public const string IsSelectedPropertyName = "IsSelected";

	public const string UnitPropertyName = "Unit";

	public const string StartTimePropertyName = "StartTime";

	public const string SourcePropertyName = "Source";

	public const string VerticalAxisIDPropertyName = "VerticalAxisID";

	public const string FormulaPropertyName = "Formula";

	public const string DataPointsPropertyName = "DataPoints";

	public const string CurveFitPropertyName = "CurveFit";

	public const string PlotPointShapePropertyName = "PlotPointShape";

	public const string PencilPredictionIndexPropertyName = "PencilPredictionIndex";

	public const string OscilloscopeIndexPropertyName = "OscilloscopeIndex";

	public const string ReplaceDataPointsPropertyName = "ReplaceDataPoints";

	public IClient Client { get; set; }

	public DataLogExperimentViewModel DatalogExperimentViewModel { get; private set; }

	public DatalogDataSet DataLogDataSetModel { get; private set; }

	public Uri HardwareIconPath
	{
		get
		{
			switch (DataLogDataSetModel.Source)
			{
			case DataSetSource.Calculated:
				return new Uri("/NationalInstruments.X3.DataLogExperiment.Views;component/DataLoggingPortal/Resources/CalculatedDatasetIcon.png", UriKind.Relative);
			case DataSetSource.FormulaPrediction:
			case DataSetSource.PencilPrediction:
				return new Uri("/NationalInstruments.X3.DataLogExperiment.Views;component/DataLoggingPortal/Resources/PencilPredictionIcon.png", UriKind.Relative);
			default:
				if (!string.IsNullOrEmpty(DataLogDataSetModel.HardwareIconPath))
				{
					return Client.GetUriForFileRead(DataLogDataSetModel.HardwareIconPath);
				}
				return null;
			}
		}
	}

	public ReadOnlyCollection<string> Units => new ReadOnlyCollection<string>(DataLogDataSetModel.Units);

	public string SelectedUnit
	{
		get
		{
			return DataLogDataSetModel.SelectedUnit;
		}
		set
		{
			DatalogExperimentViewModel.ConvertDataSetUnits(ID, SelectedUnit, value);
		}
	}

	public string ID => DataLogDataSetModel.ID;

	public string Name
	{
		get
		{
			return DataLogDataSetModel.Name;
		}
		set
		{
			DatalogExperimentViewModel.ModifyDatasetName(DataLogDataSetModel, value);
		}
	}

	public string Port => DataLogDataSetModel.Port;

	public string Sensor => DataLogDataSetModel.Sensor;

	public SolidColorBrush Color
	{
		get
		{
			return ColorHelpers.ConvertHexStringToSolidColorBrush(DataLogDataSetModel.Color);
		}
		set
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			using IActiveTransaction activeTransaction = DataLogDataSetModel.TransactionManager.BeginTransaction("Change Plot Color", TransactionPurpose.User);
			string text = ((object)value.Color/*cast due to constrained. prefix*/).ToString();
			if (text != DataLogDataSetModel.Color)
			{
				DataLogDataSetModel.IsColorManuallyConfigured = true;
				DataLogDataSetModel.Color = text;
			}
			activeTransaction.Commit();
		}
	}

	public bool PlotVisibility
	{
		get
		{
			return !DataLogDataSetModel.PlotVisibility;
		}
		set
		{
			if (value != !DataLogDataSetModel.PlotVisibility)
			{
				DatalogExperimentViewModel.SetPlotVisibility(DataLogDataSetModel, !value);
			}
		}
	}

	public bool IsSelected => DataLogDataSetModel.IsSelected;

	public string Unit => DataLogDataSetModel.Unit;

	public string StartTime => DataLogDataSetModel.StartTime;

	public DataSetSource Source => DataLogDataSetModel.Source;

	public string VerticalAxisID => DataLogDataSetModel.VerticalAxisID;

	public string Formula => DataLogDataSetModel.Formula;

	public ReadOnlyCollection<Point> DataPoints => new ReadOnlyCollection<Point>(DataLogDataSetModel.DataPoints);

	public DatalogCurveFit CurveFit
	{
		get
		{
			return DataLogDataSetModel.CurveFit;
		}
		set
		{
			DataLogDataSetModel.CurveFit = value;
		}
	}

	public DatalogPointShape PlotPointShape
	{
		get
		{
			return DataLogDataSetModel.PlotPointShape;
		}
		set
		{
			using IActiveTransaction activeTransaction = DataLogDataSetModel.TransactionManager.BeginTransaction("Change PlotPointShape", TransactionPurpose.User);
			DataLogDataSetModel.PlotPointShape = value;
			activeTransaction.Commit();
		}
	}

	public int PencilPredictionIndex => DataLogDataSetModel.PencilPredictionIndex;

	public int OscilloscopeIndex => DataLogDataSetModel.OscilloscopeIndex;

	public string ToolTipDisplayName => DataLogDataSetModel.ToolTipDisplayName;

	public bool SupportsUnitConversion => DataLogDataSetModel.SupportsUnitConversion;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public DatalogDataSetViewModel(DatalogDataSet model, IClient client, DataLogExperimentViewModel datalogExperimentViewModel)
	{
		DataLogDataSetModel = model;
		Client = client;
		DatalogExperimentViewModel = datalogExperimentViewModel;
		PropertyChangedEventManager.AddListener(DataLogDataSetModel, this, string.Empty);
	}

	public void RemoveDataSet()
	{
		DatalogExperimentViewModel.RemoveDataSet(ID);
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
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is DatalogDataSet)
		{
			ModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
		}
		return true;
	}

	private void ModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "AddDataPoint":
			NotifyPropertyChanged("AddDataPoint");
			break;
		case "Color":
			NotifyPropertyChanged("Color");
			break;
		case "DataPoints":
			NotifyPropertyChanged("DataPoints");
			break;
		case "Formula":
			NotifyPropertyChanged("Formula");
			break;
		case "ID":
			NotifyPropertyChanged("ID");
			break;
		case "IsSelected":
			NotifyPropertyChanged("IsSelected");
			break;
		case "Name":
			NotifyPropertyChanged("Name");
			break;
		case "PlotVisibility":
			NotifyPropertyChanged("PlotVisibility");
			break;
		case "Port":
			NotifyPropertyChanged("Port");
			break;
		case "Sensor":
			NotifyPropertyChanged("Sensor");
			break;
		case "Source":
			NotifyPropertyChanged("Source");
			break;
		case "StartTime":
			NotifyPropertyChanged("StartTime");
			break;
		case "Unit":
			NotifyPropertyChanged("Unit");
			break;
		case "Units":
			NotifyPropertyChanged("Units");
			break;
		case "VerticalAxisID":
			NotifyPropertyChanged("VerticalAxisID");
			break;
		case "HardwareIconPath":
			NotifyPropertyChanged("HardwareIconPath");
			break;
		case "SelectedUnit":
			NotifyPropertyChanged("SelectedUnit");
			break;
		case "CurveFit":
			NotifyPropertyChanged("CurveFit");
			break;
		case "PlotPointShape":
			NotifyPropertyChanged("PlotPointShape");
			break;
		case "OscilloscopeIndex":
			NotifyPropertyChanged("OscilloscopeIndex");
			break;
		case "ReplaceDataPoints":
			NotifyPropertyChanged("ReplaceDataPoints");
			break;
		}
	}
}
