using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.PropertyEditing.Design;

public class RotationAngle : Control
{
	private bool _mouseDown;

	private Line _lineObj;

	private RotateTransform _rotTrans;

	private ScaleTransform _rotScale;

	public static readonly DependencyProperty RotAngleProperty = DependencyProperty.Register("RotAngle", typeof(double), typeof(RotationAngle), new PropertyMetadata((PropertyChangedCallback)RotAngleChanged));

	public double RotAngle
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RotAngleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RotAngleProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler ValueChangedEvent;

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private static void RotAngleChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		if (((RotationAngle)sender)._rotTrans != null)
		{
			((RotationAngle)sender)._rotTrans.Angle = (double)args.NewValue;
		}
		((RotationAngle)sender).OnValueChangedEvent(new EventArgs());
	}

	protected void OnValueChangedEvent(EventArgs e)
	{
		if (ValueChangedEvent != null)
		{
			ValueChangedEvent(this, e);
		}
	}

	public RotationAngle()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(RotationAngle);
		((FrameworkElement)this).SizeChanged += OnSizeChanged;
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		if (!e.Handled)
		{
			_mouseDown = true;
			e.Handled = true;
			((Control)this).Focus();
			((UIElement)this).CaptureMouse();
		}
	}

	protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonUp(e);
		if (!e.Handled)
		{
			e.Handled = true;
			_mouseDown = false;
			((UIElement)this).ReleaseMouseCapture();
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		if (!_mouseDown)
		{
			return;
		}
		Point position = e.GetPosition((UIElement)(object)this);
		Size renderSize = ((UIElement)this).RenderSize;
		double num = position.X - renderSize.Width / 2.0;
		double num2 = position.Y - renderSize.Height / 2.0;
		double num3;
		if (num == 0.0 && num2 < 0.0)
		{
			num3 = 270.0;
		}
		else if (num == 0.0 && num2 > 0.0)
		{
			num3 = 90.0;
		}
		else if (num == 0.0 && num2 == 0.0)
		{
			num3 = 0.0;
		}
		else
		{
			num3 = 180.0 / Math.PI * Math.Atan(num2 / num);
			if (num < 0.0)
			{
				num3 += 180.0;
			}
			else if (num > 0.0 && num2 < 0.0)
			{
				num3 += 360.0;
			}
		}
		if (num3 == 360.0)
		{
			num3 = 0.0;
		}
		RotAngle = num3;
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (_lineObj != null && !double.IsNaN(((FrameworkElement)this).Width) && !double.IsNaN(((FrameworkElement)this).Height))
		{
			_lineObj.X1 = ((FrameworkElement)this).Width * 0.6;
			_lineObj.X2 = ((FrameworkElement)this).Width;
			Line lineObj = _lineObj;
			double y = (_lineObj.Y2 = ((FrameworkElement)this).Height / 2.0);
			lineObj.Y1 = y;
			if (_rotScale != null)
			{
				_rotScale.ScaleY = ((FrameworkElement)this).Height / ((FrameworkElement)this).Width;
			}
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		_rotTrans = (RotateTransform)base.GetTemplateChild("_rotTransform");
		_lineObj = (Line)base.GetTemplateChild("RotLine");
		_rotScale = (ScaleTransform)base.GetTemplateChild("_rotScale");
		if (_lineObj != null && !double.IsNaN(((FrameworkElement)this).Width) && !double.IsNaN(((FrameworkElement)this).Height))
		{
			_lineObj.X1 = ((FrameworkElement)this).Width * 0.6;
			_lineObj.X2 = ((FrameworkElement)this).Width;
			Line lineObj = _lineObj;
			double y = (_lineObj.Y2 = ((FrameworkElement)this).Height / 2.0);
			lineObj.Y1 = y;
		}
	}

	static RotationAngle()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
