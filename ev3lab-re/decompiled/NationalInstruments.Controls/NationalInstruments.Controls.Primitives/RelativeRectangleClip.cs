using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.Controls.Primitives;

[SuppressMessage("Microsoft.Design", "CA1053:StaticHolderTypesShouldNotHaveConstructors", Justification = "There are no public constructors.")]
public class RelativeRectangleClip
{
	public static readonly DependencyProperty ToRectProperty = DependencyProperty.RegisterAttached("ToRect", typeof(Rect), typeof(RelativeRectangleClip), new PropertyMetadata((PropertyChangedCallback)OnToRectPropertyChanged));

	public static Rect GetToRect(DependencyObject dependencyObject)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return (Rect)dependencyObject.GetValue(ToRectProperty);
	}

	public static void SetToRect(DependencyObject dependencyObject, Rect clipToRect)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		dependencyObject.SetValue(ToRectProperty, (object)clipToRect);
	}

	private static void OnToRectPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)(object)((d is FrameworkElement) ? d : null);
		if (val != null)
		{
			ClipToRect(val);
			val.Loaded -= ElementLoaded;
			val.SizeChanged -= ElementSizeChanged;
			val.Loaded += ElementLoaded;
			val.SizeChanged += ElementSizeChanged;
		}
	}

	private static void ClipToRect(FrameworkElement fe)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		Rect toRect = GetToRect((DependencyObject)(object)fe);
		if (toRect.Height != 0.0 || toRect.Width != 0.0)
		{
			RectangleGeometry val = new RectangleGeometry();
			val.Rect = new Rect(fe.ActualWidth * toRect.Left, fe.ActualHeight * toRect.Top, fe.ActualWidth * toRect.Width, fe.ActualHeight * toRect.Height);
			((UIElement)fe).Clip = (Geometry)(object)val;
		}
		else
		{
			((UIElement)fe).Clip = null;
		}
	}

	private static void ElementSizeChanged(object sender, SizeChangedEventArgs e)
	{
		ClipToRect((FrameworkElement)((sender is FrameworkElement) ? sender : null));
	}

	private static void ElementLoaded(object sender, RoutedEventArgs e)
	{
		ClipToRect((FrameworkElement)((sender is FrameworkElement) ? sender : null));
	}

	static RelativeRectangleClip()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
