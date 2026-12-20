using System.ComponentModel;
using System.Windows.Media;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class EnumAdornerViewModel : INotifyPropertyChanged
{
	protected string _name;

	private bool _isBoolean;

	private bool _ignoreImageAdorner;

	protected ImageSource _imageSource;

	protected string _value;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (!(value == _name))
			{
				_name = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public bool IsBoolean
	{
		get
		{
			return _isBoolean;
		}
		set
		{
			if (value != _isBoolean)
			{
				_isBoolean = value;
				OnPropertyChanged("IsBoolean");
			}
		}
	}

	public bool IgnoreImageAdorner
	{
		get
		{
			return _ignoreImageAdorner;
		}
		set
		{
			if (value != _ignoreImageAdorner)
			{
				_ignoreImageAdorner = value;
				OnPropertyChanged("IgnoreImageAdorner");
			}
		}
	}

	public ImageSource ImageSource
	{
		get
		{
			return _imageSource;
		}
		set
		{
			if (value != _imageSource)
			{
				_imageSource = value;
				OnPropertyChanged("ImageSource");
			}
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
			if (!(value == _value))
			{
				_value = value;
				OnPropertyChanged("Value");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public EnumAdornerViewModel(string value, string name, ImageSource imageSource, bool isBoolean, bool ignoreImageAdorner)
	{
		Value = value;
		Name = name;
		ImageSource = imageSource;
		IgnoreImageAdorner = ignoreImageAdorner;
		IsBoolean = isBoolean;
	}

	public void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
