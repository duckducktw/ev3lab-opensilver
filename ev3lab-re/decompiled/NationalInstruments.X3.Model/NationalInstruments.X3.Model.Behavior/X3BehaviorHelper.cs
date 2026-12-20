using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Model.Wiring;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Model.Behavior;

public static class X3BehaviorHelper
{
	public class StructureBoundaryWalkingResult
	{
		public bool HitSnappedStructureBoundary { get; set; }

		public SnapperWrapper StructureBoundaryNode { get; set; }

		public bool StructureBoundaryNodeAlreadyMoved { get; set; }

		public double OriginalDeltaX { get; set; }
	}

	public const int ExtraSeqTermWidth = 13;

	public static void MakeOrRetractWireSpace(SnapperWrapper thisNode)
	{
		if (thisNode.TransactionManager.IsTransacting)
		{
			X3Log.DebugLog.Assert(condition: false, " Already in a transaction during MakeOrRetractWireSpace, doing nothing.");
			return;
		}
		WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(thisNode, Direction.Output);
		if (!nodeSequenceTerminal.Connected)
		{
			return;
		}
		Wire wire = (Wire)nodeSequenceTerminal.ConnectedTerminal.Parent;
		IEnumerable<WireTerminal> source = wire.WireTerminals.Where((WireTerminal t) => t.DataType == X3SequenceWireDataType.DataType && t.Direction == Direction.Output);
		if (source.Count() != 1)
		{
			return;
		}
		WireTerminal wireTerminal = source.FirstOrDefault();
		if (wireTerminal.Connected)
		{
			if (!SnapperWrapper.CanSnapTo(wireTerminal.ConnectedTerminal.Parent))
			{
				return;
			}
			WireableTerminal wireableTerminal = (WireableTerminal)wireTerminal.ConnectedTerminal;
			SnapperWrapper nextNode = new SnapperWrapper((Wireable)wireableTerminal.Parent);
			if (X3WireHelper.IsWireSnapped(wire))
			{
				using (IActiveTransaction activeTransaction = thisNode.TransactionManager.BeginTransaction("Retract Wire Space", TransactionPurpose.User))
				{
					MakeSpace(thisNode, nodeSequenceTerminal, wire, wireableTerminal);
					activeTransaction.Commit();
					return;
				}
			}
			using IActiveTransaction activeTransaction2 = thisNode.TransactionManager.BeginTransaction("Retract Wire Space", TransactionPurpose.User);
			RetractSpace(thisNode, nodeSequenceTerminal, wire, wireableTerminal, nextNode);
			activeTransaction2.Commit();
			return;
		}
		using IActiveTransaction activeTransaction3 = thisNode.TransactionManager.BeginTransaction("Retract Wire Space", TransactionPurpose.User);
		wire.Delete();
		activeTransaction3.Commit();
	}

	public static void RetractWireSpace(SnapperWrapper thisNode)
	{
		WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(thisNode, Direction.Output);
		if (nodeSequenceTerminal == null || !nodeSequenceTerminal.Connected)
		{
			return;
		}
		Wire wire = (Wire)nodeSequenceTerminal.ConnectedTerminal.Parent;
		IEnumerable<WireTerminal> source = wire.WireTerminals.Where((WireTerminal t) => t.DataType == X3SequenceWireDataType.DataType && t.Direction == Direction.Output);
		if (source.Count() != 1)
		{
			return;
		}
		WireTerminal wireTerminal = source.FirstOrDefault();
		if (wireTerminal.Connected && SnapperWrapper.CanSnapTo(wireTerminal.ConnectedTerminal.Parent))
		{
			WireableTerminal wireableTerminal = (WireableTerminal)wireTerminal.ConnectedTerminal;
			SnapperWrapper nextNode = new SnapperWrapper((Wireable)wireableTerminal.Parent);
			if (!X3WireHelper.IsWireSnapped(wire))
			{
				RetractSpace(thisNode, nodeSequenceTerminal, wire, wireableTerminal, nextNode);
			}
		}
	}

	private static void RetractSpace(SnapperWrapper thisNode, WireableTerminal myOutSequenceTerminal, Wire wire, WireableTerminal nextNodeInputTerminal, SnapperWrapper nextNode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Point val = myOutSequenceTerminal.HotspotSubtract(nextNodeInputTerminal);
		MoveNodeChainRecursive(nextNode, val.X, val.Y, WalkDirection.Right);
		wire.Delete();
		thisNode.TerminalDiagram.WireWithin(myOutSequenceTerminal, nextNodeInputTerminal);
	}

	private static void MakeSpace(SnapperWrapper thisNode, WireableTerminal thisNodeOutSeqTerm, Wire wire, WireableTerminal nextInputTerminal)
	{
		SnapperWrapper startingNode = new SnapperWrapper((Wireable)X3WireHelper.GetWireSequenceTerminal(wire, Direction.Output).ConnectedTerminal.Parent);
		MoveNodeChainRecursive(startingNode, 40.0, 0.0, WalkDirection.Right);
	}

	public static void MoveNodeChainRecursive(SnapperWrapper startingNode, double deltaX, double deltaY, WalkDirection walkDirection)
	{
		MoveNodeChainRecursive(startingNode, deltaX, deltaY, walkDirection, forDrag: false, null);
	}

	public static void MoveNodeChainRecursive(Node startingNode, double deltaX, double deltaY, WalkDirection walkDirection, bool forDrag, Dictionary<Element, IShiftableViewModel> modelToViewModel)
	{
		MoveNodeChainRecursive(new SnapperWrapper(startingNode), deltaX, deltaY, walkDirection, forDrag, modelToViewModel);
	}

	private static void MoveNodeChainRecursive(SnapperWrapper startingNode, double deltaX, double deltaY, WalkDirection walkDirection, bool forDrag, Dictionary<Element, IShiftableViewModel> modelToViewModel)
	{
		StructureBoundaryWalkingResult structureBoundaryWalkingResult = new StructureBoundaryWalkingResult();
		MoveNodeChainRecursiveCore(startingNode, deltaX, deltaY, new HashSet<SnapperWrapper>(), walkDirection, forDrag, modelToViewModel, structureBoundaryWalkingResult, sequenceInWasSnapped: true, null);
		HandleStructureBoundaryWalkingResult(structureBoundaryWalkingResult, deltaX);
	}

	public static void MoveNodeChainRecursiveFirstNodeDone(Node startingNode, double deltaX, double deltaY, bool sequenceOutWasSnapped)
	{
		StructureBoundaryWalkingResult structureBoundaryWalkingResult = new StructureBoundaryWalkingResult();
		MoveNodeChainRecursiveCore(new SnapperWrapper(startingNode), deltaX, deltaY, new HashSet<SnapperWrapper>(), WalkDirection.Right, forDrag: false, null, structureBoundaryWalkingResult, sequenceInWasSnapped: true, sequenceOutWasSnapped);
		HandleStructureBoundaryWalkingResult(structureBoundaryWalkingResult, deltaX);
	}

	private static void FillOutStructureBoundaryWalkingResult(SnapperWrapper node, StructureBoundaryWalkingResult structureBoundaryWalkingResult, bool sequenceInWasSnapped, bool nodeAlreadyMoved, double deltaX)
	{
		if (node != null && node.IsRightStructureSpecialNode)
		{
			structureBoundaryWalkingResult.StructureBoundaryNode = node;
			structureBoundaryWalkingResult.HitSnappedStructureBoundary = sequenceInWasSnapped;
			structureBoundaryWalkingResult.StructureBoundaryNodeAlreadyMoved = nodeAlreadyMoved;
			structureBoundaryWalkingResult.OriginalDeltaX = deltaX;
		}
	}

	private static double ComputeRequiredDiagramWidth(Structure structure)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<SnapperWrapper> source = from t in structure.NestedDiagrams.SelectMany((NestedDiagram t) => t.Nodes)
			select new SnapperWrapper(t);
		IEnumerable<double> first = source.Where((SnapperWrapper t) => !t.IsRightStructureSpecialNode).Select((SnapperWrapper t) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			Rect bounds = t.Bounds;
			return bounds.Right;
		});
		IEnumerable<double> second = source.Where((SnapperWrapper t) => t.IsRightStructureSpecialNode && X3WireHelper.GetNodeSequenceTerminal(t, Direction.Input).Connected).Select((SnapperWrapper t) =>
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			Wire wireIfConnected = X3WireHelper.GetNodeSequenceTerminal(t, Direction.Input).GetWireIfConnected();
			if (wireIfConnected.WireTerminals.Count == 2)
			{
				NodeTerminal nodeTerminal = wireIfConnected.WireTerminals[0].ConnectedWireableTerminal as NodeTerminal;
				NodeTerminal nodeTerminal2 = wireIfConnected.WireTerminals[1].ConnectedWireableTerminal as NodeTerminal;
				if (nodeTerminal != null && nodeTerminal2 != null)
				{
					Point val = nodeTerminal.DiagramHotspot();
					double y = val.Y;
					Point val2 = nodeTerminal2.DiagramHotspot();
					if (y == val2.Y)
					{
						Rect bounds = t.Bounds;
						double num2 = bounds.Width + t.RightStructureSpecialNodePadding;
						if (nodeTerminal.Node != t.Node)
						{
							Rect bounds2 = nodeTerminal.Node.Bounds;
							return bounds2.Right + num2;
						}
						Rect bounds3 = nodeTerminal2.Node.Bounds;
						return bounds3.Right + num2;
					}
				}
			}
			return double.NegativeInfinity;
		});
		Size minimumSize = structure.MinimumSize;
		double width = minimumSize.Width;
		Thickness outerBorderThickness = structure.OuterBorderThickness;
		double num = width - outerBorderThickness.Left;
		Thickness outerBorderThickness2 = structure.OuterBorderThickness;
		double item = num - outerBorderThickness2.Right;
		return first.Concat(second).Concat(item.SingleItemAsEnumerable()).Max();
	}

	private static void GrowOrShrinkStructure(StructureBoundaryWalkingResult structureBoundaryWalkingResult, double deltaX)
	{
		Structure structure = structureBoundaryWalkingResult.StructureBoundaryNode.StructureBuiltInHelperForStructureSpecialNode.Structure;
		WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(structure, Direction.Output);
		Wire wireIfConnected = nodeSequenceTerminal.GetWireIfConnected();
		bool sequenceOutWasSnapped = wireIfConnected != null && X3WireHelper.IsWireSnapped(wireIfConnected);
		double num = deltaX;
		if (structureBoundaryWalkingResult.StructureBoundaryNodeAlreadyMoved)
		{
			num -= structureBoundaryWalkingResult.OriginalDeltaX;
		}
		structureBoundaryWalkingResult.StructureBoundaryNode.Shift(num, 0.0);
		MoveNodeChainRecursiveFirstNodeDone(structure, deltaX, 0.0, sequenceOutWasSnapped);
	}

	private static void HandleStructureBoundaryWalkingResult(StructureBoundaryWalkingResult structureBoundaryWalkingResult, double deltaX)
	{
		if (structureBoundaryWalkingResult.StructureBoundaryNode == null)
		{
			return;
		}
		if (deltaX < 0.0)
		{
			if (structureBoundaryWalkingResult.HitSnappedStructureBoundary)
			{
				Structure structure = structureBoundaryWalkingResult.StructureBoundaryNode.StructureBuiltInHelperForStructureSpecialNode.Structure;
				double num = ComputeRequiredDiagramWidth(structure);
				double width = structureBoundaryWalkingResult.StructureBoundaryNode.TerminalDiagram.Width;
				double val = Math.Max(deltaX, num - width);
				val = Math.Min(val, 0.0);
				GrowOrShrinkStructure(structureBoundaryWalkingResult, val);
			}
		}
		else if (structureBoundaryWalkingResult.HitSnappedStructureBoundary)
		{
			GrowOrShrinkStructure(structureBoundaryWalkingResult, deltaX);
		}
		else
		{
			Structure structure2 = structureBoundaryWalkingResult.StructureBoundaryNode.StructureBuiltInHelperForStructureSpecialNode.Structure;
			double num2 = ComputeRequiredDiagramWidth(structure2);
			double width2 = structureBoundaryWalkingResult.StructureBoundaryNode.TerminalDiagram.Width;
			double val2 = Math.Min(deltaX, num2 - width2);
			val2 = Math.Max(val2, 0.0);
			GrowOrShrinkStructure(structureBoundaryWalkingResult, val2);
		}
		WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(structureBoundaryWalkingResult.StructureBoundaryNode, Direction.Input);
		Wire wireIfConnected = nodeSequenceTerminal.GetWireIfConnected();
		if (wireIfConnected != null)
		{
			List<WireableTerminal> list = (from t in wireIfConnected.WireTerminals
				select t.ConnectedWireableTerminal into t
				where t != null
				select t).ToList();
			if (list.Count == 2)
			{
				wireIfConnected.Delete();
				list[0].Diagram.WireWithinNoAutoRouting(list[0], list[1]);
			}
		}
	}

	private static bool Implies(bool a, bool b)
	{
		if (a)
		{
			return b;
		}
		return true;
	}

	private static void MoveNodeChainRecursiveCore(SnapperWrapper node, double deltaX, double deltaY, HashSet<SnapperWrapper> movedNodes, WalkDirection walkDirection, bool forDrag, Dictionary<Element, IShiftableViewModel> modelToViewModel, StructureBoundaryWalkingResult structureBoundaryWalkingResult, bool sequenceInWasSnapped, bool? sequenceOutWasSnappedWhereHasValueImpliesSkipNode)
	{
		X3Log.DebugLog.Assert(forDrag == (modelToViewModel != null), "Unexpected parameter combination of forDrag/modelToViewModel");
		X3Log.DebugLog.Assert(Implies(walkDirection == WalkDirection.Left, forDrag), "Unexpected parameter combination of walkDirection/forDrag");
		X3Log.DebugLog.Assert(Implies(sequenceOutWasSnappedWhereHasValueImpliesSkipNode.HasValue, !forDrag), "Unexpected parameter combination of sequenceOutWasSnappedOverride/forDrag");
		Direction direction = ((walkDirection == WalkDirection.Left) ? Direction.Input : Direction.Output);
		if ((forDrag && !modelToViewModel.ContainsKey(node.Node)) || movedNodes.Contains(node))
		{
			return;
		}
		movedNodes.Add(node);
		bool hasValue = sequenceOutWasSnappedWhereHasValueImpliesSkipNode.HasValue;
		if (node.IsStructureSpecialNode)
		{
			FillOutStructureBoundaryWalkingResult(node, structureBoundaryWalkingResult, sequenceInWasSnapped, hasValue, deltaX);
			return;
		}
		WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(node, direction);
		Wire wire = null;
		if (nodeSequenceTerminal != null)
		{
			wire = nodeSequenceTerminal.GetWireIfConnected();
		}
		bool sequenceInWasSnapped2 = sequenceOutWasSnappedWhereHasValueImpliesSkipNode ?? (wire != null && X3WireHelper.IsWireSnapped(wire));
		if (!hasValue)
		{
			node.Shift(deltaX, deltaY);
			if (forDrag && modelToViewModel.ContainsKey(node.Node))
			{
				IShiftableViewModel shiftableViewModel = modelToViewModel[node.Node];
				shiftableViewModel.CanvasOffsetLeft = 0.0 - deltaX;
				shiftableViewModel.CanvasOffsetTop = 0.0 - deltaY;
				foreach (Terminal terminal in node.Node.Terminals)
				{
					if (terminal.Connected && X3DataTypeHelper.GetX3TypeFromDataType(terminal.DataType) != X3Type.X3Sequence && modelToViewModel.ContainsKey(terminal))
					{
						IShiftableViewModel shiftableViewModel2 = modelToViewModel[terminal];
						shiftableViewModel2.CanvasOffsetLeft = 0.0 - deltaX;
						shiftableViewModel2.CanvasOffsetTop = 0.0 - deltaY;
					}
				}
				if (node.Node is PairedConfigurableMethodCall)
				{
					ConfigurableCaseStructure pairedStructure = ((PairedConfigurableMethodCall)node.Node).PairedStructure;
					IShiftableViewModel shiftableViewModel3 = modelToViewModel[pairedStructure];
					shiftableViewModel3.CanvasOffsetLeft = 0.0 - deltaX;
					shiftableViewModel3.CanvasOffsetTop = 0.0 - deltaY;
					foreach (Terminal terminal2 in pairedStructure.Terminals)
					{
						if (terminal2.Connected && X3DataTypeHelper.GetX3TypeFromDataType(terminal2.DataType) != X3Type.X3Sequence && modelToViewModel.ContainsKey(terminal2))
						{
							IShiftableViewModel shiftableViewModel4 = modelToViewModel[terminal2];
							shiftableViewModel4.CanvasOffsetLeft = 0.0 - deltaX;
							shiftableViewModel4.CanvasOffsetTop = 0.0 - deltaY;
						}
					}
				}
			}
		}
		if (node.Kind == WrapperKind.Node)
		{
			if (walkDirection == WalkDirection.Right)
			{
				if (node.Node is PairedConfigurableMethodCall)
				{
					SnapperWrapper node2 = new SnapperWrapper(((PairedConfigurableMethodCall)node.Node).PairedStructure);
					MoveNodeChainRecursiveCore(node2, deltaX, deltaY, movedNodes, walkDirection, forDrag, modelToViewModel, structureBoundaryWalkingResult, sequenceInWasSnapped, null);
					return;
				}
			}
			else if (node.Node is ConfigurableCaseStructure)
			{
				SnapperWrapper node3 = new SnapperWrapper(((ConfigurableCaseStructure)node.Node).PairedConfigurableMethodCall);
				MoveNodeChainRecursiveCore(node3, deltaX, deltaY, movedNodes, walkDirection, forDrag, modelToViewModel, structureBoundaryWalkingResult, sequenceInWasSnapped, null);
				return;
			}
		}
		if (wire == null)
		{
			return;
		}
		IList<Terminal> source = ((walkDirection == WalkDirection.Left) ? wire.InputTerminals : wire.OutputTerminals);
		IEnumerable<Wireable> enumerable = source.Select((Terminal outTerms) => (Wireable)((WireableTerminal)outTerms.ConnectedTerminal).Parent);
		enumerable.Select((Wireable t) => new SnapperWrapper(t));
		foreach (Wireable item in enumerable)
		{
			MoveNodeChainRecursiveCore(new SnapperWrapper(item), deltaX, deltaY, movedNodes, walkDirection, forDrag, modelToViewModel, structureBoundaryWalkingResult, sequenceInWasSnapped2, null);
		}
	}

	public static void MakeSpaceAndStartWiring(SnapperWrapper thisNode, FrameworkElement nodeVisual)
	{
		if (thisNode.TransactionManager.IsTransacting)
		{
			return;
		}
		WireableTerminal nodeSequenceTerminal = X3WireHelper.GetNodeSequenceTerminal(thisNode, Direction.Output);
		if (nodeSequenceTerminal.Connected)
		{
			Wire wire = (Wire)nodeSequenceTerminal.ConnectedTerminal.Parent;
			if (X3WireHelper.IsWireSnapped(wire))
			{
				WireTerminal wireSequenceTerminal = X3WireHelper.GetWireSequenceTerminal(wire, Direction.Output);
				WireableTerminal nextInputTerminal = (WireableTerminal)wireSequenceTerminal.ConnectedTerminal;
				using IActiveTransaction activeTransaction = thisNode.TransactionManager.BeginTransaction("Make Wire Space", TransactionPurpose.User);
				MakeSpace(thisNode, nodeSequenceTerminal, wire, nextInputTerminal);
				activeTransaction.Commit();
			}
		}
		WiringTool.GetWiringTool(nodeVisual)?.StartOrEndWiringFromTerminal(nodeSequenceTerminal, nodeVisual);
	}
}
