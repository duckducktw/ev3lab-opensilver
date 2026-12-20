using System.ComponentModel;

namespace NationalInstruments.X3.X3VI.Design.View.MyBlockBuilder;

public class MyBlockBuilderAdornerPopupViewModel : INotifyPropertyChanged
{
	public const string NamePropertyName = "Name";

	public const string ImagePathPropertyName = "ImagePath";

	public const string AdornerPopupTypePropertyName = "AdornerPopupType";

	private string _name;

	private string _imagePath;

	private MyBlockAdornerPopupType _adornerPopupType;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (!(_name == value))
			{
				_name = value;
				RaisePropertyChanged("Name");
			}
		}
	}

	public string ImagePath
	{
		get
		{
			return _imagePath;
		}
		set
		{
			if (!(_imagePath == value))
			{
				_imagePath = value;
				RaisePropertyChanged("ImagePath");
			}
		}
	}

	public MyBlockAdornerPopupType AdornerPopupType
	{
		get
		{
			return _adornerPopupType;
		}
		set
		{
			if (_adornerPopupType != value)
			{
				_adornerPopupType = value;
				RaisePropertyChanged("AdornerPopupType");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
