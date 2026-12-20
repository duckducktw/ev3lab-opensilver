using System.ComponentModel;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class DataPointViewModel : INotifyPropertyChanged
{
	private const string ColumnWidthPropertyName = "ColumnWidth";

	private double _columnWidth;

	public DataPoint Point { get; set; }

	public double ColumnWidth
	{
		get
		{
			return _columnWidth;
		}
		set
		{
			if (value != _columnWidth)
			{
				_columnWidth = value;
				NotifyPropertyChanged("ColumnWidth");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
