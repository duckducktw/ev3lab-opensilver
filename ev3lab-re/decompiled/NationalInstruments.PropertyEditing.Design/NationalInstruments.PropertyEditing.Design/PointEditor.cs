using System;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.PropertyEditing.Design;

public class PointEditor : Control
{
	private double? _xValFromPoint;

	private double? _yValFromPoint;

	public static readonly DependencyProperty PointProperty = DependencyProperty.Register("Point", typeof(Point?), typeof(PointEditor), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is PointEditor pointEditor)
		{
			pointEditor.OnPointValueChanged();
		}
	})));

	public static readonly DependencyProperty PointXProperty = DependencyProperty.Register("PointX", typeof(double?), typeof(PointEditor), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is PointEditor pointEditor)
		{
			pointEditor.OnPointComponentChanged(e);
		}
	})));

	public static readonly DependencyProperty PointYProperty = DependencyProperty.Register("PointY", typeof(double?), typeof(PointEditor), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is PointEditor pointEditor)
		{
			pointEditor.OnPointComponentChanged(e);
		}
	})));

	public Point? Point
	{
		get
		{
			return (Point?)((DependencyObject)this).GetValue(PointProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PointProperty, (object)value);
		}
	}

	public double? PointX
	{
		get
		{
			return (double?)((DependencyObject)this).GetValue(PointXProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PointXProperty, (object)value);
		}
	}

	public double? PointY
	{
		get
		{
			return (double?)((DependencyObject)this).GetValue(PointYProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PointYProperty, (object)value);
		}
	}

	public PointEditor()
	{
		base.DefaultStyleKey = typeof(PointEditor);
	}

	private void OnPointComponentChanged(DependencyPropertyChangedEventArgs e)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (e.Property == PointXProperty && _xValFromPoint != (double?)e.NewValue)
		{
			flag = true;
		}
		if (e.Property == PointYProperty && _yValFromPoint != (double?)e.NewValue)
		{
			flag = true;
		}
		if (flag)
		{
			Point = new Point(PointX ?? 0.0, PointY ?? 0.0);
		}
	}

	private void OnPointValueChanged()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (!Point.HasValue)
		{
			_xValFromPoint = null;
			_yValFromPoint = null;
		}
		else
		{
			Point value = Point.Value;
			_xValFromPoint = value.X;
			Point value2 = Point.Value;
			_yValFromPoint = value2.Y;
		}
		PointX = _xValFromPoint;
		PointY = _yValFromPoint;
	}

	static PointEditor()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
	}
}
