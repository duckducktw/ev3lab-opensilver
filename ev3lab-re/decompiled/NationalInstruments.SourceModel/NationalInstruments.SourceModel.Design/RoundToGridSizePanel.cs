using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.SourceModel.Design;

public class RoundToGridSizePanel : Panel
{
	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		Size val = new Size(0.0, 0.0);
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			UIElement val2 = item;
			if (val2 != null)
			{
				val2.Measure(availableSize);
				Size desiredSize = val2.DesiredSize;
				if (desiredSize.Width > val.Width)
				{
					Size desiredSize2 = val2.DesiredSize;
					val.Width = desiredSize2.Width;
				}
				Size desiredSize3 = val2.DesiredSize;
				if (desiredSize3.Height > val.Height)
				{
					Size desiredSize4 = val2.DesiredSize;
					val.Height = desiredSize4.Height;
				}
			}
		}
		val = DesignerSurfaceProperties.RoundToGrid((DependencyObject)(object)this, val, 1);
		return val;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected I4, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected I4, but got Unknown
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			UIElement val = item;
			if (val == null)
			{
				continue;
			}
			Rect val2 = new Rect(new Point(0.0, 0.0), val.DesiredSize);
			FrameworkElement val3 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
			if (val3 != null)
			{
				HorizontalAlignment horizontalAlignment = val3.HorizontalAlignment;
				switch ((int)horizontalAlignment)
				{
				case 1:
					val2.X += (finalSize.Width - val2.Width) / 2.0;
					break;
				case 3:
					val2.Width = finalSize.Width;
					break;
				case 2:
					val2.X = finalSize.Width - val2.Width;
					break;
				}
				VerticalAlignment verticalAlignment = val3.VerticalAlignment;
				switch ((int)verticalAlignment)
				{
				case 1:
					val2.Y += (finalSize.Height - val2.Height) / 2.0;
					break;
				case 3:
					val2.Height = finalSize.Height;
					break;
				case 2:
					val2.Y = finalSize.Height - val2.Height;
					break;
				}
			}
			val.Arrange(val2);
		}
		return base.ArrangeOverride(finalSize);
	}
}
