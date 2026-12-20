using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.PropertyEditing.Design;

public class TransformEditor : Control
{
	private double _rotateFromTransform;

	private double _rotateCenterXFromTransform;

	private double _rotateCenterYFromTransform;

	private double _scaleXFromTransform;

	private double _scaleYFromTransform;

	private double _translateXFromTransform;

	private double _translateYFromTransform;

	private double _skewXFromTransform;

	private double _skewYFromTransform;

	public static readonly DependencyProperty TransformProperty = DependencyProperty.Register("Transform", typeof(Transform), typeof(TransformEditor), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is TransformEditor transformEditor)
		{
			transformEditor.OnTransformValueChanged();
		}
	})));

	public static readonly DependencyProperty RotationAngleProperty = DependencyProperty.Register("RotationAngle", typeof(double), typeof(TransformEditor), new PropertyMetadata((object)0.0, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is TransformEditor transformEditor)
		{
			transformEditor.OnTransformPropertyChanged(e);
		}
	})));

	public static readonly DependencyProperty RotationCenterXProperty = DependencyProperty.Register("RotationCenterX", typeof(double), typeof(TransformEditor), new PropertyMetadata((object)0.0, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is TransformEditor transformEditor)
		{
			transformEditor.OnTransformPropertyChanged(e);
		}
	})));

	public static readonly DependencyProperty RotationCenterYProperty = DependencyProperty.Register("RotationCenterY", typeof(double), typeof(TransformEditor), new PropertyMetadata((object)0.0, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is TransformEditor transformEditor)
		{
			transformEditor.OnTransformPropertyChanged(e);
		}
	})));

	public static readonly DependencyProperty ScaleXProperty = DependencyProperty.Register("ScaleX", typeof(double), typeof(TransformEditor), new PropertyMetadata((object)1.0, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is TransformEditor transformEditor)
		{
			transformEditor.OnTransformPropertyChanged(e);
		}
	})));

	public static readonly DependencyProperty ScaleYProperty = DependencyProperty.Register("ScaleY", typeof(double), typeof(TransformEditor), new PropertyMetadata((object)1.0, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is TransformEditor transformEditor)
		{
			transformEditor.OnTransformPropertyChanged(e);
		}
	})));

	public static readonly DependencyProperty TranslateXProperty = DependencyProperty.Register("TranslateX", typeof(double), typeof(TransformEditor), new PropertyMetadata((object)0.0, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is TransformEditor transformEditor)
		{
			transformEditor.OnTransformPropertyChanged(e);
		}
	})));

	public static readonly DependencyProperty TranslateYProperty = DependencyProperty.Register("TranslateY", typeof(double), typeof(TransformEditor), new PropertyMetadata((object)0.0, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is TransformEditor transformEditor)
		{
			transformEditor.OnTransformPropertyChanged(e);
		}
	})));

	public static readonly DependencyProperty SkewXProperty = DependencyProperty.Register("SkewX", typeof(double), typeof(TransformEditor), new PropertyMetadata((object)0.0, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is TransformEditor transformEditor)
		{
			transformEditor.OnTransformPropertyChanged(e);
		}
	})));

	public static readonly DependencyProperty SkewYProperty = DependencyProperty.Register("SkewY", typeof(double), typeof(TransformEditor), new PropertyMetadata((object)0.0, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is TransformEditor transformEditor)
		{
			transformEditor.OnTransformPropertyChanged(e);
		}
	})));

	public Transform Transform
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Transform)((DependencyObject)this).GetValue(TransformProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TransformProperty, (object)value);
		}
	}

	public double RotationAngle
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RotationAngleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RotationAngleProperty, (object)value);
		}
	}

	public double RotationCenterX
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RotationCenterXProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RotationCenterXProperty, (object)value);
		}
	}

	public double RotationCenterY
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(RotationCenterYProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RotationCenterYProperty, (object)value);
		}
	}

	public double ScaleX
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ScaleXProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleXProperty, (object)value);
		}
	}

	public double ScaleY
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ScaleYProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleYProperty, (object)value);
		}
	}

	public double TranslateX
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(TranslateXProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TranslateXProperty, (object)value);
		}
	}

	public double TranslateY
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(TranslateYProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TranslateYProperty, (object)value);
		}
	}

	public double SkewX
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(SkewXProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SkewXProperty, (object)value);
		}
	}

	public double SkewY
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(SkewYProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SkewYProperty, (object)value);
		}
	}

	public TransformEditor()
	{
		SetPrivateValuesToDefault();
		base.DefaultStyleKey = typeof(TransformEditor);
	}

	private void SetPrivateValuesToDefault()
	{
		_rotateFromTransform = 0.0;
		_scaleXFromTransform = 1.0;
		_scaleYFromTransform = 1.0;
		_translateXFromTransform = 0.0;
		_translateYFromTransform = 0.0;
		_skewXFromTransform = 0.0;
		_skewYFromTransform = 0.0;
		_rotateCenterXFromTransform = 0.0;
		_rotateCenterYFromTransform = 0.0;
	}

	private void UpdatePrivateValuesFromTransform()
	{
		SetPrivateValuesToDefault();
		Transform transform = Transform;
		TransformGroup val = (TransformGroup)(object)((transform is TransformGroup) ? transform : null);
		if (val != null)
		{
			ScaleTransform val2 = null;
			SkewTransform val3 = null;
			RotateTransform val4 = null;
			TranslateTransform val5 = null;
			if (((PresentationFrameworkCollection<Transform>)(object)val.Children).Count == 4)
			{
				Transform val6 = ((PresentationFrameworkCollection<Transform>)(object)val.Children)[0];
				val2 = (ScaleTransform)(object)((val6 is ScaleTransform) ? val6 : null);
				Transform val7 = ((PresentationFrameworkCollection<Transform>)(object)val.Children)[1];
				val3 = (SkewTransform)(object)((val7 is SkewTransform) ? val7 : null);
				Transform val8 = ((PresentationFrameworkCollection<Transform>)(object)val.Children)[2];
				val4 = (RotateTransform)(object)((val8 is RotateTransform) ? val8 : null);
				Transform val9 = ((PresentationFrameworkCollection<Transform>)(object)val.Children)[3];
				val5 = (TranslateTransform)(object)((val9 is TranslateTransform) ? val9 : null);
			}
			if (val2 != null && val3 != null && val4 != null && val5 != null)
			{
				_scaleXFromTransform = val2.ScaleX;
				_scaleYFromTransform = val2.ScaleY;
				_skewXFromTransform = val3.AngleX;
				_skewYFromTransform = val3.AngleY;
				_rotateCenterXFromTransform = val4.CenterX;
				_rotateCenterYFromTransform = val4.CenterY;
				_rotateFromTransform = val4.Angle;
				_translateXFromTransform = val5.X;
				_translateYFromTransform = val5.Y;
			}
		}
	}

	private void UpdateDependencyPropertiesFromTransform()
	{
		SkewX = _skewXFromTransform;
		SkewY = _skewYFromTransform;
		ScaleX = _scaleXFromTransform;
		ScaleY = _scaleYFromTransform;
		RotationAngle = _rotateFromTransform;
		RotationCenterX = _rotateCenterXFromTransform;
		RotationCenterY = _rotateCenterYFromTransform;
		TranslateX = _translateXFromTransform;
		TranslateY = _translateYFromTransform;
	}

	private void OnTransformValueChanged()
	{
		UpdatePrivateValuesFromTransform();
		UpdateDependencyPropertiesFromTransform();
	}

	private TransformGroup MakeTransform()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		TransformGroup val = new TransformGroup();
		ScaleTransform val2 = new ScaleTransform();
		val2.ScaleX = ScaleX;
		val2.ScaleY = ScaleY;
		SkewTransform val3 = new SkewTransform();
		val3.AngleX = SkewX;
		val3.AngleY = SkewY;
		RotateTransform val4 = new RotateTransform();
		val4.Angle = RotationAngle;
		val4.CenterX = RotationCenterX;
		val4.CenterY = RotationCenterY;
		TranslateTransform val5 = new TranslateTransform();
		val5.X = TranslateX;
		val5.Y = TranslateY;
		((PresentationFrameworkCollection<Transform>)(object)val.Children).Add((Transform)(object)val2);
		((PresentationFrameworkCollection<Transform>)(object)val.Children).Add((Transform)(object)val3);
		((PresentationFrameworkCollection<Transform>)(object)val.Children).Add((Transform)(object)val4);
		((PresentationFrameworkCollection<Transform>)(object)val.Children).Add((Transform)(object)val5);
		return val;
	}

	private void OnTransformPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		bool flag = false;
		if (e.Property == SkewXProperty)
		{
			double num = (double)e.NewValue;
			flag = num != _skewXFromTransform;
		}
		else if (e.Property == SkewYProperty)
		{
			double num2 = (double)e.NewValue;
			flag = num2 != _skewYFromTransform;
		}
		else if (e.Property == ScaleXProperty)
		{
			double num3 = (double)e.NewValue;
			flag = num3 != _scaleXFromTransform;
		}
		else if (e.Property == ScaleYProperty)
		{
			double num4 = (double)e.NewValue;
			flag = num4 != _scaleYFromTransform;
		}
		else if (e.Property == RotationAngleProperty)
		{
			double num5 = (double)e.NewValue;
			flag = num5 != _rotateFromTransform;
		}
		else if (e.Property == RotationCenterXProperty)
		{
			double num6 = (double)e.NewValue;
			flag = num6 != _rotateCenterXFromTransform;
		}
		else if (e.Property == RotationCenterYProperty)
		{
			double num7 = (double)e.NewValue;
			flag = num7 != _rotateCenterYFromTransform;
		}
		else if (e.Property == TranslateXProperty)
		{
			double num8 = (double)e.NewValue;
			flag = num8 != _translateXFromTransform;
		}
		else if (e.Property == TranslateYProperty)
		{
			double num9 = (double)e.NewValue;
			flag = num9 != _translateYFromTransform;
		}
		if (flag)
		{
			Transform = (Transform)(object)MakeTransform();
		}
	}

	static TransformEditor()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected Obj, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected Obj, but got Unknown
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected Obj, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected Obj, but got Unknown
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Expected Obj, but got Unknown
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Expected Obj, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected Obj, but got Unknown
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Expected Obj, but got Unknown
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Expected Obj, but got Unknown
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Expected Obj, but got Unknown
	}
}
