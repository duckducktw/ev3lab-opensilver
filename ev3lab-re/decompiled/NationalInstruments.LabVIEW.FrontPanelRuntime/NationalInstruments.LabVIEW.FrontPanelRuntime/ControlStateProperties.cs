using System;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public sealed class ControlStateProperties
{
	public static readonly DependencyProperty RotationAngleProperty = DependencyProperty.RegisterAttached("RotationAngle", typeof(double), typeof(ControlStateProperties), new PropertyMetadata((PropertyChangedCallback)OnRotationAngleChanged));

	public static readonly DependencyProperty ScaleXProperty = DependencyProperty.RegisterAttached("ScaleX", typeof(double), typeof(ControlStateProperties), new PropertyMetadata((object)1.0, (PropertyChangedCallback)OnScaleXChanged));

	public static readonly DependencyProperty ScaleYProperty = DependencyProperty.RegisterAttached("ScaleY", typeof(double), typeof(ControlStateProperties), new PropertyMetadata((object)1.0, (PropertyChangedCallback)OnScaleYChanged));

	public static readonly DependencyProperty SkewXProperty = DependencyProperty.RegisterAttached("SkewX", typeof(double), typeof(ControlStateProperties), new PropertyMetadata((PropertyChangedCallback)OnSkewXChanged));

	public static readonly DependencyProperty SkewYProperty = DependencyProperty.RegisterAttached("SkewY", typeof(double), typeof(ControlStateProperties), new PropertyMetadata((PropertyChangedCallback)OnSkewYChanged));

	public static readonly DependencyProperty TranslateXProperty = DependencyProperty.RegisterAttached("TranslateX", typeof(double), typeof(ControlStateProperties), new PropertyMetadata((PropertyChangedCallback)OnTranslateXChanged));

	public static readonly DependencyProperty TranslateYProperty = DependencyProperty.RegisterAttached("TranslateY", typeof(double), typeof(ControlStateProperties), new PropertyMetadata((PropertyChangedCallback)OnTranslateYChanged));

	public static readonly DependencyProperty CenterYProperty = DependencyProperty.RegisterAttached("CenterY", typeof(double), typeof(ControlStateProperties), new PropertyMetadata((PropertyChangedCallback)OnCenterYChanged));

	public static readonly DependencyProperty CenterXProperty = DependencyProperty.RegisterAttached("CenterX", typeof(double), typeof(ControlStateProperties), new PropertyMetadata((PropertyChangedCallback)OnCenterXChanged));

	private ControlStateProperties()
	{
	}

	private static Transform FindOrCreateTransform(FrameworkElement f, Type type)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		Transform val = null;
		TransformGroup val2;
		if (((UIElement)f).RenderTransform == null || !(((UIElement)f).RenderTransform is TransformGroup))
		{
			val2 = (TransformGroup)(object)(((UIElement)f).RenderTransform = (Transform)new TransformGroup());
		}
		else
		{
			val2 = (TransformGroup)((UIElement)f).RenderTransform;
			foreach (Transform item in (PresentationFrameworkCollection<Transform>)(object)val2.Children)
			{
				if ((object)((object)item).GetType() == type)
				{
					val = item;
					break;
				}
			}
		}
		if (val == null)
		{
			val = (Transform)Activator.CreateInstance(type);
			((PresentationFrameworkCollection<Transform>)(object)val2.Children).Add(val);
		}
		return val;
	}

	public static double GetRotationAngle(DependencyObject obj)
	{
		return (double)obj.GetValue(RotationAngleProperty);
	}

	public static void SetRotationAngle(DependencyObject obj, object value)
	{
		obj.SetValue(RotationAngleProperty, value);
	}

	private static void OnRotationAngleChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		FrameworkElement f = (FrameworkElement)(object)((obj is FrameworkElement) ? obj : null);
		RotateTransform val = (RotateTransform)FindOrCreateTransform(f, typeof(RotateTransform));
		val.Angle = (double)args.NewValue;
	}

	public static double GetScaleX(DependencyObject obj)
	{
		return (double)obj.GetValue(ScaleXProperty);
	}

	public static void SetScaleX(DependencyObject obj, object value)
	{
		obj.SetValue(ScaleXProperty, value);
	}

	private static void OnScaleXChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		FrameworkElement f = (FrameworkElement)(object)((obj is FrameworkElement) ? obj : null);
		ScaleTransform val = (ScaleTransform)FindOrCreateTransform(f, typeof(ScaleTransform));
		val.ScaleX = (double)args.NewValue;
	}

	public static double GetScaleY(DependencyObject obj)
	{
		return (double)obj.GetValue(ScaleYProperty);
	}

	public static void SetScaleY(DependencyObject obj, object value)
	{
		obj.SetValue(ScaleYProperty, value);
	}

	private static void OnScaleYChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		FrameworkElement f = (FrameworkElement)(object)((obj is FrameworkElement) ? obj : null);
		ScaleTransform val = (ScaleTransform)FindOrCreateTransform(f, typeof(ScaleTransform));
		val.ScaleY = (double)args.NewValue;
	}

	public static double GetSkewX(DependencyObject obj)
	{
		return (double)obj.GetValue(SkewXProperty);
	}

	public static void SetSkewX(DependencyObject obj, object value)
	{
		obj.SetValue(SkewXProperty, value);
	}

	private static void OnSkewXChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		FrameworkElement f = (FrameworkElement)(object)((obj is FrameworkElement) ? obj : null);
		SkewTransform val = (SkewTransform)FindOrCreateTransform(f, typeof(SkewTransform));
		val.AngleX = (double)args.NewValue;
	}

	public static double GetSkewY(DependencyObject obj)
	{
		return (double)obj.GetValue(SkewYProperty);
	}

	public static void SetSkewY(DependencyObject obj, object value)
	{
		obj.SetValue(SkewYProperty, value);
	}

	private static void OnSkewYChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		FrameworkElement f = (FrameworkElement)(object)((obj is FrameworkElement) ? obj : null);
		SkewTransform val = (SkewTransform)FindOrCreateTransform(f, typeof(SkewTransform));
		val.AngleY = (double)args.NewValue;
	}

	public static double GetTranslateX(DependencyObject obj)
	{
		return (double)obj.GetValue(TranslateXProperty);
	}

	public static void SetTranslateX(DependencyObject obj, object value)
	{
		obj.SetValue(TranslateXProperty, value);
	}

	private static void OnTranslateXChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		FrameworkElement f = (FrameworkElement)(object)((obj is FrameworkElement) ? obj : null);
		TranslateTransform val = (TranslateTransform)FindOrCreateTransform(f, typeof(TranslateTransform));
		val.X = (double)args.NewValue;
	}

	public static double GetTranslateY(DependencyObject obj)
	{
		return (double)obj.GetValue(TranslateYProperty);
	}

	public static void SetTranslateY(DependencyObject obj, object value)
	{
		obj.SetValue(TranslateYProperty, value);
	}

	private static void OnTranslateYChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		FrameworkElement f = (FrameworkElement)(object)((obj is FrameworkElement) ? obj : null);
		TranslateTransform val = (TranslateTransform)FindOrCreateTransform(f, typeof(TranslateTransform));
		val.Y = (double)args.NewValue;
	}

	public static double GetCenterY(DependencyObject obj)
	{
		return (double)obj.GetValue(CenterYProperty);
	}

	public static void SetCenterY(DependencyObject obj, object value)
	{
		obj.SetValue(CenterYProperty, value);
	}

	private static void OnCenterYChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement val = (FrameworkElement)(object)((obj is FrameworkElement) ? obj : null);
		Point renderTransformOrigin = ((UIElement)val).RenderTransformOrigin;
		renderTransformOrigin.Y = (double)args.NewValue;
		((UIElement)val).RenderTransformOrigin = renderTransformOrigin;
	}

	public static double GetCenterX(DependencyObject obj)
	{
		return (double)obj.GetValue(CenterXProperty);
	}

	public static void SetCenterX(DependencyObject obj, object value)
	{
		obj.SetValue(CenterXProperty, value);
	}

	private static void OnCenterXChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement val = (FrameworkElement)(object)((obj is FrameworkElement) ? obj : null);
		Point renderTransformOrigin = ((UIElement)val).RenderTransformOrigin;
		renderTransformOrigin.X = (double)args.NewValue;
		((UIElement)val).RenderTransformOrigin = renderTransformOrigin;
	}

	static ControlStateProperties()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected Obj, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected Obj, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected Obj, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected Obj, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected Obj, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected Obj, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected Obj, but got Unknown
	}
}
