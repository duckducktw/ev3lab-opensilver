using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Rules;

public class FlatSequenceBatchRule : ModelBatchRule
{
	private const string BoundsChangeString = "bounds change";

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public override TransactionResultStatus Execute(List<TransactionItem> transactions, TransactionContext context)
	{
		List<TransactionResultStatus> list = new List<TransactionResultStatus>();
		list.Add(HandleParenting(transactions, context));
		list.Add(HandleProperties(transactions, context));
		CoreBatchRule.HandleBorderNodeChanges<FlatSequence>(transactions, context);
		return context.TransactionHelper.GetEffectiveResult(list);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	private TransactionResultStatus HandleProperties(List<TransactionItem> transactions, TransactionContext context)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		List<BoundsChange<FlatSequence>> list = transactions.BoundsChanges<FlatSequence>().ToList();
		if (context.ParentTransaction.GetTag(MovementHelper.MakeSpaceStartElement) != null)
		{
			IEnumerable<BoundsChange<FlatSequenceDiagram>> enumerable = transactions.BoundsChanges<FlatSequenceDiagram>();
			foreach (BoundsChange<FlatSequenceDiagram> item in enumerable)
			{
				FlatSequenceDiagram targetElement = item.TargetElement;
				FlatSequence flatSequence = item.TargetElement.Structure as FlatSequence;
				double height = targetElement.Height;
				Thickness outerBorderThickness = flatSequence.OuterBorderThickness;
				double top = outerBorderThickness.Top;
				Thickness outerBorderThickness2 = flatSequence.OuterBorderThickness;
				flatSequence.Height = height + (top + outerBorderThickness2.Bottom);
				flatSequence.RelayoutFlatSequenceNestedDiagrams();
			}
		}
		double num = 0.0;
		double num2 = 0.0;
		foreach (BoundsChange<FlatSequence> item2 in list)
		{
			Rect oldBounds = item2.OldBounds;
			Rect newBounds = item2.NewBounds;
			num = newBounds.Left - oldBounds.Left;
			num2 = newBounds.Top - oldBounds.Top;
			FlatSequence targetElement2 = item2.TargetElement;
			if (context.ParentTransaction.GetTag(targetElement2.Identifier + "bounds change") == null && (newBounds.Height != oldBounds.Height || newBounds.Width != oldBounds.Width))
			{
				num = newBounds.Left - oldBounds.Left;
				num2 = newBounds.Top - oldBounds.Top;
				if (targetElement2.NestedDiagrams.Count == 1 && context.ParentTransaction.GetTag(CoreBatchRule.PlacementResizeTransactionTag) != null)
				{
					Thickness outerBorderThickness3 = targetElement2.OuterBorderThickness;
					double num3 = outerBorderThickness3.Left;
					foreach (NestedDiagram nestedDiagram2 in targetElement2.NestedDiagrams)
					{
						num3 += nestedDiagram2.Width + targetElement2.InnerBorderThickness;
					}
					double num4 = num3 - targetElement2.InnerBorderThickness;
					Thickness outerBorderThickness4 = targetElement2.OuterBorderThickness;
					num3 = num4 + outerBorderThickness4.Right;
					if (num3 != newBounds.Width)
					{
						double num5 = newBounds.Width - num3;
						targetElement2.NestedDiagrams.Last().Width += num5;
					}
					targetElement2.EnsureView();
				}
				NestedDiagram nestedDiagram = null;
				BoundsChange<NestedDiagram> boundsChange = transactions.BoundsChanges<NestedDiagram>().FirstOrDefault();
				if (boundsChange != null)
				{
					nestedDiagram = boundsChange.TargetElement;
				}
				if (nestedDiagram == null)
				{
					nestedDiagram = context.ParentTransaction.GetTag(MovementHelper.MakeSpaceStartElement) as NestedDiagram;
				}
				if (targetElement2.NestedDiagrams.Count == 1)
				{
					nestedDiagram = targetElement2.NestedDiagrams[0];
				}
				if (context.ParentTransaction.GetTag(MovementHelper.MakeSpaceStartElement) != null)
				{
					context.ParentTransaction.AddTag(new BasicTag(targetElement2.Identifier + "bounds change"));
				}
				targetElement2.EnsureView();
				bool flag = false;
				if (nestedDiagram == null)
				{
					flag = true;
					nestedDiagram = targetElement2.NestedDiagrams[0];
				}
				double left = nestedDiagram.Left;
				foreach (BorderNode node in targetElement2.BorderNodes)
				{
					IEnumerable<BoundsChange<BorderNode>> source = transactions.BoundsChanges<BorderNode>();
					Func<BoundsChange<BorderNode>, bool> predicate = (BoundsChange<BorderNode> local) => local.TargetElement == node;
					if (!source.Any(predicate))
					{
						if (num == 0.0 && node.Left > left + nestedDiagram.Width - num)
						{
							node.Left += num;
						}
						else if (node.Left > left && !transactions.ParentChanges<FlatSequenceDiagram, FlatSequence>().Any())
						{
							node.Left -= num;
						}
						if (BorderNode.GetBorderNodeDockingAxis(node.Docking) == BorderNodeDockingAxis.Vertical)
						{
							node.Top -= num2;
						}
						node.EnsureDocking();
					}
				}
				if (flag)
				{
					nestedDiagram = null;
				}
			}
			else if (context.ParentTransaction.GetTag(targetElement2.Identifier + "bounds change") != null)
			{
				context.ParentTransaction.RemoveTag(targetElement2.Identifier + "bounds change");
			}
			targetElement2.EnsureView();
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "context", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private TransactionResultStatus HandleParenting(List<TransactionItem> transactions, TransactionContext context)
	{
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<ParentChildChange<FlatSequence, Diagram>> enumerable = transactions.ParentChanges<FlatSequence, Diagram>();
		foreach (ParentChildChange<FlatSequence, Diagram> item in enumerable)
		{
			FlatSequence child = item.Child;
			child.EnsureView();
		}
		List<FlatSequence> list = new List<FlatSequence>();
		IEnumerable<ParentChildChange<FlatSequenceDiagram, FlatSequence>> enumerable2 = transactions.ParentChanges<FlatSequenceDiagram, FlatSequence>();
		foreach (ParentChildChange<FlatSequenceDiagram, FlatSequence> item2 in enumerable2)
		{
			FlatSequenceDiagram child2 = item2.Child;
			double width = child2.Width;
			FlatSequence flatSequence = child2.Structure as FlatSequence;
			if (item2.ChangeType == ParentChildChangeType.Insert)
			{
				if (!list.Contains(flatSequence))
				{
					list.Add(flatSequence);
				}
				width += item2.NewParent.InnerBorderThickness;
				width *= -1.0;
				if (flatSequence == null)
				{
					continue;
				}
				if (child2.IsFirstNestedDiagram)
				{
					Thickness outerBorderThickness = flatSequence.OuterBorderThickness;
					child2.Left = outerBorderThickness.Left;
				}
				else
				{
					Rect bounds = child2.PreviousNestedDiagram.Bounds;
					child2.Left = bounds.Right + flatSequence.InnerBorderThickness;
				}
				Rect bounds2 = child2.Bounds;
				double num = bounds2.Right + flatSequence.InnerBorderThickness;
				child2.EnsureView();
				for (NestedDiagram nextNestedDiagram = child2.NextNestedDiagram; nextNestedDiagram != null; nextNestedDiagram = nextNestedDiagram.NextNestedDiagram)
				{
					if (nextNestedDiagram.Left > 0.0)
					{
						nextNestedDiagram.Left = num;
						num += nextNestedDiagram.Width + flatSequence.InnerBorderThickness;
						nextNestedDiagram.EnsureView();
					}
				}
				foreach (BorderNode borderNode in flatSequence.BorderNodes)
				{
					Rect bounds3 = borderNode.Bounds;
					if (bounds3.Left >= child2.Left - flatSequence.InnerBorderThickness)
					{
						borderNode.Left -= width;
					}
				}
			}
			else
			{
				if (item2.ChangeType != ParentChildChangeType.Remove)
				{
					continue;
				}
				flatSequence = item2.OldParent;
				width += flatSequence.InnerBorderThickness;
				double left = child2.Left;
				Thickness outerBorderThickness2 = flatSequence.OuterBorderThickness;
				if (left == outerBorderThickness2.Left)
				{
					flatSequence.Left += width;
				}
				flatSequence.EnsureView();
				foreach (BorderNode borderNode2 in flatSequence.BorderNodes)
				{
					Rect bounds4 = borderNode2.Bounds;
					if (bounds4.Right >= child2.Left)
					{
						borderNode2.Left -= width;
					}
					borderNode2.EnsureView();
				}
			}
		}
		foreach (ParentChildChange<FlatSequenceDiagram, FlatSequence> item3 in enumerable2)
		{
			FlatSequenceDiagram child3 = item3.Child;
			_ = child3.Width;
			_ = child3.Structure;
			if (item3.ChangeType != ParentChildChangeType.Insert)
			{
				continue;
			}
			double height = child3.FlatSequence.Height;
			Thickness outerBorderThickness3 = child3.FlatSequence.OuterBorderThickness;
			double top = outerBorderThickness3.Top;
			Thickness outerBorderThickness4 = child3.FlatSequence.OuterBorderThickness;
			child3.Height = height - (top + outerBorderThickness4.Bottom);
			IEnumerable<FlatSequenceTunnel> affectedTunnels = GetAffectedTunnels(child3);
			FlatSequenceTunnel[] array = affectedTunnels.ToArray();
			foreach (FlatSequenceTunnel flatSequenceTunnel in array)
			{
				switch (flatSequenceTunnel.Docking)
				{
				case BorderNodeDocking.Left:
					ReWireOuterTunnel(flatSequenceTunnel, child3, child3.NextNestedDiagram);
					break;
				case BorderNodeDocking.Right:
					ReWireOuterTunnel(flatSequenceTunnel, child3, child3.PreviousNestedDiagram);
					break;
				case BorderNodeDocking.VerticalSplitter:
					ReWireInnerTunnel(flatSequenceTunnel, child3);
					break;
				}
			}
		}
		foreach (FlatSequence item4 in list)
		{
			item4.EnsureView();
			foreach (BorderNode borderNode3 in item4.BorderNodes)
			{
				borderNode3.EnsureDocking();
			}
		}
		return TransactionResultStatus.Success;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ReWireInnerTunnel(FlatSequenceTunnel oldTunnel, FlatSequenceDiagram newDiagram)
	{
		double top = oldTunnel.Top;
		BorderNodeTerminal primaryTerminal = oldTunnel.GetPrimaryTerminal(newDiagram.PreviousNestedDiagram);
		BorderNodeTerminal primaryTerminal2 = oldTunnel.GetPrimaryTerminal(newDiagram.NextNestedDiagram);
		WireJoint wireJoint = (primaryTerminal.Connected ? primaryTerminal.ConnectedWireTerminal.Joint : null);
		WireJoint wireJoint2 = (primaryTerminal2.Connected ? primaryTerminal2.ConnectedWireTerminal.Joint : null);
		oldTunnel.Delete();
		FlatSequenceTunnel flatSequenceTunnel = newDiagram.FlatSequence.MakeTunnel<FlatSequenceTunnel>(newDiagram, newDiagram.PreviousNestedDiagram);
		flatSequenceTunnel.Docking = BorderNodeDocking.VerticalSplitter;
		flatSequenceTunnel.Top = top;
		flatSequenceTunnel.EnsureDocking();
		FlatSequenceTunnel flatSequenceTunnel2 = newDiagram.FlatSequence.MakeTunnel<FlatSequenceTunnel>(newDiagram, newDiagram.NextNestedDiagram);
		flatSequenceTunnel2.Top = top;
		flatSequenceTunnel2.Docking = BorderNodeDocking.VerticalSplitter;
		flatSequenceTunnel2.EnsureDocking();
		if (wireJoint != null)
		{
			wireJoint = DeleteDanglingJoints(wireJoint);
			WiringContext context = wireJoint.StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.None);
			flatSequenceTunnel.GetPrimaryTerminal(newDiagram.PreviousNestedDiagram).EndWiring(context, WireRouteHint.AnyDirection);
		}
		WiringContext context2 = flatSequenceTunnel.GetPrimaryTerminal(newDiagram).StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.Clip);
		flatSequenceTunnel2.GetPrimaryTerminal(newDiagram).EndWiring(context2, WireRouteHint.AnyDirection);
		if (wireJoint2 != null)
		{
			wireJoint2 = DeleteDanglingJoints(wireJoint2);
			WiringContext context3 = wireJoint2.StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.None);
			flatSequenceTunnel2.GetPrimaryTerminal(newDiagram.NextNestedDiagram).EndWiring(context3, WireRouteHint.AnyDirection);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ReWireOuterTunnel(FlatSequenceTunnel oldTunnel, FlatSequenceDiagram newDiagram, NestedDiagram existingDiagram)
	{
		double top = oldTunnel.Top;
		BorderNodeDocking docking = oldTunnel.Docking;
		BorderNodeTerminal primaryTerminal = oldTunnel.GetPrimaryTerminal(newDiagram.FlatSequence.Diagram);
		BorderNodeTerminal primaryTerminal2 = oldTunnel.GetPrimaryTerminal(existingDiagram);
		WireJoint wireJoint = (primaryTerminal.Connected ? primaryTerminal.ConnectedWireTerminal.Joint : null);
		WireJoint wireJoint2 = (primaryTerminal2.Connected ? primaryTerminal2.ConnectedWireTerminal.Joint : null);
		oldTunnel.Delete();
		FlatSequenceTunnel flatSequenceTunnel = newDiagram.FlatSequence.MakeTunnel<FlatSequenceTunnel>(newDiagram, newDiagram.FlatSequence.Diagram);
		flatSequenceTunnel.Top = top;
		flatSequenceTunnel.Docking = docking;
		flatSequenceTunnel.EnsureDocking();
		FlatSequenceTunnel flatSequenceTunnel2 = newDiagram.FlatSequence.MakeTunnel<FlatSequenceTunnel>(newDiagram, existingDiagram);
		flatSequenceTunnel2.Top = top;
		flatSequenceTunnel2.Docking = BorderNodeDocking.VerticalSplitter;
		flatSequenceTunnel2.EnsureDocking();
		if (wireJoint != null)
		{
			wireJoint = DeleteDanglingJoints(wireJoint);
			WiringContext context = wireJoint.StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.None);
			flatSequenceTunnel.GetPrimaryTerminal(newDiagram.FlatSequence.Diagram).EndWiring(context, WireRouteHint.AnyDirection);
		}
		WiringContext context2 = flatSequenceTunnel.GetPrimaryTerminal(newDiagram).StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.Clip);
		flatSequenceTunnel2.GetPrimaryTerminal(newDiagram).EndWiring(context2, WireRouteHint.AnyDirection);
		if (wireJoint2 != null)
		{
			wireJoint2 = DeleteDanglingJoints(wireJoint2);
			WiringContext context3 = flatSequenceTunnel2.GetPrimaryTerminal(existingDiagram).StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.None);
			wireJoint2.EndWiring(context3, WireRouteHint.AnyDirection);
		}
	}

	private static IEnumerable<FlatSequenceTunnel> GetAffectedTunnels(FlatSequenceDiagram diagram)
	{
		NestedDiagram nestedDiagram = (diagram.IsLastNestedDiagram ? null : diagram.NextNestedDiagram);
		NestedDiagram nestedDiagram2 = (diagram.IsFirstNestedDiagram ? null : diagram.PreviousNestedDiagram);
		if (nestedDiagram != null && nestedDiagram2 == null)
		{
			return diagram.FlatSequence.BorderNodes.Where((BorderNode b) => b.Docking == BorderNodeDocking.Left).OfType<FlatSequenceTunnel>();
		}
		if (nestedDiagram2 != null && nestedDiagram == null)
		{
			return diagram.FlatSequence.BorderNodes.Where((BorderNode b) => b.Docking == BorderNodeDocking.Right).OfType<FlatSequenceTunnel>();
		}
		NestedDiagram[] siblingDiagrams = new NestedDiagram[2] { nestedDiagram, nestedDiagram2 };
		return diagram.FlatSequence.BorderNodes.Where((BorderNode b) => b.Docking == BorderNodeDocking.VerticalSplitter && b.PrimarySiblingTerminals.Select((BorderNodeTerminal t) => t.Diagram).Intersect(siblingDiagrams).Count() == 2).OfType<FlatSequenceTunnel>();
	}

	private static WireJoint DeleteDanglingJoints(WireJoint startJoint)
	{
		IEnumerator<WireJoint> enumerator = (from j in startJoint.WalkJoints()
			select j.Current).GetEnumerator();
		enumerator.MoveNext();
		while (enumerator.Current.Dangling)
		{
			WireJoint current = enumerator.Current;
			if (!enumerator.MoveNext())
			{
				return current;
			}
			current.Delete();
		}
		return enumerator.Current;
	}
}
