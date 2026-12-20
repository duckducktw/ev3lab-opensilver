using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Media;

namespace NationalInstruments.PropertyEditing.Design;

public class ColorModel : INotifyPropertyChanged
{
	private Color _color;

	public Color Color
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _color;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			if (value != _color)
			{
				Color color = _color;
				_color = value;
				if (color.R != value.R)
				{
					NotifyPropertyChanged("Red");
				}
				if (color.G != value.G)
				{
					NotifyPropertyChanged("Green");
				}
				if (color.B != value.B)
				{
					NotifyPropertyChanged("Blue");
				}
				if (color.A != value.A)
				{
					NotifyPropertyChanged("Alpha");
				}
				NotifyPropertyChanged("Color");
			}
		}
	}

	public byte Red
	{
		get
		{
			return _color.R;
		}
		set
		{
			if (_color.R != value)
			{
				_color.R = value;
				NotifyPropertyChanged("Red");
				NotifyPropertyChanged("Color");
			}
		}
	}

	public byte Green
	{
		get
		{
			return _color.G;
		}
		set
		{
			if (_color.G != value)
			{
				_color.G = value;
				NotifyPropertyChanged("Green");
				NotifyPropertyChanged("Color");
			}
		}
	}

	public byte Blue
	{
		get
		{
			return _color.B;
		}
		set
		{
			if (_color.B != value)
			{
				_color.B = value;
				NotifyPropertyChanged("Blue");
				NotifyPropertyChanged("Color");
			}
		}
	}

	public byte Alpha
	{
		get
		{
			return _color.A;
		}
		set
		{
			if (_color.A != value)
			{
				_color.A = value;
				NotifyPropertyChanged("Alpha");
				NotifyPropertyChanged("Color");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "c", Justification = "TODO")]
	public ColorModel(Color c)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_color = c;
	}

	private void NotifyPropertyChanged(string propName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}
}
