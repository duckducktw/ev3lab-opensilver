using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.ShellControls;

public partial class ColorPicker : UserControl
{
	private bool _tracking;

	private HSVRGBModel _colorModel;

	public static readonly DependencyProperty ColorProperty = DependencyProperty.Register("Color", typeof(Color), typeof(ColorPicker), new PropertyMetadata((object)Colors.Black, (PropertyChangedCallback)OnColorChanged));

	private bool _continuousUpdate;









	public Color Color
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(ColorProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ColorProperty, (object)value);
		}
	}

	public bool ContinuousUpdate
	{
		get
		{
			return _continuousUpdate;
		}
		set
		{
			_continuousUpdate = value;
		}
	}

	public ColorPicker()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		_colorModel = new HSVRGBModel(Color.FromArgb(byte.MaxValue, (byte)0, (byte)82, (byte)220));
		_colorModel.Color = Colors.Black;
		_colorModel.PropertyChanged += OnColorModelChanged;
		((FrameworkElement)LayoutRoot).DataContext = _colorModel;
	}

	private static void OnColorChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		ColorPicker colorPicker = (ColorPicker)(object)sender;
		colorPicker.HandleUpdateFromColor();
	}

	private void HandleUpdateFromColor()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (Color != _colorModel.Color)
		{
			_colorModel.PropertyChanged -= OnColorModelChanged;
			_colorModel.Color = Color;
			_colorModel.PropertyChanged += OnColorModelChanged;
		}
	}

	private void OnColorModelChanged(object sender, PropertyChangedEventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (e.PropertyName == "Color" && Color != _colorModel.Color)
		{
			Color = _colorModel.Color;
		}
	}

	private void UpdateDuringDrag(Point pt, bool isDrop)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		double xPercentFromPoint = OperationArea.GetXPercentFromPoint(pt);
		double yPercentFromPoint = OperationArea.GetYPercentFromPoint(pt);
		xPercentFromPoint = MathExtensions.Pin(xPercentFromPoint, 0.0, 1.0);
		yPercentFromPoint = MathExtensions.Pin(yPercentFromPoint, 0.0, 1.0);
		if (ContinuousUpdate || isDrop)
		{
			HSV hsv = new HSV(_colorModel.Hue, xPercentFromPoint, 1.0 - yPercentFromPoint);
			_colorModel.Color = ColorExtensions.FromHSV(hsv, _colorModel.Alpha);
		}
		else
		{
			PercentCanvas.SetXPercent((DependencyObject)(object)TempPositionIndicator, xPercentFromPoint);
			PercentCanvas.SetYPercent((DependencyObject)(object)TempPositionIndicator, yPercentFromPoint);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Point GetPositionWorkAround(MouseEventArgs e, FrameworkElement forWho)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((UIElement)null);
		GeneralTransform inverse = ((UIElement)forWho).TransformToVisual((UIElement)null).Inverse;
		return inverse.Transform(position);
	}

	private void OnOperateClick(object sender, MouseButtonEventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (((UIElement)OperationArea).CaptureMouse())
		{
			_tracking = true;
			Point positionWorkAround = GetPositionWorkAround((MouseEventArgs)(object)e, (FrameworkElement)(object)OperationArea);
			UpdateDuringDrag(positionWorkAround, isDrop: false);
			if (!ContinuousUpdate)
			{
				((UIElement)TempPositionIndicator).Visibility = (Visibility)0;
			}
		}
	}

	private void OnOperateMove(object sender, MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (_tracking)
		{
			Point positionWorkAround = GetPositionWorkAround(e, (FrameworkElement)(object)OperationArea);
			UpdateDuringDrag(positionWorkAround, isDrop: false);
		}
	}

	private void OnOperateEnd(object sender, MouseButtonEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (_tracking)
		{
			Point positionWorkAround = GetPositionWorkAround((MouseEventArgs)(object)e, (FrameworkElement)(object)OperationArea);
			UpdateDuringDrag(positionWorkAround, isDrop: true);
			((UIElement)TempPositionIndicator).Visibility = (Visibility)1;
			((UIElement)OperationArea).ReleaseMouseCapture();
			_tracking = false;
		}
	}

	private void OnColorRampClick(object sender, MouseButtonEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Rectangle val = (Rectangle)((sender is Rectangle) ? sender : null);
		Point positionWorkAround = GetPositionWorkAround((MouseEventArgs)(object)e, (FrameworkElement)(object)val);
		Size renderSize = ((UIElement)val).RenderSize;
		double value = (renderSize.Height - positionWorkAround.Y) * (((RangeBase)ColorRamp).Maximum - ((RangeBase)ColorRamp).Minimum) / renderSize.Height;
		((RangeBase)ColorRamp).Value = value;
	}

	[DebuggerNonUserCode]
	static ColorPicker()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
	}
}
