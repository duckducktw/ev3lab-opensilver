using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class ResizeAdorner : Adorner, ISoftSelectionAdorder
{
	private const double EdgeMoveThumbMargin = -7.0;

	private const double DefaultPadding = -7.0;

	private IResizeAdornerHelper _resizeAdornerHelper;

	private readonly VisualCollection _visualChildren;

	private MoveThumb _bottomLeft;

	private MoveThumb _bottomRight;

	private MoveThumb _topLeft;

	private MoveThumb _topRight;

	private MoveThumb _left;

	private MoveThumb _right;

	private MoveThumb _top;

	private MoveThumb _bottom;

	protected internal MoveThumb TopLeftThumb => _topLeft;

	protected internal MoveThumb TopRightThumb => _topRight;

	protected internal MoveThumb BottomLeftThumb => _bottomLeft;

	protected internal MoveThumb BottomRightThumb => _bottomRight;

	protected internal MoveThumb LeftThumb => _left;

	protected internal MoveThumb RightThumb => _right;

	protected internal MoveThumb BottomThumb => _bottom;

	protected internal MoveThumb TopThumb => _top;

	protected override int VisualChildrenCount => _visualChildren.Count;

	public ResizeAdorner(UIElement adornedElement, bool softSelect)
		: base(adornedElement)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		_resizeAdornerHelper = new ResizeAdornerHelper((FrameworkElement)adornedElement);
		_visualChildren = new VisualCollection((UIElement)(object)this);
		ResizeDirection directions = ResizeDirection.All;
		if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)adornedElement) is IResizableItem resizableItem)
		{
			directions = resizableItem.ResizeDirections;
		}
		Init(softSelect, directions);
	}

	public ResizeAdorner(UIElement adornedElement, bool softSelect, ResizeDirection directions)
		: this(adornedElement, softSelect, directions, null)
	{
	}

	public ResizeAdorner(UIElement adornedElement, bool softSelect, ResizeDirection directions, IResizeAdornerHelper resizeAdornerHelper)
		: base(adornedElement)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		if (resizeAdornerHelper != null)
		{
			_resizeAdornerHelper = resizeAdornerHelper;
		}
		else
		{
			_resizeAdornerHelper = new ResizeAdornerHelper((FrameworkElement)adornedElement);
		}
		_visualChildren = new VisualCollection((UIElement)(object)this);
		Init(softSelect, directions);
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new ScaleTransform();
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualChildren[index];
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect((FrameworkElement)AdornedElement, (FrameworkElement)(object)this);
		Size desiredSize = ((UIElement)_topLeft).DesiredSize;
		double width = desiredSize.Width;
		Size desiredSize2 = ((UIElement)_topLeft).DesiredSize;
		double height = desiredSize2.Height;
		((UIElement)_topLeft).Arrange(new Rect(visualBoundingRect.Left - width - -7.0, visualBoundingRect.Top - height - -7.0, width, height));
		((UIElement)_topRight).Arrange(new Rect(visualBoundingRect.Right + -7.0, visualBoundingRect.Top - height - -7.0, width, height));
		((UIElement)_bottomLeft).Arrange(new Rect(visualBoundingRect.Left - width - -7.0, visualBoundingRect.Bottom + -7.0, width, height));
		((UIElement)_bottomRight).Arrange(new Rect(visualBoundingRect.Right + -7.0, visualBoundingRect.Bottom + -7.0, width, height));
		Size desiredSize3 = ((UIElement)_left).DesiredSize;
		double width2 = desiredSize3.Width;
		Size desiredSize4 = ((UIElement)_left).DesiredSize;
		double height2 = desiredSize4.Height;
		double num = (visualBoundingRect.Top + visualBoundingRect.Bottom) / 2.0 - height2 / 2.0;
		Size desiredSize5 = ((UIElement)_right).DesiredSize;
		double width3 = desiredSize5.Width;
		Size desiredSize6 = ((UIElement)_right).DesiredSize;
		double height3 = desiredSize6.Height;
		double num2 = (visualBoundingRect.Top + visualBoundingRect.Bottom) / 2.0 - height3 / 2.0;
		Size desiredSize7 = ((UIElement)_top).DesiredSize;
		double width4 = desiredSize7.Width;
		Size desiredSize8 = ((UIElement)_top).DesiredSize;
		double height4 = desiredSize8.Height;
		double num3 = (visualBoundingRect.Left + visualBoundingRect.Right) / 2.0 - width4 / 2.0;
		Size desiredSize9 = ((UIElement)_bottom).DesiredSize;
		double width5 = desiredSize9.Width;
		Size desiredSize10 = ((UIElement)_bottom).DesiredSize;
		double height5 = desiredSize10.Height;
		double num4 = (visualBoundingRect.Left + visualBoundingRect.Right) / 2.0 - width5 / 2.0;
		((UIElement)_left).Arrange(new Rect(visualBoundingRect.Left - width2 - -7.0, num, width2, height2));
		((UIElement)_right).Arrange(new Rect(visualBoundingRect.Right + -7.0, num2, width3, height3));
		((UIElement)_top).Arrange(new Rect(num3, visualBoundingRect.Top - height4 - -7.0, width4, height4));
		((UIElement)_bottom).Arrange(new Rect(num4, visualBoundingRect.Bottom + -7.0, width5, height5));
		return finalSize;
	}

	private void HandleDragStarted(object sender, DragStartedEventArgs e)
	{
		StartDrag(sender);
	}

	private void HandleDragDelta(object sender, DragDeltaEventArgs args)
	{
		DragDelta(sender);
	}

	private void HandleDragCompleted(object sender, DragCompletedEventArgs e)
	{
		DragCompleted();
	}

	private void StartDrag(object sender)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		SelectionTool.GetSelectionTool((DependencyObject)(object)this).SelectItem((FrameworkElement)AdornedElement, deselectOthers: true);
		AdornerManager.GetAdornerManager((DependencyObject)(object)this).HideAllAdorners(this, this);
		((FrameworkElement)(object)this).InvalidateVisual();
		ResizeDirection direction = DetermineResizeDirection((MoveThumb)sender);
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
		UIPosition position = new UIPosition((FrameworkElement)(object)parentPanel);
		Point asModelPosition = position.GetAsModelPosition((FrameworkElement)(object)parentPanel);
		_resizeAdornerHelper.StartDrag(direction, asModelPosition);
	}

	private void DragDelta(object sender)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		ResizeDirection direction = DetermineResizeDirection((MoveThumb)sender);
		FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(FrameworkElement)AdornedElement);
		Point position = Mouse.GetPosition((UIElement)selectableElement.Parent);
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
		if (parentPanel != null)
		{
			UIPosition position2 = new UIPosition((FrameworkElement)(object)parentPanel);
			Point asModelPosition = position2.GetAsModelPosition((FrameworkElement)(object)parentPanel);
			double num = DesignerSurfaceProperties.GetMinElementSize((DependencyObject)(object)parentPanel);
			double num2 = DesignerSurfaceProperties.GetMinElementSize((DependencyObject)(object)parentPanel);
			IResizableItem nonInheritedInterface = DesignerNodeHelpers.GetNonInheritedInterface<IResizableItem>((DependencyObject)(object)AdornedElement);
			if (nonInheritedInterface != null)
			{
				num = Math.Max(num, nonInheritedInterface.MinWidth);
				num2 = Math.Max(num2, nonInheritedInterface.MinHeight);
			}
			_resizeAdornerHelper.DoDragDelta(position, direction, asModelPosition, num, num2);
		}
	}

	private void DragCompleted()
	{
		AdornerManager.GetAdornerManager((DependencyObject)(object)this).RestoreHiddenAdorners(this);
		((FrameworkElement)(object)this).InvalidateVisual();
		_resizeAdornerHelper.CompleteTransaction(cancel: false);
	}

	private void Init(bool softSelect, ResizeDirection directions)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected Obj, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected Obj, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected Obj, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected Obj, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected Obj, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected Obj, but got Unknown
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected Obj, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected Obj, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected Obj, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected Obj, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		Canvas.SetZIndex((UIElement)(object)this, 1);
		CreateResizeThumbs(softSelect);
		_topLeft.DragDelta += HandleDragDelta;
		_topRight.DragDelta += HandleDragDelta;
		_bottomLeft.DragDelta += HandleDragDelta;
		_bottomRight.DragDelta += HandleDragDelta;
		_left.DragDelta += HandleDragDelta;
		_right.DragDelta += HandleDragDelta;
		_top.DragDelta += HandleDragDelta;
		_bottom.DragDelta += HandleDragDelta;
		_topLeft.DragStarted += HandleDragStarted;
		_topRight.DragStarted += HandleDragStarted;
		_bottomLeft.DragStarted += HandleDragStarted;
		_bottomRight.DragStarted += HandleDragStarted;
		_left.DragStarted += HandleDragStarted;
		_right.DragStarted += HandleDragStarted;
		_top.DragStarted += HandleDragStarted;
		_bottom.DragStarted += HandleDragStarted;
		_topLeft.DragCompleted += HandleDragCompleted;
		_topRight.DragCompleted += HandleDragCompleted;
		_bottomLeft.DragCompleted += HandleDragCompleted;
		_bottomRight.DragCompleted += HandleDragCompleted;
		_left.DragCompleted += HandleDragCompleted;
		_right.DragCompleted += HandleDragCompleted;
		_top.DragCompleted += HandleDragCompleted;
		_bottom.DragCompleted += HandleDragCompleted;
		if ((directions & ResizeDirection.TopLeft) == 0)
		{
			((UIElement)_topLeft).Opacity = 0.0;
			((UIElement)_topLeft).IsHitTestVisible = false;
		}
		if ((directions & ResizeDirection.TopRight) == 0)
		{
			((UIElement)_topRight).Opacity = 0.0;
			((UIElement)_topRight).IsHitTestVisible = false;
		}
		if ((directions & ResizeDirection.BottomLeft) == 0)
		{
			((UIElement)_bottomLeft).Opacity = 0.0;
			((UIElement)_bottomLeft).IsHitTestVisible = false;
		}
		if ((directions & ResizeDirection.BottomRight) == 0)
		{
			((UIElement)_bottomRight).Opacity = 0.0;
			((UIElement)_bottomRight).IsHitTestVisible = false;
		}
		if ((directions & ResizeDirection.Left) == 0)
		{
			((UIElement)_left).Opacity = 0.0;
			((UIElement)_left).IsHitTestVisible = false;
		}
		if ((directions & ResizeDirection.Right) == 0)
		{
			((UIElement)_right).Opacity = 0.0;
			((UIElement)_right).IsHitTestVisible = false;
		}
		if ((directions & ResizeDirection.Top) == 0)
		{
			((UIElement)_top).Opacity = 0.0;
			((UIElement)_top).IsHitTestVisible = false;
		}
		if ((directions & ResizeDirection.Bottom) == 0)
		{
			((UIElement)_bottom).Opacity = 0.0;
			((UIElement)_bottom).IsHitTestVisible = false;
		}
		if (softSelect)
		{
			DesignerNodeHelpers.ApplyAdornerCreateAnimation((UIElement)(object)this);
		}
	}

	private ResizeDirection DetermineResizeDirection(MoveThumb moveThumb)
	{
		if (((object)moveThumb).Equals((object?)_topLeft))
		{
			return ResizeDirection.TopLeft;
		}
		if (((object)moveThumb).Equals((object?)_top))
		{
			return ResizeDirection.Top;
		}
		if (((object)moveThumb).Equals((object?)_topRight))
		{
			return ResizeDirection.TopRight;
		}
		if (((object)moveThumb).Equals((object?)_right))
		{
			return ResizeDirection.Right;
		}
		if (((object)moveThumb).Equals((object?)_bottomRight))
		{
			return ResizeDirection.BottomRight;
		}
		if (((object)moveThumb).Equals((object?)_bottom))
		{
			return ResizeDirection.Bottom;
		}
		if (((object)moveThumb).Equals((object?)_bottomLeft))
		{
			return ResizeDirection.BottomLeft;
		}
		if (((object)moveThumb).Equals((object?)_left))
		{
			return ResizeDirection.Left;
		}
		throw new InvalidOperationException("Could not determine which direction to resize.");
	}

	private void BuildResizeThumb(ref MoveThumb thumb, Cursor customizedCursor, bool softSelect, ResizeDirection direction)
	{
		if (thumb == null)
		{
			if (direction == ResizeDirection.Left || direction == ResizeDirection.Right || direction == ResizeDirection.Top || direction == ResizeDirection.Bottom)
			{
				thumb = new EdgeMoveThumb();
			}
			else
			{
				thumb = new MoveThumb();
			}
			((FrameworkElement)thumb).Width = 15.0;
			((FrameworkElement)thumb).Height = 15.0;
			thumb.HardSelected = !softSelect;
			((FrameworkElement)thumb).Cursor = customizedCursor;
			_visualChildren.Add((UIElement)(object)thumb);
		}
	}

	private void SetColors(bool soft)
	{
		_bottomLeft.HardSelected = !soft;
		_bottomRight.HardSelected = !soft;
		_topLeft.HardSelected = !soft;
		_topRight.HardSelected = !soft;
		_left.HardSelected = !soft;
		_right.HardSelected = !soft;
		_top.HardSelected = !soft;
		_bottom.HardSelected = !soft;
	}

	private void CreateResizeThumbs(bool softSelect)
	{
		BuildResizeThumb(ref _topLeft, Cursors.SizeNWSE, softSelect, ResizeDirection.TopLeft);
		BuildResizeThumb(ref _topRight, Cursors.SizeNESW, softSelect, ResizeDirection.TopRight);
		BuildResizeThumb(ref _bottomLeft, Cursors.SizeNESW, softSelect, ResizeDirection.BottomLeft);
		BuildResizeThumb(ref _bottomRight, Cursors.SizeNWSE, softSelect, ResizeDirection.BottomRight);
		BuildResizeThumb(ref _left, Cursors.SizeWE, softSelect, ResizeDirection.Left);
		BuildResizeThumb(ref _right, Cursors.SizeWE, softSelect, ResizeDirection.Right);
		BuildResizeThumb(ref _top, Cursors.SizeNS, softSelect, ResizeDirection.Top);
		BuildResizeThumb(ref _bottom, Cursors.SizeNS, softSelect, ResizeDirection.Bottom);
	}

	public void UpdateToHardSelection()
	{
		DesignerNodeHelpers.CancelAdornerCreateAnimation((UIElement)(object)this);
		SetColors(soft: false);
	}
}
