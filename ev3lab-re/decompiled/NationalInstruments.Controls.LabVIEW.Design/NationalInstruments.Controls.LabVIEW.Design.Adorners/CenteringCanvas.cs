using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class CenteringCanvas : Panel
{
	public static readonly DependencyProperty HorizontalProperty = DependencyProperty.RegisterAttached("Horizontal", typeof(double), typeof(CenteringCanvas), new PropertyMetadata((object)double.NaN, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		UIElement val = (UIElement)(object)((sender is UIElement) ? sender : null);
		if (val != null && VisualTreeWalker.GetParent((DependencyObject)(object)val) is CenteringCanvas centeringCanvas)
		{
			((UIElement)centeringCanvas).InvalidateArrange();
		}
	})));

	public static readonly DependencyProperty VerticalProperty = DependencyProperty.RegisterAttached("Vertical", typeof(double), typeof(CenteringCanvas), new PropertyMetadata((object)double.NaN, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		UIElement val = (UIElement)(object)((sender is UIElement) ? sender : null);
		if (val != null && VisualTreeHelper.GetParent((DependencyObject)(object)val) is CenteringCanvas centeringCanvas)
		{
			((UIElement)centeringCanvas).InvalidateArrange();
		}
	})));

	public static double GetHorizontal(DependencyObject obj)
	{
		return (double)obj.GetValue(HorizontalProperty);
	}

	public static void SetHorizontal(DependencyObject obj, double value)
	{
		obj.SetValue(HorizontalProperty, (object)value);
	}

	public static double GetVertical(DependencyObject obj)
	{
		return (double)obj.GetValue(VerticalProperty);
	}

	public static void SetVertical(DependencyObject obj, double value)
	{
		obj.SetValue(VerticalProperty, (object)value);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			double vertical = GetVertical((DependencyObject)(object)item);
			double horizontal = GetHorizontal((DependencyObject)(object)item);
			double num = 0.0;
			if (!double.IsNaN(vertical))
			{
				Size desiredSize = item.DesiredSize;
				num = vertical - desiredSize.Height / 2.0;
			}
			double num2 = 0.0;
			if (!double.IsNaN(horizontal))
			{
				Size desiredSize2 = item.DesiredSize;
				num2 = horizontal - desiredSize2.Width / 2.0;
			}
			item.Arrange(new Rect(new Point(num2, num), item.DesiredSize));
		}
		return finalSize;
	}

	protected override Size MeasureOverride(Size constraint)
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

	static CenteringCanvas()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
	}
}
