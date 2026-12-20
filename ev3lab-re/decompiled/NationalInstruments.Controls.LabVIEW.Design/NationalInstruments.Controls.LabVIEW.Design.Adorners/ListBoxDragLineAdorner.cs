using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class ListBoxDragLineAdorner : DragLineAdorner, IDesignerParentAdorner
{
	public ListBox ListBox
	{
		get
		{
			UIElement adornedElement = AdornedElement;
			return (ListBox)(object)((adornedElement is ListBox) ? adornedElement : null);
		}
	}

	public ListBoxModelElement Model => DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)ListBox) as ListBoxModelElement;

	public ListBoxDragLineAdorner(ListBox listBox)
		: base((UIElement)(object)listBox)
	{
	}

	public void UpdatePositions(IEnumerable<ReparentingInformation> infos)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		ListBox listBox = ListBox;
		UIHelpers.GetVisualBoundingRect((FrameworkElement)(object)listBox, (FrameworkElement)(object)listBox);
		Point position = infos.First().NewPoint.GetPosition((UIElement)(object)listBox);
		position.X = 0.0;
		FrameworkElement val = Model.ItemFromPosition(infos.First().NewPoint, infos.First().EditControl);
		if (val != null)
		{
			Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect(val, (FrameworkElement)(object)listBox);
			if (position.Y > visualBoundingRect.Bottom)
			{
				position.Y = visualBoundingRect.Bottom;
				val = null;
			}
			else
			{
				position.Y = visualBoundingRect.Top;
			}
		}
		else if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)listBox).Items).Count == 0)
		{
			position.Y = 4.0;
		}
		else
		{
			FrameworkElement element = (FrameworkElement)((PresentationFrameworkCollection<object>)(object)((ItemsControl)listBox).Items)[((PresentationFrameworkCollection<object>)(object)((ItemsControl)listBox).Items).Count - 1];
			Rect visualBoundingRect2 = UIHelpers.GetVisualBoundingRect(element, (FrameworkElement)(object)listBox);
			position.Y = visualBoundingRect2.Bottom;
		}
		Position = new UIPosition((UIElement)(object)listBox, position);
	}
}
