using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.ShellControls;

public class PercentCanvas : Panel
{
	public static readonly DependencyProperty XPercentProperty = DependencyProperty.RegisterAttached("XPercent", typeof(double), typeof(PercentCanvas), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnPercentChanged));

	public static readonly DependencyProperty YPercentProperty = DependencyProperty.RegisterAttached("YPercent", typeof(double), typeof(PercentCanvas), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnPercentChanged));

	public static double GetXPercent(DependencyObject obj)
	{
		return (double)obj.GetValue(XPercentProperty);
	}

	public static void SetXPercent(DependencyObject obj, double value)
	{
		obj.SetValue(XPercentProperty, (object)value);
	}

	public static double GetYPercent(DependencyObject obj)
	{
		return (double)obj.GetValue(YPercentProperty);
	}

	public static void SetYPercent(DependencyObject obj, double value)
	{
		obj.SetValue(YPercentProperty, (object)value);
	}

	private static void OnPercentChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (VisualTreeHelper.GetParent(sender) is PercentCanvas percentCanvas)
		{
			((UIElement)percentCanvas).InvalidateArrange();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	protected override Size MeasureOverride(Size finalSize)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Size val = new Size(double.PositiveInfinity, double.PositiveInfinity);
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			if (item != null)
			{
				item.Measure(val);
			}
		}
		return default;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	protected override Size ArrangeOverride(Size arrangeSize)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			if (item != null)
			{
				double num = GetXPercent((DependencyObject)(object)item) * arrangeSize.Width;
				double num2 = GetYPercent((DependencyObject)(object)item) * arrangeSize.Height;
				item.Arrange(new Rect(new Point(num, num2), item.DesiredSize));
			}
		}
		return arrangeSize;
	}

	public double GetXPercentFromPoint(Point pt)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Size renderSize = ((UIElement)this).RenderSize;
		if (renderSize.Width == 0.0)
		{
			return 0.0;
		}
		double x = pt.X;
		Size renderSize2 = ((UIElement)this).RenderSize;
		return x / renderSize2.Width;
	}

	public double GetYPercentFromPoint(Point pt)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Size renderSize = ((UIElement)this).RenderSize;
		if (renderSize.Height == 0.0)
		{
			return 0.0;
		}
		double y = pt.Y;
		Size renderSize2 = ((UIElement)this).RenderSize;
		return y / renderSize2.Height;
	}

	static PercentCanvas()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
	}
}
