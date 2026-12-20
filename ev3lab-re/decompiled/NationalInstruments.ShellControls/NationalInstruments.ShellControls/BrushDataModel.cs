using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.ShellControls;

public sealed class BrushDataModel : INotifyPropertyChanged
{
	private ObservableCollection<GradientStopData> _gradientStops = new ObservableCollection<GradientStopData>();

	private double _radiusX;

	private double _radiusY;

	private double _centerX;

	private double _centerY;

	private double _gradientOriginX;

	private double _gradientOriginY;

	private double _startPointX;

	private double _startPointY;

	private double _endPointX;

	private double _endPointY;

	private Color _color = Colors.Black;

	private Visibility _gradientEditorVisibility;

	private Visibility _nullBrushEditorVisibility;

	public double RadiusX
	{
		get
		{
			return _radiusX;
		}
		set
		{
			if (_radiusX != value)
			{
				_radiusX = value;
				NotifyPropertyChanged("RadiusX");
			}
		}
	}

	public double RadiusY
	{
		get
		{
			return _radiusY;
		}
		set
		{
			if (_radiusY != value)
			{
				_radiusY = value;
				NotifyPropertyChanged("RadiusY");
			}
		}
	}

	public double GradientOriginX
	{
		get
		{
			return _gradientOriginX;
		}
		set
		{
			if (_gradientOriginX != value)
			{
				_gradientOriginX = value;
				NotifyPropertyChanged("GradientOriginX");
			}
		}
	}

	public double GradientOriginY
	{
		get
		{
			return _gradientOriginY;
		}
		set
		{
			if (_gradientOriginY != value)
			{
				_gradientOriginY = value;
				NotifyPropertyChanged("GradientOriginY");
			}
		}
	}

	public double CenterX
	{
		get
		{
			return _centerX;
		}
		set
		{
			if (_centerX != value)
			{
				_centerX = value;
				NotifyPropertyChanged("CenterX");
			}
		}
	}

	public double CenterY
	{
		get
		{
			return _centerY;
		}
		set
		{
			if (_centerY != value)
			{
				_centerY = value;
				NotifyPropertyChanged("CenterY");
			}
		}
	}

	public double StartPointX
	{
		get
		{
			return _startPointX;
		}
		set
		{
			if (_startPointX != value)
			{
				_startPointX = value;
				NotifyPropertyChanged("StartPointX");
			}
		}
	}

	public double StartPointY
	{
		get
		{
			return _startPointY;
		}
		set
		{
			if (_startPointY != value)
			{
				_startPointY = value;
				NotifyPropertyChanged("StartPointY");
			}
		}
	}

	public double EndPointX
	{
		get
		{
			return _endPointX;
		}
		set
		{
			if (_endPointX != value)
			{
				_endPointX = value;
				NotifyPropertyChanged("EndPointX");
			}
		}
	}

	public double EndPointY
	{
		get
		{
			return _endPointY;
		}
		set
		{
			if (_endPointY != value)
			{
				_endPointY = value;
				NotifyPropertyChanged("EndPointY");
			}
		}
	}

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

	public Visibility GradientEditorVisibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _gradientEditorVisibility;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if (_gradientEditorVisibility != value)
			{
				_gradientEditorVisibility = value;
				NotifyPropertyChanged("GradientEditorVisibility");
			}
		}
	}

	public Visibility NullBrushEditorVisibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _nullBrushEditorVisibility;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if (_nullBrushEditorVisibility != value)
			{
				_nullBrushEditorVisibility = value;
				NotifyPropertyChanged("NullBrushEditorVisibility");
			}
		}
	}

	public ObservableCollection<GradientStopData> GradientStops => _gradientStops;

	public event PropertyChangedEventHandler PropertyChanged;

	private void InitGradientStops(GradientBrush src)
	{
		GradientStops.Clear();
		foreach (GradientStop item in (PresentationFrameworkCollection<GradientStop>)(object)src.GradientStops)
		{
			GradientStops.Add(new GradientStopData(item));
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "b", Justification = "TODO")]
	public void Init(Brush b)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		if (b is SolidColorBrush)
		{
			Color = ((SolidColorBrush)b).Color;
		}
		else if (b is LinearGradientBrush)
		{
			LinearGradientBrush val = (LinearGradientBrush)b;
			Point startPoint = val.StartPoint;
			StartPointX = startPoint.X;
			Point startPoint2 = val.StartPoint;
			StartPointY = startPoint2.Y;
			Point endPoint = val.EndPoint;
			EndPointX = endPoint.X;
			Point endPoint2 = val.EndPoint;
			EndPointY = endPoint2.Y;
		}
		else if (b is RadialGradientBrush)
		{
			RadialGradientBrush val2 = (RadialGradientBrush)b;
			Point center = val2.Center;
			CenterX = center.X;
			Point center2 = val2.Center;
			CenterY = center2.Y;
			Point gradientOrigin = val2.GradientOrigin;
			GradientOriginX = gradientOrigin.X;
			Point gradientOrigin2 = val2.GradientOrigin;
			GradientOriginY = gradientOrigin2.Y;
			RadiusX = val2.RadiusX;
			RadiusY = val2.RadiusY;
		}
		if (b is GradientBrush)
		{
			InitGradientStops((GradientBrush)b);
		}
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "b", Justification = "TODO")]
	public Brush Instance(BrushType b)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		switch (b)
		{
		case BrushType.SolidColorBrush:
			return (Brush)new SolidColorBrush(Color);
		case BrushType.RadialGradientBrush:
		{
			RadialGradientBrush val2 = new RadialGradientBrush();
			val2.Center = new Point(CenterX, CenterY);
			val2.GradientOrigin = new Point(GradientOriginX, GradientOriginY);
			val2.RadiusX = RadiusX;
			val2.RadiusY = RadiusY;
			CopyGradientStops((GradientBrush)(object)val2);
			return (Brush)(object)val2;
		}
		case BrushType.LinearGradientBrush:
		{
			LinearGradientBrush val = new LinearGradientBrush();
			val.StartPoint = new Point(StartPointX, StartPointY);
			val.EndPoint = new Point(EndPointX, EndPointY);
			CopyGradientStops((GradientBrush)(object)val);
			return (Brush)(object)val;
		}
		case BrushType.None:
			return null;
		default:
			throw new NotSupportedException("bad brush type");
		}
	}

	private void CopyGradientStops(GradientBrush dest)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		GradientStopCollection val = new GradientStopCollection();
		foreach (GradientStopData gradientStop in _gradientStops)
		{
			GradientStop val2 = new GradientStop();
			val2.Offset = gradientStop.Offset;
			val2.Color = gradientStop.Color;
			((PresentationFrameworkCollection<GradientStop>)(object)val).Add(val2);
		}
		dest.GradientStops = val;
	}

	public BrushDataModel()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
