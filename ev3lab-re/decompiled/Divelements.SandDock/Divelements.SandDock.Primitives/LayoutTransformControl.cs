using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace Divelements.SandDock.Primitives;

[ContentProperty("Child")]
public class LayoutTransformControl : Control
{
	private const double xc2e0e86751831540 = 0.0001;

	private const int x8a20983c6a215cac = 4;

	public static readonly DependencyProperty ChildProperty;

	public static readonly DependencyProperty TransformProperty;

	private Panel x24109e4b8f285cf0;

	private MatrixTransform x3d8c15f15e2475f3;

	private Matrix x9b02b4a1b5cf9ce9;

	private Size x5b87dad1e5fb7b2b = Size.Empty;

	public FrameworkElement Child
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (FrameworkElement)((DependencyObject)this).GetValue(ChildProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ChildProperty, (object)value);
		}
	}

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

	static LayoutTransformControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		ChildProperty = DependencyProperty.Register("Child", typeof(FrameworkElement), typeof(LayoutTransformControl), new PropertyMetadata((PropertyChangedCallback)x744417f1bcf7ca16));
		TransformProperty = DependencyProperty.Register("Transform", typeof(Transform), typeof(LayoutTransformControl), new PropertyMetadata((PropertyChangedCallback)xff8db87a5d676589));
	}

	public LayoutTransformControl()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		((Control)this).IsTabStop = false;
		((UIElement)this).UseLayoutRounding = false;
		string text = "<ControlTemplate xmlns='http://schemas.microsoft.com/client/2007' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'><Grid x:Name='LayoutPanel' Background='{TemplateBinding Background}'><Grid.RenderTransform><MatrixTransform x:Name='MatrixTransform'/></Grid.RenderTransform></Grid></ControlTemplate>";
		((Control)this).Template = (ControlTemplate)XamlReader.Load(text);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (x24109e4b8f285cf0 != null && Child != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)x24109e4b8f285cf0.Children).Remove((UIElement)(object)Child);
		}
		DependencyObject templateChild = base.GetTemplateChild("LayoutPanel");
		x24109e4b8f285cf0 = (Panel)(object)((templateChild is Panel) ? templateChild : null);
		DependencyObject templateChild2 = base.GetTemplateChild("MatrixTransform");
		x3d8c15f15e2475f3 = (MatrixTransform)(object)((templateChild2 is MatrixTransform) ? templateChild2 : null);
		if (x24109e4b8f285cf0 != null && Child != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)x24109e4b8f285cf0.Children).Add((UIElement)(object)Child);
		}
		InvalidateTransform();
	}

	public void InvalidateTransform()
	{
		x1b5db376ad313089(Transform);
	}

	private void x1b5db376ad313089(Transform x678241938de24d81)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		x9b02b4a1b5cf9ce9 = xecc5e6f033a1b3cc(xbffbeafbc14a54c0(x678241938de24d81), 4);
		if (x3d8c15f15e2475f3 != null)
		{
			x3d8c15f15e2475f3.Matrix = x9b02b4a1b5cf9ce9;
		}
		((UIElement)this).InvalidateMeasure();
	}

	private Matrix xbffbeafbc14a54c0(Transform x678241938de24d81)
	{
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		if (x678241938de24d81 != null)
		{
			TransformGroup val = (TransformGroup)(object)((x678241938de24d81 is TransformGroup) ? x678241938de24d81 : null);
			if (val != null)
			{
				Matrix val2 = Matrix.Identity;
				{
					foreach (Transform item in (PresentationFrameworkCollection<Transform>)(object)val.Children)
					{
						val2 = x6bccb359d5b02cee(val2, xbffbeafbc14a54c0(item));
					}
					return val2;
				}
			}
			RotateTransform val3 = (RotateTransform)(object)((x678241938de24d81 is RotateTransform) ? x678241938de24d81 : null);
			double num3 = default;
			double num5 = default;
			if (val3 == null)
			{
				ScaleTransform val4 = (ScaleTransform)(object)((x678241938de24d81 is ScaleTransform) ? x678241938de24d81 : null);
				if (val4 != null)
				{
					double scaleX = val4.ScaleX;
					double scaleY = val4.ScaleY;
					return new Matrix(scaleX, 0.0, 0.0, scaleY, 0.0, 0.0);
				}
				SkewTransform val5 = (SkewTransform)(object)((x678241938de24d81 is SkewTransform) ? x678241938de24d81 : null);
				if (val5 != null)
				{
					double angleX = val5.AngleX;
					double angleY = val5.AngleY;
					double num = Math.PI * 2.0 * angleX / 360.0;
					double num2 = Math.PI * 2.0 * angleY / 360.0;
					return new Matrix(1.0, num2, num, 1.0, 0.0, 0.0);
				}
				MatrixTransform val6 = (MatrixTransform)(object)((x678241938de24d81 is MatrixTransform) ? x678241938de24d81 : null);
				if (val6 == null)
				{
					goto IL_01b8;
				}
				if ((uint)num3 - (uint)num3 <= uint.MaxValue)
				{
					return val6.Matrix;
				}
			}
			else
			{
				double angle = val3.Angle;
				double num4 = Math.PI * 2.0 * angle / 360.0;
				num3 = Math.Sin(num4);
				num5 = Math.Cos(num4);
			}
			return new Matrix(num5, num3, 0.0 - num3, num5, 0.0, 0.0);
		}
		goto IL_01b8;
		IL_01b8:
		return Matrix.Identity;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement child = Child;
		if (x24109e4b8f285cf0 == null || child == null)
		{
			return Size.Empty;
		}
		Size val = ((!(x5b87dad1e5fb7b2b == Size.Empty)) ? x5b87dad1e5fb7b2b : x3586471233b773bd(availableSize));
		((UIElement)x24109e4b8f285cf0).Measure(val);
		Size desiredSize = ((UIElement)x24109e4b8f285cf0).DesiredSize;
		double width = desiredSize.Width;
		Size desiredSize2 = ((UIElement)x24109e4b8f285cf0).DesiredSize;
		Rect val2 = xc1af9161ab9d389b(new Rect(0.0, 0.0, width, desiredSize2.Height), x9b02b4a1b5cf9ce9);
		return new Size(val2.Width, val2.Height);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement child = Child;
		if (x24109e4b8f285cf0 == null || child == null)
		{
			return finalSize;
		}
		Size x19218ffab70283ef = x3586471233b773bd(finalSize);
		if (xe656645e39096c63(x19218ffab70283ef, ((UIElement)x24109e4b8f285cf0).DesiredSize))
		{
			x19218ffab70283ef = ((UIElement)x24109e4b8f285cf0).DesiredSize;
		}
		Rect val = xc1af9161ab9d389b(new Rect(0.0, 0.0, x19218ffab70283ef.Width, x19218ffab70283ef.Height), x9b02b4a1b5cf9ce9);
		Rect val2 = new Rect(0.0 - val.Left + (finalSize.Width - val.Width) / 2.0, 0.0 - val.Top + (finalSize.Height - val.Height) / 2.0, x19218ffab70283ef.Width, x19218ffab70283ef.Height);
		((UIElement)x24109e4b8f285cf0).Arrange(val2);
		if (xe656645e39096c63(x19218ffab70283ef, ((UIElement)child).RenderSize) && x5b87dad1e5fb7b2b.IsEmpty)
		{
			x5b87dad1e5fb7b2b = new Size(child.ActualWidth, child.ActualHeight);
			((UIElement)this).InvalidateMeasure();
		}
		else
		{
			x5b87dad1e5fb7b2b = Size.Empty;
		}
		return finalSize;
	}

	private Size x3586471233b773bd(Size x635d71c66588e359)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		Size result = Size.Empty;
		bool flag = double.IsInfinity(x635d71c66588e359.Width);
		if (flag)
		{
			x635d71c66588e359.Width = x635d71c66588e359.Height;
		}
		bool flag2 = double.IsInfinity(x635d71c66588e359.Height);
		if (flag2)
		{
			x635d71c66588e359.Height = x635d71c66588e359.Width;
		}
		double m = x9b02b4a1b5cf9ce9.M11;
		double m2 = x9b02b4a1b5cf9ce9.M12;
		double m3 = x9b02b4a1b5cf9ce9.M21;
		double num10 = default;
		double num9 = default;
		while (true)
		{
			double m4 = x9b02b4a1b5cf9ce9.M22;
			double num = Math.Abs(x635d71c66588e359.Width / m);
			double num2 = Math.Abs(x635d71c66588e359.Width / m3);
			double num3 = Math.Abs(x635d71c66588e359.Height / m2);
			double num4 = Math.Abs(x635d71c66588e359.Height / m4);
			double num5 = num / 2.0;
			double num6 = num2 / 2.0;
			double num7 = num3 / 2.0;
			double num8 = num4 / 2.0;
			if ((uint)num9 < 0)
			{
				break;
			}
			if ((uint)num10 - (uint)num2 <= uint.MaxValue)
			{
				double num11 = 0.0 - num2 / num;
				double num12 = 0.0 - num4 / num3;
				if (flag && flag2)
				{
					result = new Size(double.PositiveInfinity, double.PositiveInfinity);
					break;
				}
				if (0.0 == m2 || 0.0 == m3)
				{
					double num13 = (flag2 ? double.PositiveInfinity : num4);
					double num14 = (flag ? double.PositiveInfinity : num);
					if (0.0 == m2 && 0.0 == m3)
					{
						result = new Size(num14, num13);
						break;
					}
					if (0.0 == m2)
					{
						double num15 = Math.Min(num6, num13);
						result = new Size(num14 - Math.Abs(m3 * num15 / m), num15);
						break;
					}
					if (0.0 != m3)
					{
						break;
					}
					double num16 = Math.Min(num7, num14);
					if ((uint)num2 + (uint)num11 <= uint.MaxValue)
					{
						result = new Size(num16, num13 - Math.Abs(m2 * num16 / m4));
						break;
					}
					continue;
				}
				if (0.0 != m && 0.0 != m4)
				{
					if (num6 <= num12 * num5 + num4)
					{
						result = new Size(num5, num6);
						break;
					}
					if (num8 <= num11 * num7 + num2)
					{
						result = new Size(num7, num8);
						break;
					}
					double num17 = (num4 - num2) / (num11 - num12);
					result = new Size(num17, num11 * num17 + num2);
					break;
				}
			}
			num10 = (flag2 ? double.PositiveInfinity : num3);
			double num18 = (flag ? double.PositiveInfinity : num2);
			if (0.0 == m && 0.0 == m4)
			{
				result = new Size(num10, num18);
			}
			else if (0.0 != m)
			{
				if (0.0 == m4)
				{
					double num19 = Math.Min(num5, num10);
					result = new Size(num19, num18 - Math.Abs(m * num19 / m3));
				}
			}
			else
			{
				num9 = Math.Min(num8, num18);
				result = new Size(num10 - Math.Abs(m4 * num9 / m2), num9);
			}
			break;
		}
		return result;
	}

	private static bool xe656645e39096c63(Size x19218ffab70283ef, Size xe7ebe10fa44d8d49)
	{
		if (!(x19218ffab70283ef.Width + 0.0001 < xe7ebe10fa44d8d49.Width))
		{
			return x19218ffab70283ef.Height + 0.0001 < xe7ebe10fa44d8d49.Height;
		}
		return true;
	}

	private static Matrix xecc5e6f033a1b3cc(Matrix xa801ccff44b0c7eb, int x3e18ab88457f7c2f)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		return new Matrix(Math.Round(xa801ccff44b0c7eb.M11, x3e18ab88457f7c2f), Math.Round(xa801ccff44b0c7eb.M12, x3e18ab88457f7c2f), Math.Round(xa801ccff44b0c7eb.M21, x3e18ab88457f7c2f), Math.Round(xa801ccff44b0c7eb.M22, x3e18ab88457f7c2f), xa801ccff44b0c7eb.OffsetX, xa801ccff44b0c7eb.OffsetY);
	}

	private static Rect xc1af9161ab9d389b(Rect x26545669838eb36e, Matrix xa801ccff44b0c7eb)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		Point val = xa801ccff44b0c7eb.Transform(new Point(x26545669838eb36e.Left, x26545669838eb36e.Top));
		Point val2 = xa801ccff44b0c7eb.Transform(new Point(x26545669838eb36e.Right, x26545669838eb36e.Top));
		Point val3 = xa801ccff44b0c7eb.Transform(new Point(x26545669838eb36e.Left, x26545669838eb36e.Bottom));
		Point val4 = xa801ccff44b0c7eb.Transform(new Point(x26545669838eb36e.Right, x26545669838eb36e.Bottom));
		double num = Math.Min(Math.Min(val.X, val2.X), Math.Min(val3.X, val4.X));
		double num2 = Math.Min(Math.Min(val.Y, val2.Y), Math.Min(val3.Y, val4.Y));
		double num3 = Math.Max(Math.Max(val.X, val2.X), Math.Max(val3.X, val4.X));
		double num4 = Math.Max(Math.Max(val.Y, val2.Y), Math.Max(val3.Y, val4.Y));
		return new Rect(num, num2, num3 - num, num4 - num2);
	}

	private static Matrix x6bccb359d5b02cee(Matrix xb936eaedbd10f139, Matrix x1fb32c4f4e1b9c32)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		return new Matrix(xb936eaedbd10f139.M11 * x1fb32c4f4e1b9c32.M11 + xb936eaedbd10f139.M12 * x1fb32c4f4e1b9c32.M21, xb936eaedbd10f139.M11 * x1fb32c4f4e1b9c32.M12 + xb936eaedbd10f139.M12 * x1fb32c4f4e1b9c32.M22, xb936eaedbd10f139.M21 * x1fb32c4f4e1b9c32.M11 + xb936eaedbd10f139.M22 * x1fb32c4f4e1b9c32.M21, xb936eaedbd10f139.M21 * x1fb32c4f4e1b9c32.M12 + xb936eaedbd10f139.M22 * x1fb32c4f4e1b9c32.M22, xb936eaedbd10f139.OffsetX * x1fb32c4f4e1b9c32.M11 + xb936eaedbd10f139.OffsetY * x1fb32c4f4e1b9c32.M21 + x1fb32c4f4e1b9c32.OffsetX, xb936eaedbd10f139.OffsetX * x1fb32c4f4e1b9c32.M12 + xb936eaedbd10f139.OffsetY * x1fb32c4f4e1b9c32.M22 + x1fb32c4f4e1b9c32.OffsetY);
	}

	private static void x744417f1bcf7ca16(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		LayoutTransformControl layoutTransformControl = (LayoutTransformControl)(object)x4bbc2c453c470189;
		UIElement val = (UIElement)xfbf34718e704c6bc.OldValue;
		UIElement val2 = (UIElement)xfbf34718e704c6bc.NewValue;
		if (layoutTransformControl.x24109e4b8f285cf0 != null)
		{
			if (val != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)layoutTransformControl.x24109e4b8f285cf0.Children).Remove(val);
			}
			if (val2 != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)layoutTransformControl.x24109e4b8f285cf0.Children).Add(val2);
			}
			((UIElement)layoutTransformControl).InvalidateMeasure();
		}
	}

	private static void xff8db87a5d676589(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		LayoutTransformControl layoutTransformControl = (LayoutTransformControl)(object)x4bbc2c453c470189;
		layoutTransformControl.x1b5db376ad313089((Transform)xfbf34718e704c6bc.NewValue);
	}
}
