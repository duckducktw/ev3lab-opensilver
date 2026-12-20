using System.ComponentModel;
using System.Windows.Media;
using NationalInstruments.X3.DataLogExperiment.ViewModels;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class MultiPlotCursorData : INotifyPropertyChanged
{
	private const string ColorPropertyName = "Color";

	private const string NamePropertyName = "Name";

	private const string ValuePropertyName = "Value";

	private SolidColorBrush _color;

	private string _name;

	private string _value;

	public DatalogDataSetViewModel DatasetViewModel { get; set; }

	public string DatasetID => DatasetViewModel.ID;

	public SolidColorBrush Color
	{
		get
		{
			return _color;
		}
		set
		{
			_color = value;
			NotifyPropertyChanged("Color");
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			NotifyPropertyChanged("Name");
		}
	}

	public string Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
			NotifyPropertyChanged("Value");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public MultiPlotCursorData(DatalogDataSetViewModel datasetViewModel)
	{
		DatasetViewModel = datasetViewModel;
		Name = datasetViewModel.Name;
		Color = datasetViewModel.Color;
		Value = "-";
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
