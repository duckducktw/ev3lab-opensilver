using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Media;

namespace NationalInstruments.ShellControls;

public class GradientStopData : INotifyPropertyChanged
{
	private double _offset;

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
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (_color != value)
			{
				_color = value;
				NotifyPropertyChanged("Color");
			}
		}
	}

	public double Offset
	{
		get
		{
			return _offset;
		}
		set
		{
			if (_offset != value)
			{
				value.Verify(!double.IsNaN(value), ExceptionGenerator.Argument, "value");
				_offset = value;
				NotifyPropertyChanged("Offset");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	public GradientStopData(GradientStop src)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		_offset = src.Offset;
		_color = src.Color;
	}

	public GradientStopData()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		_offset = 0.0;
		_color = Colors.Black;
	}

	protected void NotifyPropertyChanged(string info)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(info));
		}
	}
}
