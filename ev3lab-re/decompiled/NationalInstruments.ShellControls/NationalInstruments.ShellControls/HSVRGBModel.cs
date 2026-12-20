using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Media;

namespace NationalInstruments.ShellControls;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "HSVRGB", Justification = "Matches HSV class declaration")]
public class HSVRGBModel : INotifyPropertyChanged
{
	private Color _color;

	private HSV _hsv;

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
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (value != _color)
			{
				Color color = _color;
				_color = value;
				RecalcHSVFromColor();
				NotifyColorChange(color);
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "HSV", Justification = "Matches HSV class declaration")]
	public HSV HSV
	{
		get
		{
			return _hsv;
		}
		set
		{
			if (value != _hsv)
			{
				HSV hsv = _hsv;
				_hsv = value;
				RecalcColorFromHSV();
				NotifyHSVChanged(hsv);
			}
		}
	}

	public double Hue
	{
		get
		{
			return _hsv.Hue;
		}
		set
		{
			if (_hsv.Hue != value)
			{
				HSV hsv = _hsv;
				_hsv.Hue = value;
				RecalcColorFromHSV();
				NotifyHSVChanged(hsv);
			}
		}
	}

	public double Saturation
	{
		get
		{
			return _hsv.Saturation;
		}
		set
		{
			if (_hsv.Saturation != value)
			{
				HSV hsv = _hsv;
				_hsv.Saturation = value;
				RecalcColorFromHSV();
				NotifyHSVChanged(hsv);
			}
		}
	}

	public double Value
	{
		get
		{
			return _hsv.Value;
		}
		set
		{
			if (_hsv.Value != value)
			{
				HSV hsv = _hsv;
				_hsv.Value = value;
				RecalcColorFromHSV();
				NotifyHSVChanged(hsv);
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
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (_color.R != value)
			{
				Color color = _color;
				_ = HSV;
				_color.R = value;
				RecalcHSVFromColor();
				NotifyColorChange(color);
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
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			if (_color.G != value)
			{
				Color color = _color;
				_color.G = value;
				RecalcHSVFromColor();
				NotifyColorChange(color);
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
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			if (_color.B != value)
			{
				Color color = _color;
				_color.B = value;
				RecalcHSVFromColor();
				NotifyColorChange(color);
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
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			if (_color.A != value)
			{
				Color color = _color;
				_color.A = value;
				RecalcHSVFromColor();
				NotifyColorChange(color);
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "c", Justification = "TODO")]
	public HSVRGBModel(Color c)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		_hsv = HSV.FromRGB(c);
		_color = c;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "hsv", Justification = "TODO")]
	public HSVRGBModel(HSV hsv)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		_hsv = hsv;
		_color = ColorExtensions.FromHSV(hsv, byte.MaxValue);
	}

	private void RecalcColorFromHSV()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Color val = ColorExtensions.FromHSV(HSV, Alpha);
		Color color = Color;
		val.A = color.A;
		if (val != Color)
		{
			Color color2 = Color;
			_color = val;
			NotifyColorChange(color2);
		}
	}

	private void RecalcHSVFromColor()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		HSV hSV = HSV.FromRGB(Color);
		if (hSV.Saturation == 0.0)
		{
			hSV.Hue = _hsv.Hue;
		}
		if (hSV != HSV)
		{
			HSV hsv = _hsv;
			_hsv = hSV;
			NotifyHSVChanged(hsv);
		}
	}

	private void NotifyColorChange(Color old)
	{
		if (old.R != Red)
		{
			NotifyPropertyChanged("Red");
		}
		if (old.G != Green)
		{
			NotifyPropertyChanged("Green");
		}
		if (old.B != Blue)
		{
			NotifyPropertyChanged("Blue");
		}
		if (old.A != Alpha)
		{
			NotifyPropertyChanged("Alpha");
		}
		NotifyPropertyChanged("Color");
	}

	private void NotifyHSVChanged(HSV old)
	{
		if (old.Hue != Hue)
		{
			NotifyPropertyChanged("Hue");
		}
		if (old.Saturation != Saturation)
		{
			NotifyPropertyChanged("Saturation");
		}
		if (old.Value != Value)
		{
			NotifyPropertyChanged("Value");
		}
		NotifyPropertyChanged("HSV");
	}

	private void NotifyPropertyChanged(string propName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}
}
