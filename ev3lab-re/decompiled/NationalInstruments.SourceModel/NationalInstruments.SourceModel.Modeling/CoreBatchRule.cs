using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Windows;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.SourceModel.Modeling;

public class CoreBatchRule : ModelBatchRule
{
	internal class NestedDiagramChanges
	{
		public RectDifference RectDifference { get; set; }

		public BoundsChange<NestedDiagram> NestedDiagramBoundsChange { get; set; }

		public NestedDiagramChanges(RectDifference rectDifference, BoundsChange<NestedDiagram> nestedDiagramBoundsChange)
		{
			RectDifference = rectDifference;
			NestedDiagramBoundsChange = nestedDiagramBoundsChange;
		}
	}

	private Expression<Func<BorderNode, BorderNodeDocking>> _dockingExpression = (BorderNode x) => x.Docking;

	private Expression<Func<BorderNodeTerminal, Terminal>> _connectedTerminalExpression = (BorderNodeTerminal x) => x.ConnectedTerminal;

	private Expression<Func<Structure, bool>> _autoGrowExpression = (Structure x) => x.AutoGrow;

	public static readonly string PlacementResizeTransactionTag = "PlacementSize";

	public static readonly string DoNotAutoDeleteBorderNodesTransactionTag = "DoNotAutoDeleteBorderNodes";

	public static readonly string ResizeTooSmallTransactionTag = "ResizeNodeTooSmall";

	public static readonly string AllowResizeToHideNodesTag = "AllowResizeToHideNodes";

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactionItems, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		list.Add(HandleViewElement(transactionItems, context));
		list.Add(HandleDiagrams(transactionItems, context));
		list.Add(HandleStructures(transactionItems, context));
		list.Add(HandleBorderNodes(transactionItems, context));
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private TransactionResultStatus HandleViewElement(List<TransactionItem> transactionItems, TransactionContext context)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<PropertyTransactionItem> enumerable = from t in transactionItems.OfType<PropertyTransactionItem>()
			where t.TargetElement is IViewElement && !(t.TargetElement is BorderNode) && !StructureBuiltInHelper.SkipHandleViewElement(t.TargetElement) && t.PropertyName == "Bounds" && ((Element)t.TargetElement).File != null
			select t;
		foreach (PropertyTransactionItem item in enumerable)
		{
			IViewElement viewElement = (IViewElement)item.TargetElement;
			bool flag = false;
			double width = viewElement.Width;
			Size minimumSize = viewElement.MinimumSize;
			if (width < minimumSize.Width)
			{
				Size minimumSize2 = viewElement.MinimumSize;
				AddResizeBoundsFailedTag(context, minimumSize2.Width - viewElement.Width, width: true);
				flag = true;
			}
			double height = viewElement.Height;
			Size minimumSize3 = viewElement.MinimumSize;
			if (height < minimumSize3.Height)
			{
				Size minimumSize4 = viewElement.MinimumSize;
				AddResizeBoundsFailedTag(context, minimumSize4.Height - viewElement.Height, width: true);
				flag = true;
			}
			if (flag)
			{
				if (viewElement is Structure)
				{
					Structure structure = (Structure)viewElement;
					double width2 = structure.Width;
					Thickness outerBorderThickness = structure.OuterBorderThickness;
					double left = outerBorderThickness.Left;
					Thickness outerBorderThickness2 = structure.OuterBorderThickness;
					double newWidth = width2 - (left + outerBorderThickness2.Right);
					double height2 = structure.Height;
					Thickness outerBorderThickness3 = structure.OuterBorderThickness;
					double top = outerBorderThickness3.Top;
					Thickness outerBorderThickness4 = structure.OuterBorderThickness;
					double newHeight = height2 - (top + outerBorderThickness4.Bottom);
					PreventResizeFromHidingNodes(structure.Diagram, newWidth, newHeight, structure.Diagram.Bounds, context);
				}
				return TransactionResultStatus.FatalError;
			}
			viewElement.EnsureView();
			if (((Element)item.TargetElement).Parent is IViewElement viewElement2 && !(viewElement2 is Structure) && ((Element)item.TargetElement).Parent.File != null)
			{
				viewElement2.EnsureView();
			}
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private TransactionResultStatus HandleDiagrams(List<TransactionItem> transactions, TransactionContext context)
	{
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		TransactionResultStatus transactionResultStatus = TransactionResultStatus.Success;
		Dictionary<NestedDiagram, NestedDiagramChanges> dictionary = new Dictionary<NestedDiagram, NestedDiagramChanges>();
		foreach (BoundsChange<NestedDiagram> item in transactions.BoundsChanges<NestedDiagram>())
		{
			dictionary[item.TargetElement] = new NestedDiagramChanges(default, item);
		}
		foreach (BoundsChange<Structure> b in transactions.BoundsChanges<Structure>())
		{
			IEnumerable<Element> source = transactions.ChildInsertChanges<Element, Element>();
			Func<Element, bool> predicate = (Element t) => t == b.TargetElement;
			if (source.Any(predicate) || !b.IsResize || (b.Difference.Width == 0.0 && b.Difference.Height == 0.0))
			{
				continue;
			}
			Structure targetElement = b.TargetElement;
			RectDifference rectDifference = new RectDifference((targetElement.NestedDiagramLayout != NestedDiagramLayout.Horizontal) ? b.Difference.X : 0.0, (targetElement.NestedDiagramLayout != NestedDiagramLayout.Vertical) ? b.Difference.Y : 0.0, (targetElement.NestedDiagramLayout != NestedDiagramLayout.Horizontal) ? b.Difference.Width : 0.0, (targetElement.NestedDiagramLayout != NestedDiagramLayout.Vertical) ? b.Difference.Height : 0.0);
			foreach (NestedDiagram nestedDiagram in b.TargetElement.NestedDiagrams)
			{
				if (!dictionary.ContainsKey(nestedDiagram))
				{
					if (rectDifference.Height != 0.0 || rectDifference.Width != 0.0)
					{
						Rect bounds = nestedDiagram.Bounds;
						bounds.X += rectDifference.Width;
						bounds.Y += rectDifference.Height;
						dictionary.Add(nestedDiagram, new NestedDiagramChanges(rectDifference, new BoundsChange<NestedDiagram>(nestedDiagram, nestedDiagram.Bounds, bounds, null)));
					}
				}
				else
				{
					dictionary[nestedDiagram].RectDifference = b.Difference;
				}
			}
		}
		foreach (KeyValuePair<NestedDiagram, NestedDiagramChanges> item2 in dictionary)
		{
			RectDifference rectDifference2 = item2.Value.RectDifference;
			NestedDiagram key = item2.Key;
			if (rectDifference2.X == 0.0 && rectDifference2.Y == 0.0)
			{
				continue;
			}
			foreach (IViewElement item3 in item2.Key.Children.OfType<IViewElement>())
			{
				if (!(item3 is BorderNodeTerminal))
				{
					Rect bounds2 = item3.Bounds;
					if (!StructureBuiltInHelper.SkipHandleNestedDiagramBoundsChangeHorizontal(item3) && key.ShouldDiagramWidthResizeMoveElement)
					{
						bounds2.X += rectDifference2.X;
					}
					if (!StructureBuiltInHelper.SkipHandleNestedDiagramBoundsChangeVertical(item3))
					{
						bounds2.Y += rectDifference2.Y;
					}
					item3.Bounds = bounds2;
				}
			}
		}
		foreach (KeyValuePair<NestedDiagram, NestedDiagramChanges> item4 in dictionary)
		{
			BoundsChange<NestedDiagram> nestedDiagramBoundsChange = item4.Value.NestedDiagramBoundsChange;
			NestedDiagram targetElement2 = nestedDiagramBoundsChange.TargetElement;
			Rect newBounds = nestedDiagramBoundsChange.NewBounds;
			double width = newBounds.Width;
			Rect newBounds2 = nestedDiagramBoundsChange.NewBounds;
			transactionResultStatus = PreventResizeFromHidingNodes(targetElement2, width, newBounds2.Height, nestedDiagramBoundsChange.OldBounds, context);
			if (transactionResultStatus == TransactionResultStatus.FatalError)
			{
				return transactionResultStatus;
			}
		}
		return transactionResultStatus;
	}

	private static string CreateTagForBoundsChange(Structure s)
	{
		return "ResizeStructure: " + s.Identifier;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private TransactionResultStatus PreventResizeFromHidingNodes(Diagram diagram, double newWidth, double newHeight, Rect oldBounds, TransactionContext context)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		if (diagram == null)
		{
			return TransactionResultStatus.Success;
		}
		if (context.ParentTransaction.GetTag("X3DoUnsnapSnap") != null)
		{
			return TransactionResultStatus.Success;
		}
		if (context.ParentTransaction.GetTag(AllowResizeToHideNodesTag) != null)
		{
			return TransactionResultStatus.Success;
		}
		foreach (IViewElement item in diagram.Children.OfType<IViewElement>())
		{
			if (item is BorderNodeTerminal)
			{
				continue;
			}
			bool flag = false;
			if (!StructureBuiltInHelper.SkipHorizontalAdjustmentForStructureResize(item) && newWidth < oldBounds.Width)
			{
				if (item.Left < 0.0)
				{
					AddResizeBoundsFailedTag(context, item.Left, width: true);
					flag = true;
				}
				Rect bounds = item.Bounds;
				if (newWidth < bounds.Right)
				{
					Rect bounds2 = item.Bounds;
					AddResizeBoundsFailedTag(context, newWidth - bounds2.Right, width: true);
					flag = true;
				}
			}
			if (!StructureBuiltInHelper.SkipVerticalAdjustmentForStructureResize(item) && newHeight < oldBounds.Height)
			{
				if (item.Top < 0.0)
				{
					AddResizeBoundsFailedTag(context, item.Top, width: false);
					flag = true;
				}
				Rect bounds3 = item.Bounds;
				if (newHeight < bounds3.Bottom)
				{
					Rect bounds4 = item.Bounds;
					AddResizeBoundsFailedTag(context, newHeight - bounds4.Bottom, width: false);
					flag = true;
				}
			}
			if (flag)
			{
				return TransactionResultStatus.FatalError;
			}
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "CalculateDeltaPoint", Justification = "TODO")]
	private static void AddResizeBoundsFailedTag(TransactionContext context, double delta, bool width)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (delta == 0.0)
		{
			throw new InvalidOperationException("CalculateDeltaPoint with a zero delta?");
		}
		ObjectTag objectTag = (ObjectTag)context.ParentTransaction.Tags.FirstOrDefault((ITag x) => x.TagName == ResizeTooSmallTransactionTag);
		if (objectTag == null)
		{
			Point val = (width ? new Point(delta, 0.0) : new Point(0.0, delta));
			context.ParentTransaction.AddTag(new ObjectTag(ResizeTooSmallTransactionTag, val));
			return;
		}
		Point val2 = (Point)objectTag.TagValue;
		double num = (width ? val2.X : val2.Y);
		if (num < delta)
		{
			context.ParentTransaction.RemoveTag(ResizeTooSmallTransactionTag);
			Point val3 = (width ? new Point(delta, val2.Y) : new Point(val2.X, delta));
			context.ParentTransaction.AddTag(new ObjectTag(ResizeTooSmallTransactionTag, val3));
		}
	}

	private TransactionResultStatus HandleBorderNodes(List<TransactionItem> transactions, TransactionContext context)
	{
		TransactionResultStatus result = TransactionResultStatus.Success;
		IEnumerable<PropertyChange<BorderNode, BorderNodeDocking>> enumerable = transactions.PropertyChanges(_dockingExpression);
		foreach (PropertyChange<BorderNode, BorderNodeDocking> item in enumerable)
		{
			item.TargetElement.ConstrainBounds();
		}
		if (context.ParentTransaction.GetTag(DoNotAutoDeleteBorderNodesTransactionTag) == null)
		{
			IEnumerable<PropertyChange<BorderNodeTerminal, Terminal>> enumerable2 = from c in transactions.PropertyChanges(_connectedTerminalExpression)
				where c.NewValue == null
				select c;
			foreach (PropertyChange<BorderNodeTerminal, Terminal> item2 in enumerable2)
			{
				if (item2.TargetElement.BorderNode != null && !item2.TargetElement.BorderNode.Connected && item2.TargetElement.BorderNode.RemoveOnDisconnected)
				{
					item2.TargetElement.BorderNode.Delete();
				}
			}
		}
		return result;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool WillElementHandleOwnMove(IViewElement toMove, IViewElement structure)
	{
		if (toMove is IRelativeViewElement relativeViewElement && structure == relativeViewElement.RelativeTo())
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private TransactionResultStatus HandleStructures(List<TransactionItem> transactions, TransactionContext context)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<Structure> enumerable = transactions.ChildInsertChanges<Structure, Diagram>();
		foreach (Structure item in enumerable)
		{
			item.EnsureView();
		}
		IEnumerable<BoundsChange<Structure>> enumerable2 = transactions.BoundsChanges<Structure>();
		foreach (BoundsChange<Structure> structureBoundsChange in enumerable2)
		{
			if (!structureBoundsChange.IsResize || context.ParentTransaction.GetTag(PlacementResizeTransactionTag) != null)
			{
				continue;
			}
			IEnumerable<IViewElement> source = structureBoundsChange.TargetElement.Parent.Children.OfType<IViewElement>();
			foreach (IViewElement item2 in source.Where((IViewElement s) =>
			{
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				return s != structureBoundsChange.TargetElement && s.Bounds.Overlaps(structureBoundsChange.NewBounds) && !s.Bounds.Overlaps(structureBoundsChange.OldBounds) && !WillElementHandleOwnMove(s, structureBoundsChange.TargetElement);
			}))
			{
				if (!StructureBuiltInHelper.SkipHandleOverlappingStructures(item2) && !(item2 is Terminal))
				{
					Rect bounds = item2.Bounds;
					double right = bounds.Right;
					Rect oldBounds = structureBoundsChange.OldBounds;
					bool flag = right <= oldBounds.Left;
					Rect bounds2 = item2.Bounds;
					double bottom = bounds2.Bottom;
					Rect oldBounds2 = structureBoundsChange.OldBounds;
					bool flag2 = bottom <= oldBounds2.Top;
					Rect bounds3 = item2.Bounds;
					double left = bounds3.Left;
					Rect oldBounds3 = structureBoundsChange.OldBounds;
					bool flag3 = left >= oldBounds3.Right;
					Rect bounds4 = item2.Bounds;
					double top = bounds4.Top;
					Rect oldBounds4 = structureBoundsChange.OldBounds;
					bool flag4 = top >= oldBounds4.Bottom;
					if (flag)
					{
						double left2 = item2.Left;
						Rect newBounds = structureBoundsChange.NewBounds;
						item2.Left = Math.Min(left2, newBounds.Left - item2.Width);
					}
					if (flag2)
					{
						double top2 = item2.Top;
						Rect newBounds2 = structureBoundsChange.NewBounds;
						item2.Top = Math.Min(top2, newBounds2.Top - item2.Height);
					}
					if (flag3)
					{
						double left3 = item2.Left;
						Rect newBounds3 = structureBoundsChange.NewBounds;
						item2.Left = Math.Max(left3, newBounds3.Right);
					}
					if (flag4)
					{
						double top3 = item2.Top;
						Rect newBounds4 = structureBoundsChange.NewBounds;
						item2.Top = Math.Max(top3, newBounds4.Bottom);
					}
				}
			}
		}
		IEnumerable<Structure> source2 = from c in transactions.PropertyChanges(_autoGrowExpression)
			select c.TargetElement;
		IEnumerable<NestedDiagram> first = source2.SelectMany((Structure s) => s.NestedDiagrams);
		IEnumerable<NestedDiagram> second = (from c in transactions.BoundsChanges<IViewElement>()
			select c.TargetElement.LogicalModel.Parent).OfType<NestedDiagram>();
		first.Union(second).ForEach((NestedDiagram p) =>
		{
			p.AutoGrowOnTransactionEnd();
		});
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Callstothismethodshouldspecifyatypeofstructure.")]
	public static void HandleBorderNodeChanges<T>(List<TransactionItem> transactions, TransactionContext context) where T : Structure
	{
		IEnumerable<BoundsChange<BorderNode>> enumerable = from change in transactions.BoundsChanges<BorderNode>()
			where change.TargetElement.Structure is T
			select change;
		foreach (BoundsChange<BorderNode> item in enumerable)
		{
			BorderNode targetElement = item.TargetElement;
			targetElement.EnsureView();
		}
	}
}
