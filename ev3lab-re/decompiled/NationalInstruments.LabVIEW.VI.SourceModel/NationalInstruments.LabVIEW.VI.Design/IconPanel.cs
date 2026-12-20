using System.Collections;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.VI.Design;

public class IconPanel : Panel
{
	public IconPanel()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		((FrameworkElement)this).Loaded += HandleLoaded;
		DesignerSurfaceProperties.SetRoundDuringMovement((DependencyObject)(object)this, round: false);
		DesignerSurfaceProperties.SetSnapToGridSize((DependencyObject)(object)this, new Size(0.1, 0.1));
		DesignerSurfaceProperties.SetMinElementSize((DependencyObject)(object)this, 0.1);
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		((UIElement)this).InvalidateMeasure();
		((UIElement)this).InvalidateArrange();
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		foreach (FrameworkElement item in ((IEnumerable)((Panel)this).Children).OfType<FrameworkElement>())
		{
			((UIElement)item).Measure(availableSize);
		}
		if (double.IsInfinity(availableSize.Width) || double.IsInfinity(availableSize.Height))
		{
			return ((UIElement)this).DesiredSize;
		}
		return availableSize;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		foreach (FrameworkElement item in ((IEnumerable)((Panel)this).Children).OfType<FrameworkElement>())
		{
			double num = 0.0;
			double num2 = 0.0;
			Size desiredSize = ((UIElement)this).DesiredSize;
			double num3 = desiredSize.Width;
			Size desiredSize2 = ((UIElement)this).DesiredSize;
			double num4 = desiredSize2.Height;
			if ((int)item.HorizontalAlignment == 0)
			{
				Size desiredSize3 = ((UIElement)this).DesiredSize;
				num3 = desiredSize3.Width * 1000000000.0;
			}
			if ((int)item.VerticalAlignment == 0)
			{
				Size desiredSize4 = ((UIElement)this).DesiredSize;
				num4 = desiredSize4.Height * 1000000000.0;
			}
			((UIElement)item).Arrange(new Rect(num, num2, num3, num4));
		}
		return finalSize;
	}
}
