using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class SnapMoveSizeHelper
{
	private const double SnapFieldSize = 5.0;

	private AdornerLayer _adornerLayer;

	private ArrangementLines _horizArrangeLines;

	private AlignmentLines _horizSnapLines;

	private Point _initialPoint;

	private SnapLinesAdorner _snapAdorner;

	private Dictionary<FrameworkElement, Point> _startOffset;

	private Dictionary<FrameworkElement, UIPosition> _startSizesAnchorPoint;

	private Dictionary<FrameworkElement, Rect> _startSizesBounds;

	private ArrangementLines _vertArrangeLines;

	private AlignmentLines _vertSnapLines;

	public Dictionary<FrameworkElement, Point> StartOffset => _startOffset;

	public void BeginMoveSize(FrameworkElement sizedElement)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement val = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)sizedElement);
		if (val == null)
		{
			val = sizedElement;
		}
		Rect elementRect = DesignerNodeHelpers.GetElementRect((UIElement)(object)val);
		_initialPoint = new Point(elementRect.Left, elementRect.Top);
	}

	public void BeginSnapMoveElements(UIPosition current, IEnumerable<FrameworkElement> elementsToMove, Point? forceOffset)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		_startOffset = new Dictionary<FrameworkElement, Point>();
		foreach (FrameworkElement item in elementsToMove)
		{
			if (item == null || _startOffset.ContainsKey(item))
			{
				continue;
			}
			if (!forceOffset.HasValue)
			{
				IViewElement viewElement = DesignerNodeHelpers.GetViewElement((DependencyObject)(object)item);
				DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)item);
				Panel val = (Panel)(object)((parent is Panel) ? parent : null);
				if (viewElement != null && val != null)
				{
					Point asModelPosition = current.GetAsModelPosition((FrameworkElement)(object)val);
					Point value = new Point(asModelPosition.X - viewElement.Left, asModelPosition.Y - viewElement.Top);
					_startOffset.Add(item, value);
				}
				else
				{
					_startOffset.Add(item, current.GetPosition((UIElement)(object)item));
				}
			}
			else
			{
				_startOffset.Add(item, forceOffset.Value);
			}
		}
	}

	public void BeginSnapSizeElements(UIPosition current, IEnumerable<FrameworkElement> elementsToSize)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		_startSizesAnchorPoint = new Dictionary<FrameworkElement, UIPosition>();
		_startSizesBounds = new Dictionary<FrameworkElement, Rect>();
		foreach (FrameworkElement item in elementsToSize)
		{
			_startSizesAnchorPoint.Add(item, current);
			IViewElement viewElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)item) as IViewElement;
			Rect bounds = viewElement.Bounds;
			_startSizesBounds.Add(item, bounds);
		}
	}

	public void Clear()
	{
		Clear(removeAdorner: true);
	}

	public void EndSnapping()
	{
		Clear(removeAdorner: true);
		if (_startOffset != null)
		{
			_startOffset.Clear();
		}
		if (_startSizesAnchorPoint != null)
		{
			_startSizesAnchorPoint.Clear();
		}
		if (_startSizesBounds != null)
		{
			_startSizesBounds.Clear();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "orig", Justification = "TODO")]
	public Rect SnapMaintainAspectRatio(Rect origElementRect, Point currentPoint, SizeMoveTypes type, bool allowNegative, Size originalSize)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		double width = currentPoint.X - origElementRect.Left;
		double height = currentPoint.Y - origElementRect.Top;
		double num = _initialPoint.X;
		double num2 = _initialPoint.Y;
		Rect result = default;
		if ((type & SizeMoveTypes.SizeLeft) != 0)
		{
			width = origElementRect.Right - currentPoint.X;
		}
		if ((type & SizeMoveTypes.SizeTop) != 0)
		{
			height = origElementRect.Bottom - currentPoint.Y;
		}
		SizeToAspectRatio(allowNegative, originalSize.Width, originalSize.Height, ref width, ref height);
		if ((type & SizeMoveTypes.SizeLeft) != 0)
		{
			num = origElementRect.Right - width;
		}
		if ((type & SizeMoveTypes.SizeTop) != 0)
		{
			num2 = origElementRect.Bottom - height;
		}
		result.X = ((width < 0.0) ? (num + width) : num);
		result.Width = Math.Abs(width);
		result.Y = ((height < 0.0) ? (num2 + height) : num2);
		result.Height = Math.Abs(height);
		return result;
	}

	public void SnapMoveElements(UIPosition current, Panel parent, Collection<FrameworkElement> elementsToMove, MovementDirection direction)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		if (elementsToMove == null || elementsToMove.Count == 0 || parent == null)
		{
			return;
		}
		FrameworkElement val = elementsToMove.Where((FrameworkElement element) => DesignerNodeProperties.GetMoveable((DependencyObject)(object)element) && DesignerNodeProperties.GetSnapTo((DependencyObject)(object)element)).FirstOrDefault();
		if (val == null)
		{
			val = elementsToMove[0];
		}
		ResetSnapAdorner(parent, val);
		Point delta = default;
		Point asModelPosition = current.GetAsModelPosition((FrameworkElement)(object)parent);
		double x = asModelPosition.X;
		Point val2 = _startOffset[val];
		asModelPosition.X = x - val2.X;
		double y = asModelPosition.Y;
		Point val3 = _startOffset[val];
		asModelPosition.Y = y - val3.Y;
		Rect elementRect = DesignerNodeHelpers.GetElementRect((UIElement)(object)val);
		delta = new Point(asModelPosition.X - elementRect.Left, asModelPosition.Y - elementRect.Y);
		Point val4 = SnapMoveSize(SizeMoveTypes.Move, parent, val, delta, elementsToMove);
		if (!double.IsNaN(val4.X) || !double.IsNaN(val4.Y))
		{
			delta = val4;
		}
		if (delta.X == 0.0 && delta.Y == 0.0)
		{
			return;
		}
		foreach (FrameworkElement item in elementsToMove)
		{
			if (!DesignerNodeProperties.GetMoveable((DependencyObject)(object)item))
			{
				continue;
			}
			Rect elementRect2 = DesignerNodeHelpers.GetElementRect((UIElement)(object)item);
			if (!DesignerNodeHelpers.IsInvalidBoundingRect(elementRect2))
			{
				switch (direction)
				{
				case MovementDirection.Any:
					DesignerNodeHelpers.SetElementPosition(item, new Point(elementRect2.Left + delta.X, elementRect2.Top + delta.Y));
					break;
				case MovementDirection.LeftRight:
					DesignerNodeHelpers.SetElementPosition(item, new Point(elementRect2.Left + delta.X, elementRect2.Top));
					break;
				case MovementDirection.UpDown:
					DesignerNodeHelpers.SetElementPosition(item, new Point(elementRect2.Left, elementRect2.Top + delta.Y));
					break;
				}
			}
		}
	}

	public Point SnapMoveSize(SizeMoveTypes type, FrameworkElement sizedElement, Point delta, Collection<FrameworkElement> selectedItems)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return SnapMoveSize(type, DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)sizedElement), sizedElement, delta, selectedItems);
	}

	public Point SnapMoveSize(SizeMoveTypes type, Panel parent, FrameworkElement sizedElement, Point delta, Collection<FrameworkElement> selectedItems)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		ResetSnapAdorner(parent, sizedElement);
		FrameworkElement val = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)sizedElement);
		if (val == null)
		{
			val = sizedElement;
		}
		UIElementCollection siblings = null;
		if (parent != null)
		{
			siblings = parent.Children;
		}
		double num = DesignerSurfaceProperties.GetMinElementSize((DependencyObject)(object)parent);
		double num2 = DesignerSurfaceProperties.GetMinElementSize((DependencyObject)(object)parent);
		IResizableItem nonInheritedInterface = DesignerNodeHelpers.GetNonInheritedInterface<IResizableItem>((DependencyObject)(object)sizedElement);
		if (nonInheritedInterface != null)
		{
			num = Math.Max(num, nonInheritedInterface.MinWidth);
			num2 = Math.Max(num2, nonInheritedInterface.MinHeight);
		}
		Size snapToGridSize = DesignerSurfaceProperties.GetSnapToGridSize((DependencyObject)(object)val);
		Rect elementRect = DesignerNodeHelpers.GetElementRect((UIElement)(object)val);
		UpdateMovedElementRect(elementRect, type, delta, num, num2, out var movedElementRect);
		Clear(removeAdorner: false);
		if (!KeyboardHelpers.IsShiftKeyDown())
		{
			bool snapToGrid = DesignerSurfaceProperties.GetSnapToGrid((DependencyObject)(object)val);
			bool snapToObjects = DesignerSurfaceProperties.GetSnapToObjects((DependencyObject)(object)val);
			if (snapToGrid)
			{
				SnapMovedElementRect(ref movedElementRect, type, val, snapToGridSize);
			}
			else if (snapToObjects)
			{
				if (selectedItems == null)
				{
					selectedItems = new Collection<FrameworkElement>();
				}
				if (!selectedItems.Contains(val))
				{
					selectedItems.Add(val);
				}
				List<Rect> siblingElementRects = GetSiblingElementRects(siblings, selectedItems);
				DirectionalSnapInfo directionalSnapInfo = new DirectionalSnapInfo();
				directionalSnapInfo.SnapScore = double.PositiveInfinity;
				directionalSnapInfo.SnapRect = default;
				directionalSnapInfo.SnapValue = movedElementRect.Top;
				if ((type & SizeMoveTypes.SizeBottom) != 0)
				{
					directionalSnapInfo.SnapValue = movedElementRect.Bottom;
				}
				UpdateVerticalSnapLines(siblingElementRects, type, movedElementRect, directionalSnapInfo, parent, num2);
				DirectionalSnapInfo directionalSnapInfo2 = new DirectionalSnapInfo();
				directionalSnapInfo2.SnapScore = double.PositiveInfinity;
				directionalSnapInfo2.SnapRect = default;
				directionalSnapInfo2.SnapValue = movedElementRect.Left;
				if ((type & SizeMoveTypes.SizeRight) != 0)
				{
					directionalSnapInfo2.SnapValue = movedElementRect.Right;
				}
				UpdateHorizontalSnapLines(siblingElementRects, type, movedElementRect, directionalSnapInfo2, parent, num);
				UpdateBasedOnSnapValue(ref movedElementRect, type, directionalSnapInfo2, directionalSnapInfo);
				if ((type & SizeMoveTypes.Move) != 0)
				{
					if (directionalSnapInfo.SnapScore < double.PositiveInfinity && directionalSnapInfo2.SnapScore == double.PositiveInfinity)
					{
						DoHorizontalArrangeSnap(movedElementRect, directionalSnapInfo, directionalSnapInfo2, siblingElementRects, parent);
					}
					if (directionalSnapInfo2.SnapScore < double.PositiveInfinity && directionalSnapInfo.SnapScore == double.PositiveInfinity)
					{
						DoVerticanArrangeSnap(movedElementRect, directionalSnapInfo, directionalSnapInfo2, siblingElementRects, parent);
					}
					movedElementRect.X = directionalSnapInfo2.SnapValue;
					movedElementRect.Y = directionalSnapInfo.SnapValue;
				}
			}
		}
		double num3 = movedElementRect.X - elementRect.X;
		if ((type & SizeMoveTypes.SizeRight) != 0)
		{
			num3 = movedElementRect.Width - elementRect.Width;
		}
		double num4 = movedElementRect.Y - elementRect.Y;
		if ((type & SizeMoveTypes.SizeBottom) != 0)
		{
			num4 = movedElementRect.Height - elementRect.Height;
		}
		ShowSnapLines((DependencyObject)(object)sizedElement);
		return new Point(num3, num4);
	}

	private void DoVerticanArrangeSnap(Rect movedElementRect, DirectionalSnapInfo vertSnapInfo, DirectionalSnapInfo horizSnapInfo, List<Rect> rectList, Panel parent)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		double num = VerticalDistanceBetweenRects(movedElementRect, horizSnapInfo.SnapRect);
		if (num == 0.0)
		{
			return;
		}
		foreach (Rect rect in rectList)
		{
			if (HorizontalDistanceBetweenRects(horizSnapInfo.SnapRect, rect) != 0.0)
			{
				continue;
			}
			double num2 = VerticalDistanceBetweenRects(horizSnapInfo.SnapRect, rect);
			double num3 = num2 - num;
			if (num2 != 0.0 && Math.Abs(num3) < 5.0 && num3 < vertSnapInfo.SnapScore)
			{
				vertSnapInfo.SnapScore = num3;
				vertSnapInfo.SnapValue = movedElementRect.Top - num3;
				Rect elementRect = new Rect(movedElementRect.Left, vertSnapInfo.SnapValue, movedElementRect.Width, movedElementRect.Height);
				_vertArrangeLines = new ArrangementLines(elementRect, parent, horizSnapInfo.SnapRect, rect, ArrangeType.Vertical);
				continue;
			}
			num2 = VerticalDistanceBetweenRects(rect, movedElementRect);
			num3 = num2 - num;
			if (num2 != 0.0 && Math.Abs(num3) < 5.0 && num3 < vertSnapInfo.SnapScore)
			{
				vertSnapInfo.SnapScore = num3;
				vertSnapInfo.SnapValue = movedElementRect.Top - num3 / 2.0;
				Rect elementRect2 = new Rect(movedElementRect.Left, vertSnapInfo.SnapValue, movedElementRect.Width, movedElementRect.Height);
				_vertArrangeLines = new ArrangementLines(elementRect2, parent, horizSnapInfo.SnapRect, rect, ArrangeType.VerticalCentered);
			}
		}
	}

	private void DoHorizontalArrangeSnap(Rect movedElementRect, DirectionalSnapInfo vertSnapInfo, DirectionalSnapInfo horizSnapInfo, List<Rect> rectList, Panel parent)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		double num = HorizontalDistanceBetweenRects(movedElementRect, vertSnapInfo.SnapRect);
		if (num == 0.0)
		{
			return;
		}
		foreach (Rect rect in rectList)
		{
			if (VerticalDistanceBetweenRects(vertSnapInfo.SnapRect, rect) != 0.0)
			{
				continue;
			}
			double num2 = HorizontalDistanceBetweenRects(vertSnapInfo.SnapRect, rect);
			double num3 = num2 - num;
			if (num2 != 0.0 && Math.Abs(num3) < 5.0 && num3 < horizSnapInfo.SnapScore)
			{
				horizSnapInfo.SnapScore = num3;
				horizSnapInfo.SnapValue = movedElementRect.Left - num3;
				Rect elementRect = new Rect(horizSnapInfo.SnapValue, movedElementRect.Top, movedElementRect.Width, movedElementRect.Height);
				_horizArrangeLines = new ArrangementLines(elementRect, parent, vertSnapInfo.SnapRect, rect, ArrangeType.Horizontal);
				continue;
			}
			num2 = HorizontalDistanceBetweenRects(rect, movedElementRect);
			num3 = num2 - num;
			if (num2 != 0.0 && Math.Abs(num3) < 5.0 && num3 < horizSnapInfo.SnapScore)
			{
				horizSnapInfo.SnapScore = num3;
				horizSnapInfo.SnapValue = movedElementRect.Left - num3 / 2.0;
				Rect elementRect2 = new Rect(horizSnapInfo.SnapValue, movedElementRect.Top, movedElementRect.Width, movedElementRect.Height);
				_horizArrangeLines = new ArrangementLines(elementRect2, parent, vertSnapInfo.SnapRect, rect, ArrangeType.HorizontalCentered);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void UpdateBasedOnSnapValue(ref Rect movedElementRect, SizeMoveTypes type, DirectionalSnapInfo horizSnapInfo, DirectionalSnapInfo vertSnapInfo)
	{
		if ((type & SizeMoveTypes.SizeRight) != 0)
		{
			movedElementRect.Width = horizSnapInfo.SnapValue - movedElementRect.Left;
		}
		else
		{
			movedElementRect.X = horizSnapInfo.SnapValue;
		}
		if ((type & SizeMoveTypes.SizeBottom) != 0)
		{
			movedElementRect.Height = vertSnapInfo.SnapValue - movedElementRect.Top;
		}
		else
		{
			movedElementRect.Y = vertSnapInfo.SnapValue;
		}
	}

	private void UpdateHorizontalSnapLines(List<Rect> rectList, SizeMoveTypes type, Rect movedElementRect, DirectionalSnapInfo horizSnapInfo, Panel parent, double minWidth)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		foreach (Rect rect in rectList)
		{
			Rect current = rect;
			if (((type & SizeMoveTypes.Move) != 0 || (type & SizeMoveTypes.SizeLeft) != 0) && Math.Abs(current.Left - movedElementRect.Left) <= 5.0)
			{
				double num = Math.Abs(VerticalDistanceBetweenRects(movedElementRect, current));
				if (num < horizSnapInfo.SnapScore)
				{
					horizSnapInfo.SnapScore = num;
					horizSnapInfo.SnapRect = current;
					horizSnapInfo.SnapValue = current.X;
					Rect elementRect = movedElementRect;
					elementRect.X = horizSnapInfo.SnapValue;
					_horizSnapLines = new AlignmentLines(parent, elementRect, current, AlignType.Left);
				}
			}
			if (((type & SizeMoveTypes.Move) == 0 && (type & SizeMoveTypes.SizeRight) == 0) || !(Math.Abs(current.Right - movedElementRect.Right) <= 5.0))
			{
				continue;
			}
			double num2 = Math.Abs(VerticalDistanceBetweenRects(movedElementRect, current));
			if (num2 < horizSnapInfo.SnapScore && current.Right - movedElementRect.Left > minWidth)
			{
				horizSnapInfo.SnapScore = num2;
				horizSnapInfo.SnapRect = current;
				Rect elementRect2 = movedElementRect;
				if ((type & SizeMoveTypes.SizeRight) != 0)
				{
					horizSnapInfo.SnapValue = current.Right;
					elementRect2.Width = Math.Max(0.0, horizSnapInfo.SnapValue - elementRect2.Left);
				}
				else
				{
					horizSnapInfo.SnapValue = current.Right - movedElementRect.Width;
					elementRect2.X = horizSnapInfo.SnapValue;
				}
				_horizSnapLines = new AlignmentLines(parent, elementRect2, current, AlignType.Right);
			}
		}
	}

	private void UpdateVerticalSnapLines(List<Rect> rectList, SizeMoveTypes type, Rect movedElementRect, DirectionalSnapInfo vertSnapInfo, Panel parent, double minHeight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		foreach (Rect rect in rectList)
		{
			Rect current = rect;
			if (((type & SizeMoveTypes.Move) != 0 || (type & SizeMoveTypes.SizeTop) != 0) && Math.Abs(current.Top - movedElementRect.Top) <= 5.0)
			{
				double num = Math.Abs(HorizontalDistanceBetweenRects(movedElementRect, current));
				if (num < vertSnapInfo.SnapScore)
				{
					vertSnapInfo.SnapScore = num;
					vertSnapInfo.SnapRect = current;
					vertSnapInfo.SnapValue = current.Top;
					Rect elementRect = movedElementRect;
					elementRect.Y = vertSnapInfo.SnapValue;
					_vertSnapLines = new AlignmentLines(parent, elementRect, current, AlignType.Top);
				}
			}
			if (((type & SizeMoveTypes.Move) == 0 && (type & SizeMoveTypes.SizeBottom) == 0) || !(Math.Abs(current.Bottom - movedElementRect.Bottom) <= 5.0))
			{
				continue;
			}
			double num2 = Math.Abs(HorizontalDistanceBetweenRects(movedElementRect, current));
			if (num2 < vertSnapInfo.SnapScore && current.Bottom - movedElementRect.Top > minHeight)
			{
				vertSnapInfo.SnapScore = num2;
				vertSnapInfo.SnapRect = current;
				if ((type & SizeMoveTypes.SizeBottom) != 0)
				{
					vertSnapInfo.SnapValue = current.Bottom;
				}
				else
				{
					vertSnapInfo.SnapValue = current.Bottom - movedElementRect.Height;
				}
				Rect elementRect2 = movedElementRect;
				elementRect2.Height = Math.Max(0.0, current.Bottom - elementRect2.Top);
				_vertSnapLines = new AlignmentLines(parent, elementRect2, current, AlignType.Bottom);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private List<Rect> GetSiblingElementRects(UIElementCollection siblings, Collection<FrameworkElement> selectedItems)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		List<Rect> list = new List<Rect>();
		if (siblings != null)
		{
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)siblings)
			{
				FrameworkElement val = (FrameworkElement)(object)((item is FrameworkElement) ? item : null);
				if (item != null)
				{
					FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement((DependencyObject)(object)val);
					if (selectableElement != null && !selectedItems.Contains(selectableElement) && DesignerNodeProperties.GetSnapTo((DependencyObject)(object)selectableElement))
					{
						list.Add(DesignerNodeHelpers.GetElementRect((UIElement)(object)val));
					}
				}
			}
		}
		return list;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SnapMovedElementRect(ref Rect movedElementRect, SizeMoveTypes type, FrameworkElement element, Size gridSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Point snapToGridOffset = DesignerNodeProperties.GetSnapToGridOffset((DependencyObject)(object)element);
		snapToGridOffset.X %= gridSize.Width;
		snapToGridOffset.Y %= gridSize.Height;
		if ((type & SizeMoveTypes.Move) != 0)
		{
			movedElementRect.X = gridSize.Width * Math.Round(movedElementRect.Left / gridSize.Width) + snapToGridOffset.X;
			movedElementRect.Y = gridSize.Height * Math.Round(movedElementRect.Top / gridSize.Height) + snapToGridOffset.Y;
		}
		if ((type & SizeMoveTypes.SizeRight) != 0)
		{
			movedElementRect.Width = gridSize.Width * Math.Round(movedElementRect.Width / gridSize.Width);
		}
		else if ((type & SizeMoveTypes.SizeLeft) != 0)
		{
			double x = movedElementRect.X;
			movedElementRect.X = gridSize.Width * Math.Round((movedElementRect.X - snapToGridOffset.X) / gridSize.Width) + snapToGridOffset.X;
			movedElementRect.Width += x - movedElementRect.X;
		}
		if ((type & SizeMoveTypes.SizeBottom) != 0)
		{
			movedElementRect.Height = gridSize.Height * Math.Round(movedElementRect.Height / gridSize.Height);
		}
		else if ((type & SizeMoveTypes.SizeTop) != 0)
		{
			double y = movedElementRect.Y;
			movedElementRect.Y = gridSize.Height * Math.Round((movedElementRect.Y - snapToGridOffset.Y) / gridSize.Height) + snapToGridOffset.Y;
			movedElementRect.Height += y - movedElementRect.Y;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	private void UpdateMovedElementRect(Rect origElementRect, SizeMoveTypes type, Point delta, double minWidth, double minHeight, out Rect movedElementRect)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		movedElementRect = origElementRect;
		if ((type & SizeMoveTypes.Move) != 0)
		{
			movedElementRect.X += delta.X;
			movedElementRect.Y += delta.Y;
			return;
		}
		if ((type & SizeMoveTypes.SizeLeft) != 0)
		{
			if (movedElementRect.Width - delta.X > minWidth)
			{
				movedElementRect.Width -= delta.X;
				movedElementRect.X += delta.X;
			}
			else
			{
				movedElementRect.Width = minWidth;
			}
		}
		else if ((type & SizeMoveTypes.SizeRight) != 0)
		{
			if (movedElementRect.Width + delta.X > minWidth)
			{
				movedElementRect.Width += delta.X;
			}
			else
			{
				movedElementRect.Width = minWidth;
			}
		}
		if ((type & SizeMoveTypes.SizeTop) != 0)
		{
			if (movedElementRect.Height - delta.Y > minHeight)
			{
				movedElementRect.Height -= delta.Y;
				movedElementRect.Y += delta.Y;
			}
			else
			{
				movedElementRect.Height = minHeight;
			}
		}
		else if ((type & SizeMoveTypes.SizeBottom) != 0)
		{
			if (movedElementRect.Height + delta.Y > minHeight)
			{
				movedElementRect.Height += delta.Y;
			}
			else
			{
				movedElementRect.Height = minHeight;
			}
		}
	}

	public static double SnapScore(Point point0, Point point1)
	{
		double num = point0.X - point1.X;
		double num2 = point0.Y - point1.Y;
		return num * num + num2 * num2;
	}

	public void SnapSizeElements(UIPosition current, Panel parent, Collection<FrameworkElement> elementsToSize, bool allowFlipping)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		if (elementsToSize == null || elementsToSize.Count == 0)
		{
			return;
		}
		ResetSnapAdorner(parent, elementsToSize[0]);
		foreach (FrameworkElement item in elementsToSize)
		{
			if (parent == null)
			{
				continue;
			}
			Rect rect = _startSizesBounds[item];
			if (DesignerNodeHelpers.IsInvalidBoundingRect(rect))
			{
				continue;
			}
			Point asModelPosition = current.GetAsModelPosition((FrameworkElement)(object)parent);
			Point asModelPosition2 = _startSizesAnchorPoint[item].GetAsModelPosition((FrameworkElement)(object)parent);
			Point delta = new Point(asModelPosition.X - asModelPosition2.X, asModelPosition.Y - asModelPosition2.Y);
			if (elementsToSize.Count == 1)
			{
				SizeMoveTypes sizeMoveTypes = SizeMoveTypes.SizeRight;
				sizeMoveTypes |= SizeMoveTypes.SizeBottom;
				delta = SnapMoveSize(sizeMoveTypes, parent, item, delta, elementsToSize);
				rect.Width = Math.Max(0.0, rect.Width + delta.X);
				rect.Height = Math.Max(0.0, rect.Height + delta.Y);
				if ((sizeMoveTypes & SizeMoveTypes.SizeLeft) != 0)
				{
					rect.X -= delta.X;
				}
				if ((sizeMoveTypes & SizeMoveTypes.SizeTop) != 0)
				{
					rect.Y -= delta.Y;
				}
				if (allowFlipping)
				{
					DesignerNodeHelpers.SetElementSize(item, rect.Size());
					DesignerNodeHelpers.SetElementPosition(item, rect.TopLeft());
				}
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "It should always be a panel and we want to be explicit")]
	public void SnapSizeMakeSpaceElements(UIPosition current, Panel parent, Collection<FrameworkElement> elementsToSize)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		foreach (FrameworkElement item in elementsToSize)
		{
			if (parent != null)
			{
				Rect elementRect = DesignerNodeHelpers.GetElementRect((UIElement)(object)item);
				IViewElement viewElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)item) as IViewElement;
				Rect bounds = viewElement.Bounds;
				_ = _startSizesBounds[item];
				if (!DesignerNodeHelpers.IsInvalidBoundingRect(bounds))
				{
					Point asModelPosition = current.GetAsModelPosition((FrameworkElement)(object)parent);
					Point asModelPosition2 = _startSizesAnchorPoint[item].GetAsModelPosition((FrameworkElement)(object)parent);
					Point delta = new Point(asModelPosition.X - asModelPosition2.X, asModelPosition.Y - asModelPosition2.Y);
					SizeMoveTypes type = SizeMoveTypes.SizeRight | SizeMoveTypes.SizeBottom;
					delta = SnapMoveSize(type, item, delta, elementsToSize);
					double num = Math.Max(0.0, elementRect.Width + delta.X);
					double num2 = Math.Max(0.0, elementRect.Height + delta.Y);
					DesignerNodeHelpers.SetElementSize(item, new Size(num, num2));
				}
			}
		}
	}

	private static double HorizontalDistanceBetweenRects(Rect rect1, Rect rect2)
	{
		double result = 0.0;
		if (rect1.Right < rect2.Left)
		{
			result = rect2.Left - rect1.Right;
		}
		if (rect2.Right < rect1.Left)
		{
			result = rect2.Right - rect1.Left;
		}
		return result;
	}

	private static double VerticalDistanceBetweenRects(Rect rect1, Rect rect2)
	{
		double result = 0.0;
		if (rect1.Bottom < rect2.Top)
		{
			result = rect2.Top - rect1.Bottom;
		}
		if (rect2.Bottom < rect1.Top)
		{
			result = rect2.Bottom - rect1.Top;
		}
		return result;
	}

	private void Clear(bool removeAdorner)
	{
		if (_snapAdorner != null)
		{
			if (_vertSnapLines != null)
			{
				_vertSnapLines.Clear(_snapAdorner.DrawingSurface);
				_vertSnapLines = null;
			}
			if (_horizSnapLines != null)
			{
				_horizSnapLines.Clear(_snapAdorner.DrawingSurface);
				_horizSnapLines = null;
			}
			if (_horizArrangeLines != null)
			{
				_horizArrangeLines.Clear(_snapAdorner.DrawingSurface);
				_horizArrangeLines = null;
			}
			if (_vertArrangeLines != null)
			{
				_vertArrangeLines.Clear(_snapAdorner.DrawingSurface);
				_vertArrangeLines = null;
			}
		}
		if (removeAdorner && _snapAdorner != null)
		{
			_adornerLayer.Remove(_snapAdorner);
			_adornerLayer = null;
			_snapAdorner = null;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "root", Justification = "TODO")]
	private void ResetSnapAdorner(Panel parent, FrameworkElement root)
	{
		bool removeAdorner = false;
		if (_snapAdorner != null && (object)_snapAdorner.AdornedElement != parent)
		{
			removeAdorner = true;
		}
		Clear(removeAdorner);
		if (_snapAdorner == null && parent != null && DesignerSurfaceProperties.GetShowSnaplines((DependencyObject)(object)parent))
		{
			_adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)parent);
			_snapAdorner = new SnapLinesAdorner(parent);
			_adornerLayer.Add(_snapAdorner);
		}
	}

	private void ShowSnapLines(DependencyObject root)
	{
		if (_snapAdorner != null && DesignerSurfaceProperties.GetShowSnaplines(root))
		{
			GeneralTransform drawingTransform = _snapAdorner.DrawingTransform;
			if (_vertSnapLines != null)
			{
				_vertSnapLines.AddLines(_snapAdorner.DrawingSurface, drawingTransform);
			}
			if (_horizSnapLines != null)
			{
				_horizSnapLines.AddLines(_snapAdorner.DrawingSurface, drawingTransform);
			}
			if (_horizArrangeLines != null)
			{
				_horizArrangeLines.AddLines(_snapAdorner.DrawingSurface, drawingTransform);
			}
			if (_vertArrangeLines != null)
			{
				_vertArrangeLines.AddLines(_snapAdorner.DrawingSurface, drawingTransform);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void SizeToAspectRatio(bool allowNegative, double originalWidth, double originalHeight, ref double width, ref double height)
	{
		if (!allowNegative)
		{
			width = ((width < 0.0) ? 0.0 : width);
			height = ((height < 0.0) ? 0.0 : height);
		}
		double num = width / height;
		double num2 = originalWidth / originalHeight;
		if (num < num2)
		{
			width = height * num2;
		}
		else
		{
			height = width / num2;
		}
	}
}
