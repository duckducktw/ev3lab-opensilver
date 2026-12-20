using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Media;

namespace NationalInstruments.ShellControls;

public class CheckableCommandParameter : ICheckableCommandParameter, IImageStateCommandParameter, INotifyPropertyChanged
{
	private object _parameter;

	private bool _isChecked;

	private ImageSource _largeImage;

	private ImageSource _smallImage;

	public object Parameter
	{
		get
		{
			return _parameter;
		}
		set
		{
			if (_parameter != value)
			{
				_parameter = value;
				OnPropertyChanged("Parameter");
			}
		}
	}

	public bool IsChecked
	{
		get
		{
			return _isChecked;
		}
		set
		{
			if (_isChecked != value)
			{
				_isChecked = value;
				OnPropertyChanged("IsChecked");
			}
		}
	}

	public ImageSource LargeImage
	{
		get
		{
			return _largeImage;
		}
		set
		{
			if (_largeImage != value)
			{
				_largeImage = value;
				OnPropertyChanged("LargeImage");
			}
		}
	}

	public ImageSource SmallImage
	{
		get
		{
			return _smallImage;
		}
		set
		{
			if (_smallImage != value)
			{
				_smallImage = value;
				OnPropertyChanged("SmallImage");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(PropertyChangedEventArgs ea)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, ea);
		}
	}

	private void OnPropertyChanged(string propertyName)
	{
		OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
	}
}
