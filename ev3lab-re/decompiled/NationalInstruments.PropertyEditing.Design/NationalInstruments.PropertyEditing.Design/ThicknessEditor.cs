using System;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.PropertyEditing.Design;

public class ThicknessEditor : Control
{
	private double? _leftFromThickness;

	private double? _rightFromThickness;

	private double? _topFromThickness;

	private double? _bottomFromThickness;

	public static readonly DependencyProperty ThicknessValueProperty = DependencyProperty.Register("ThicknessValue", typeof(Thickness?), typeof(ThicknessEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is ThicknessEditor thicknessEditor)
		{
			thicknessEditor.HandleValueChanged();
		}
	})));

	public static readonly DependencyProperty LeftProperty = DependencyProperty.Register("Left", typeof(double?), typeof(ThicknessEditor), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleComponentChanged));

	public static readonly DependencyProperty TopProperty = DependencyProperty.Register("Top", typeof(double?), typeof(ThicknessEditor), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleComponentChanged));

	public static readonly DependencyProperty RightProperty = DependencyProperty.Register("Right", typeof(double?), typeof(ThicknessEditor), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleComponentChanged));

	public static readonly DependencyProperty BottomProperty = DependencyProperty.Register("Bottom", typeof(double?), typeof(ThicknessEditor), new PropertyMetadata((object)null, (PropertyChangedCallback)HandleComponentChanged));

	public Thickness? ThicknessValue
	{
		get
		{
			return (Thickness?)((DependencyObject)this).GetValue(ThicknessValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ThicknessValueProperty, (object)value);
		}
	}

	public double? Left
	{
		get
		{
			return (double?)((DependencyObject)this).GetValue(LeftProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LeftProperty, (object)value);
		}
	}

	public double? Top
	{
		get
		{
			return (double?)((DependencyObject)this).GetValue(TopProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TopProperty, (object)value);
		}
	}

	public double? Right
	{
		get
		{
			return (double?)((DependencyObject)this).GetValue(RightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RightProperty, (object)value);
		}
	}

	public double? Bottom
	{
		get
		{
			return (double?)((DependencyObject)this).GetValue(BottomProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BottomProperty, (object)value);
		}
	}

	public ThicknessEditor()
	{
		base.DefaultStyleKey = typeof(ThicknessEditor);
	}

	public void HandleValueChanged()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (!ThicknessValue.HasValue)
		{
			_leftFromThickness = null;
			_rightFromThickness = null;
			_bottomFromThickness = null;
			_topFromThickness = null;
		}
		else
		{
			Thickness value = ThicknessValue.Value;
			_leftFromThickness = value.Left;
			Thickness value2 = ThicknessValue.Value;
			_rightFromThickness = value2.Right;
			Thickness value3 = ThicknessValue.Value;
			_bottomFromThickness = value3.Bottom;
			Thickness value4 = ThicknessValue.Value;
			_topFromThickness = value4.Top;
		}
		Left = _leftFromThickness;
		Right = _rightFromThickness;
		Bottom = _bottomFromThickness;
		Top = _topFromThickness;
	}

	private static void HandleComponentChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is ThicknessEditor thicknessEditor)
		{
			thicknessEditor.OnComponentChanged(e);
		}
	}

	private void OnComponentChanged(DependencyPropertyChangedEventArgs e)
	{
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (e.Property == LeftProperty)
		{
			flag = (double?)e.NewValue != _leftFromThickness;
		}
		else if (e.Property == RightProperty)
		{
			flag = (double?)e.NewValue != _rightFromThickness;
		}
		else if (e.Property == TopProperty)
		{
			flag = (double?)e.NewValue != _topFromThickness;
		}
		else if (e.Property == BottomProperty)
		{
			flag = (double?)e.NewValue != _bottomFromThickness;
		}
		if (flag)
		{
			ThicknessValue = new Thickness(Left ?? 0.0, Top ?? 0.0, Right ?? 0.0, Bottom ?? 0.0);
		}
	}

	static ThicknessEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected Obj, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
