using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Core;

namespace NationalInstruments.X3.X3VI.Design.Designer;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Zoomable", Justification = "TODO")]
public class ZoomableDiagramAdorner : ContentAdorner
{
	public ZoomableDiagramAdorner(UIElement adornedElement, FrameworkElement adornerControl)
		: base(adornedElement, adornerControl)
	{
	}

	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Transform val = null;
		try
		{
			GeneralTransform val2 = AdornedElement.TransformToVisual((UIElement)(object)this);
			val = (Transform)(object)((val2 is Transform) ? val2 : null);
		}
		catch (ArgumentException)
		{
		}
		if (val != null)
		{
			((UIElement)Child).RenderTransform = val;
		}
		FrameworkElement child = Child;
		Size desiredSize = AdornedElement.DesiredSize;
		child.Width = desiredSize.Width;
		FrameworkElement child2 = Child;
		Size desiredSize2 = AdornedElement.DesiredSize;
		child2.Height = desiredSize2.Height;
		((UIElement)Child).Measure(constraint);
		return ((UIElement)Child).DesiredSize;
	}
}
