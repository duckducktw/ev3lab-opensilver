using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Microsoft.Silverlight.Testing.Client;

[TemplatePart(Name = "TransformRoot", Type = typeof(Grid))]
[TemplatePart(Name = "Presenter", Type = typeof(ContentPresenter))]
public sealed class LayoutTransformer : ContentControl
{
	private const string TransformRootName = "TransformRoot";

	private const string PresenterName = "Presenter";

	private const double AcceptableDelta = 0.0001;

	private const int DecimalsAfterRound = 4;

	public static readonly DependencyProperty LayoutTransformProperty = DependencyProperty.Register("LayoutTransform", typeof(Transform), typeof(LayoutTransformer), new PropertyMetadata((PropertyChangedCallback)LayoutTransformChanged));

	private Panel _transformRoot;

	private ContentPresenter _contentPresenter;

	private MatrixTransform _matrixTransform;

	private Matrix _transformation;

	private Size _childActualSize = Size.Empty;

	public Transform LayoutTransform
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Transform)((DependencyObject)this).GetValue(LayoutTransformProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LayoutTransformProperty, (object)value);
		}
	}

	private FrameworkElement Child
	{
		get
		{
			if (_contentPresenter == null)
			{
				return null;
			}
			object content = _contentPresenter.Content;
			return (FrameworkElement)(((content is FrameworkElement) ? content : null) ?? _contentPresenter);
		}
	}

	public LayoutTransformer()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		base.DefaultStyleKey = typeof(LayoutTransformer);
		((Control)this).IsTabStop = false;
		((UIElement)this).UseLayoutRounding = false;
	}

	public override void OnApplyTemplate()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("TransformRoot");
		_transformRoot = (Panel)(object)((templateChild is Grid) ? templateChild : null);
		DependencyObject templateChild2 = base.GetTemplateChild("Presenter");
		_contentPresenter = (ContentPresenter)(object)((templateChild2 is ContentPresenter) ? templateChild2 : null);
		_matrixTransform = new MatrixTransform();
		if (_transformRoot != null)
		{
			((UIElement)_transformRoot).RenderTransform = (Transform)(object)_matrixTransform;
		}
		ApplyLayoutTransform();
	}

	private static void LayoutTransformChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		((LayoutTransformer)(object)o).ProcessTransform((Transform)e.NewValue);
	}

	public void ApplyLayoutTransform()
	{
		ProcessTransform(LayoutTransform);
	}

	private void ProcessTransform(Transform transform)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		_transformation = RoundMatrix(GetTransformMatrix(transform), 4);
		if (_matrixTransform != null)
		{
			_matrixTransform.Matrix = _transformation;
		}
		((UIElement)this).InvalidateMeasure();
	}

	private Matrix GetTransformMatrix(Transform transform)
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (transform != null)
		{
			TransformGroup val = (TransformGroup)(object)((transform is TransformGroup) ? transform : null);
			if (val != null)
			{
				Matrix val2 = Matrix.Identity;
				{
					foreach (Transform item in (PresentationFrameworkCollection<Transform>)(object)val.Children)
					{
						val2 = MatrixMultiply(val2, GetTransformMatrix(item));
					}
					return val2;
				}
			}
			RotateTransform val3 = (RotateTransform)(object)((transform is RotateTransform) ? transform : null);
			if (val3 != null)
			{
				double angle = val3.Angle;
				double num = Math.PI * 2.0 * angle / 360.0;
				double num2 = Math.Sin(num);
				double num3 = Math.Cos(num);
				return new Matrix(num3, num2, 0.0 - num2, num3, 0.0, 0.0);
			}
			ScaleTransform val4 = (ScaleTransform)(object)((transform is ScaleTransform) ? transform : null);
			if (val4 != null)
			{
				double scaleX = val4.ScaleX;
				double scaleY = val4.ScaleY;
				return new Matrix(scaleX, 0.0, 0.0, scaleY, 0.0, 0.0);
			}
			SkewTransform val5 = (SkewTransform)(object)((transform is SkewTransform) ? transform : null);
			if (val5 != null)
			{
				double angleX = val5.AngleX;
				double angleY = val5.AngleY;
				double num4 = Math.PI * 2.0 * angleX / 360.0;
				double num5 = Math.PI * 2.0 * angleY / 360.0;
				return new Matrix(1.0, num5, num4, 1.0, 0.0, 0.0);
			}
			MatrixTransform val6 = (MatrixTransform)(object)((transform is MatrixTransform) ? transform : null);
			if (val6 != null)
			{
				return val6.Matrix;
			}
		}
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
		if (_transformRoot == null || child == null)
		{
			return Size.Empty;
		}
		Size val = ((!(_childActualSize == Size.Empty)) ? _childActualSize : ComputeLargestTransformedSize(availableSize));
		((UIElement)_transformRoot).Measure(val);
		Size desiredSize = ((UIElement)_transformRoot).DesiredSize;
		double width = desiredSize.Width;
		Size desiredSize2 = ((UIElement)_transformRoot).DesiredSize;
		Rect val2 = RectTransform(new Rect(0.0, 0.0, width, desiredSize2.Height), _transformation);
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
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement child = Child;
		if (_transformRoot == null || child == null)
		{
			return finalSize;
		}
		Size a = ComputeLargestTransformedSize(finalSize);
		if (IsSizeSmaller(a, ((UIElement)_transformRoot).DesiredSize))
		{
			a = ((UIElement)_transformRoot).DesiredSize;
		}
		Rect val = RectTransform(new Rect(0.0, 0.0, a.Width, a.Height), _transformation);
		Rect val2 = new Rect(0.0 - val.Left + (finalSize.Width - val.Width) / 2.0, 0.0 - val.Top + (finalSize.Height - val.Height) / 2.0, a.Width, a.Height);
		((UIElement)_transformRoot).Arrange(val2);
		if (IsSizeSmaller(a, ((UIElement)child).RenderSize) && Size.Empty == _childActualSize)
		{
			_childActualSize = new Size(child.ActualWidth, child.ActualHeight);
			((UIElement)this).InvalidateMeasure();
		}
		else
		{
			_childActualSize = Size.Empty;
		}
		return finalSize;
	}

	private Size ComputeLargestTransformedSize(Size arrangeBounds)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		Size result = Size.Empty;
		bool flag = double.IsInfinity(arrangeBounds.Width);
		if (flag)
		{
			arrangeBounds.Width = arrangeBounds.Height;
		}
		bool flag2 = double.IsInfinity(arrangeBounds.Height);
		if (flag2)
		{
			arrangeBounds.Height = arrangeBounds.Width;
		}
		double m = _transformation.M11;
		double m2 = _transformation.M12;
		double m3 = _transformation.M21;
		double m4 = _transformation.M22;
		double num = Math.Abs(arrangeBounds.Width / m);
		double num2 = Math.Abs(arrangeBounds.Width / m3);
		double num3 = Math.Abs(arrangeBounds.Height / m2);
		double num4 = Math.Abs(arrangeBounds.Height / m4);
		double num5 = num / 2.0;
		double num6 = num2 / 2.0;
		double num7 = num3 / 2.0;
		double num8 = num4 / 2.0;
		double num9 = 0.0 - num2 / num;
		double num10 = 0.0 - num4 / num3;
		if (0.0 == arrangeBounds.Width || 0.0 == arrangeBounds.Height)
		{
			result = new Size(arrangeBounds.Width, arrangeBounds.Height);
		}
		else if (flag && flag2)
		{
			result = new Size(double.PositiveInfinity, double.PositiveInfinity);
		}
		else if (!MatrixHasInverse(_transformation))
		{
			result = new Size(0.0, 0.0);
		}
		else if (0.0 == m2 || 0.0 == m3)
		{
			double num11 = (flag2 ? double.PositiveInfinity : num4);
			double num12 = (flag ? double.PositiveInfinity : num);
			if (0.0 == m2 && 0.0 == m3)
			{
				result = new Size(num12, num11);
			}
			else if (0.0 == m2)
			{
				double num13 = Math.Min(num6, num11);
				result = new Size(num12 - Math.Abs(m3 * num13 / m), num13);
			}
			else if (0.0 == m3)
			{
				double num14 = Math.Min(num7, num12);
				result = new Size(num14, num11 - Math.Abs(m2 * num14 / m4));
			}
		}
		else if (0.0 == m || 0.0 == m4)
		{
			double num15 = (flag2 ? double.PositiveInfinity : num3);
			double num16 = (flag ? double.PositiveInfinity : num2);
			if (0.0 == m && 0.0 == m4)
			{
				result = new Size(num15, num16);
			}
			else if (0.0 == m)
			{
				double num17 = Math.Min(num8, num16);
				result = new Size(num15 - Math.Abs(m4 * num17 / m2), num17);
			}
			else if (0.0 == m4)
			{
				double num18 = Math.Min(num5, num15);
				result = new Size(num18, num16 - Math.Abs(m * num18 / m3));
			}
		}
		else if (num6 <= num10 * num5 + num4)
		{
			result = new Size(num5, num6);
		}
		else if (num8 <= num9 * num7 + num2)
		{
			result = new Size(num7, num8);
		}
		else
		{
			double num19 = (num4 - num2) / (num9 - num10);
			result = new Size(num19, num9 * num19 + num2);
		}
		return result;
	}

	private static bool IsSizeSmaller(Size a, Size b)
	{
		if (!(a.Width + 0.0001 < b.Width))
		{
			return a.Height + 0.0001 < b.Height;
		}
		return true;
	}

	private static Matrix RoundMatrix(Matrix matrix, int decimals)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		return new Matrix(Math.Round(matrix.M11, decimals), Math.Round(matrix.M12, decimals), Math.Round(matrix.M21, decimals), Math.Round(matrix.M22, decimals), matrix.OffsetX, matrix.OffsetY);
	}

	private static Rect RectTransform(Rect rect, Matrix matrix)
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
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		Point val = matrix.Transform(new Point(rect.Left, rect.Top));
		Point val2 = matrix.Transform(new Point(rect.Right, rect.Top));
		Point val3 = matrix.Transform(new Point(rect.Left, rect.Bottom));
		Point val4 = matrix.Transform(new Point(rect.Right, rect.Bottom));
		double num = Math.Min(Math.Min(val.X, val2.X), Math.Min(val3.X, val4.X));
		double num2 = Math.Min(Math.Min(val.Y, val2.Y), Math.Min(val3.Y, val4.Y));
		double num3 = Math.Max(Math.Max(val.X, val2.X), Math.Max(val3.X, val4.X));
		double num4 = Math.Max(Math.Max(val.Y, val2.Y), Math.Max(val3.Y, val4.Y));
		return new Rect(num, num2, num3 - num, num4 - num2);
	}

	private static Matrix MatrixMultiply(Matrix matrix1, Matrix matrix2)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		return new Matrix(matrix1.M11 * matrix2.M11 + matrix1.M12 * matrix2.M21, matrix1.M11 * matrix2.M12 + matrix1.M12 * matrix2.M22, matrix1.M21 * matrix2.M11 + matrix1.M22 * matrix2.M21, matrix1.M21 * matrix2.M12 + matrix1.M22 * matrix2.M22, matrix1.OffsetX * matrix2.M11 + matrix1.OffsetY * matrix2.M21 + matrix2.OffsetX, matrix1.OffsetX * matrix2.M12 + matrix1.OffsetY * matrix2.M22 + matrix2.OffsetY);
	}

	private static bool MatrixHasInverse(Matrix matrix)
	{
		return 0.0 != matrix.M11 * matrix.M22 - matrix.M12 * matrix.M21;
	}

	[Conditional("DIAGNOSTICWRITELINE")]
	private static void DiagnosticWriteLine(string message)
	{
	}

	static LayoutTransformer()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
