using System;
using System.Collections.Generic;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.Model.Wiring;

public class SnapperWrapper
{
	public Node Node { get; private set; }

	public SequenceNode SequenceNode
	{
		get
		{
			if (Kind == WrapperKind.SequenceNode)
			{
				return (SequenceNode)Node;
			}
			throw new InvalidOperationException("Not a SequenceNode wrapper");
		}
	}

	public WrapperKind Kind
	{
		get
		{
			if (Node is SequenceNode)
			{
				return WrapperKind.SequenceNode;
			}
			return WrapperKind.Node;
		}
	}

	public StructureBuiltInHelper StructureBuiltInHelperForStructureSpecialNode
	{
		get
		{
			if (Node is SequenceNode)
			{
				return SequenceNode.StructureBuiltInHelper;
			}
			if (Node is BuiltInConfigurableMethodCall)
			{
				return ((BuiltInConfigurableMethodCall)Node).StructureBuiltInHelper;
			}
			return null;
		}
	}

	public bool IsStructureSpecialNode
	{
		get
		{
			if (!(Node is SequenceNode))
			{
				return Node is BuiltInConfigurableMethodCall;
			}
			return true;
		}
	}

	public bool IsRightStructureSpecialNode
	{
		get
		{
			if (Node is SequenceNode)
			{
				return SequenceNode.Direction == Direction.Input;
			}
			if (Node is BuiltInConfigurableMethodCall)
			{
				return ((BuiltInConfigurableMethodCall)Node).CallType == BuiltInConfigurableMethodCallType.StopCondition;
			}
			return false;
		}
	}

	public double RightStructureSpecialNodePadding
	{
		get
		{
			if (Node is SequenceNode)
			{
				return SequenceNode.ConfigurableCaseDiagram.RightPadding;
			}
			return 0.0;
		}
	}

	public Rect Bounds
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Node.Bounds;
		}
	}

	public IEnumerable<WireableTerminal> WireableTerminals => Node.WireableTerminals;

	public Diagram TerminalDiagram => Node.Diagram;

	public bool CannotInsertOver
	{
		get
		{
			if (!(Node is ConfigurableWhileLoop) && !(Node is ConfigurableCaseStructure) && (!(Node is BuiltInConfigurableMethodCall) || ((BuiltInConfigurableMethodCall)Node).CallType != BuiltInConfigurableMethodCallType.LoopIndex))
			{
				if (Kind == WrapperKind.SequenceNode)
				{
					return SequenceNode.Direction == Direction.Output;
				}
				return false;
			}
			return true;
		}
	}

	public bool CannotSnapToMyRight
	{
		get
		{
			if (!(Node is PairedConfigurableMethodCall) && (!(Node is BuiltInConfigurableMethodCall) || ((BuiltInConfigurableMethodCall)Node).CallType != BuiltInConfigurableMethodCallType.StopCondition))
			{
				if (Kind == WrapperKind.SequenceNode)
				{
					return SequenceNode.Direction == Direction.Input;
				}
				return false;
			}
			return true;
		}
	}

	public bool CannotSnapToMyLeft
	{
		get
		{
			if (!(Node is ConfigurableCaseStructure) && (!(Node is BuiltInConfigurableMethodCall) || ((BuiltInConfigurableMethodCall)Node).CallType != BuiltInConfigurableMethodCallType.LoopIndex))
			{
				if (Kind == WrapperKind.SequenceNode)
				{
					return SequenceNode.Direction == Direction.Output;
				}
				return false;
			}
			return true;
		}
	}

	public ITransactionManager TransactionManager => Node.TransactionManager;

	public static bool CanSnapTo(object element)
	{
		if (!(element is ConfigurableWhileLoop) && !(element is ConfigurableCaseStructure) && !(element is ConfigurableMethodCall) && !(element is ConfigurableFlatCaseStructure))
		{
			return element is SequenceNode;
		}
		return true;
	}

	public void Shift(double x, double y)
	{
		if (Node is IHaveSequenceTerminalMaster)
		{
			IHaveSequenceTerminalMaster haveSequenceTerminalMaster = (IHaveSequenceTerminalMaster)Node;
			haveSequenceTerminalMaster.MasterSequenceTerminal.Node.Top += y;
		}
		else
		{
			Node.Top += y;
		}
		Node.Left += x;
		if (Node is BuiltInConfigurableMethodCall)
		{
			BuiltInConfigurableMethodCall builtInConfigurableMethodCall = (BuiltInConfigurableMethodCall)Node;
			builtInConfigurableMethodCall.ConfigurableWhileLoop.SnapSidesToBuiltIns();
			builtInConfigurableMethodCall.ConfigurableWhileLoop.SlaveSequenceTerminalsToBuiltIns();
		}
		else if (Node is SequenceNode)
		{
			SequenceNode.ConfigurableCaseStructure.SnapSidesToBuiltIns((ConfigurableCaseDiagram)SequenceNode.Diagram);
			SequenceNode.ConfigurableCaseStructure.KeepSequenceTerminalsInLine();
		}
	}

	public SnapperWrapper(Wireable wireable)
	{
		if (wireable is Node)
		{
			Node = (Node)wireable;
			return;
		}
		throw new ArgumentException("SnapperWrapper only supports Node and SequenceNode");
	}

	public bool AlreadySelected(HashSet<Node> selectedNodes)
	{
		if (Kind == WrapperKind.Node)
		{
			return selectedNodes.Contains(Node);
		}
		return false;
	}
}
