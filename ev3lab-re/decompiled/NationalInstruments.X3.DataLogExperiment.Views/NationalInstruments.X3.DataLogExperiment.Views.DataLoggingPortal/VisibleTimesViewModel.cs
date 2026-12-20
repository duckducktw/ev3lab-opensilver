using System.ComponentModel;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public class VisibleTimesViewModel : INotifyPropertyChanged
{
	private const string ColumnWidthPropertyName = "ColumnWidth";

	private const string TextPropertyName = "Text";

	private const string IsEmptyPropertyName = "IsEmpty";

	private double _columnWidth;

	private string _text;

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

	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			if (value != _text)
			{
				_text = value;
				NotifyPropertyChanged("Text");
				NotifyPropertyChanged("IsEmpty");
			}
		}
	}

	public bool IsEmpty => string.IsNullOrWhiteSpace(Text);

	public event PropertyChangedEventHandler PropertyChanged;

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
