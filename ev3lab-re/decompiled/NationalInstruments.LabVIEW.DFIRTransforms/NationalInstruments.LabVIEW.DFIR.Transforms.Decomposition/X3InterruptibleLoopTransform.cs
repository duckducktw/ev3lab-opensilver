using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;

public class X3InterruptibleLoopTransform : IDFIRTransform
{
	public const string X3LoopInterruptNameToken = "X3LoopInterruptName";

	public const string X3InterruptTerminalToken = "InterruptTerminal";

	public const string X3InterruptsToListenForDataItemToken = "X3InterruptsToListenForDataItemToken";

	private Dictionary<Structure, DataAccessor> _x3InterruptDataAccessorMap;

	private Dictionary<Structure, Tunnel> _x3InterruptTunnelMap;

	private HandleLoopInterruptName _handleLoopInterruptName;

	private SparseAttributeToken<bool> ModifiedNodesAttributeToken { get; set; }

	public X3InterruptibleLoopTransform(HandleLoopInterruptName handleLoopInterruptName)
	{
		_x3InterruptDataAccessorMap = new Dictionary<Structure, DataAccessor>();
		_x3InterruptTunnelMap = new Dictionary<Structure, Tunnel>();
		_handleLoopInterruptName = handleLoopInterruptName;
	}

	public void Execute(VirtualInstrument dfirVI)
	{
		dfirVI.VerifyArgumentIsNotNull("dfirvi");
		if (dfirVI.HasNamedBaseAttributeToken("DFIRTransformSemanticAnalysisNodeMarkingToken"))
		{
			ModifiedNodesAttributeToken = dfirVI.GetNamedSparseAttributeToken<bool>("DFIRTransformSemanticAnalysisNodeMarkingToken");
		}
		else
		{
			ModifiedNodesAttributeToken = null;
		}
		CreateInterruptConnections(dfirVI);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void CreateInterruptConnections(Structure structure)
	{
		SparseAttributeToken<object> sparseAttributeToken = null;
		SparseAttributeToken<bool> sparseAttributeToken2 = null;
		SparseAttributeToken<object> interruptDataItemToken = null;
		Wire wire = null;
		sparseAttributeToken = structure.VI.GetOrCreateNamedSparseAttributeToken<object>("X3LoopInterruptName");
		interruptDataItemToken = structure.VI.GetOrCreateNamedSparseAttributeToken<object>("X3InterruptsToListenForDataItemToken");
		sparseAttributeToken2 = structure.VI.GetOrCreateNamedSparseAttributeToken<bool>("InterruptTerminal");
		if (structure is VirtualInstrument)
		{
			VirtualInstrument virtualInstrument = structure as VirtualInstrument;
			IEnumerable<DataItem> source = virtualInstrument.DataItems.Where((DataItem t) => t.HasAttribute(interruptDataItemToken));
			DataItem dataItem = source.FirstOrDefault();
			if (dataItem != null)
			{
				DataAccessor dataAccessor = DataAccessor.Create(virtualInstrument.BlockDiagram, dataItem, Direction.Output);
				_x3InterruptDataAccessorMap.Add(dataAccessor.ParentDiagram.ParentStructure, dataAccessor);
			}
		}
		List<Diagram> list = structure.Diagrams.ToList();
		foreach (Diagram item in list)
		{
			List<Node> list2 = item.Nodes.ToList();
			foreach (Node item2 in list2)
			{
				if (item2 is Structure structure2)
				{
					if (structure2.HasAttribute(sparseAttributeToken))
					{
						string name = structure2.GetAttribute(sparseAttributeToken) as string;
						int num = _handleLoopInterruptName(name);
						Tunnel tunnel = structure2.CreateTunnel(Direction.Input, TunnelIndexingMode.NonIndexing, BuiltinDataType.Int32, BuiltinDataType.Int32);
						tunnel.SetAttribute(ModifiedNodesAttributeToken, value: true);
						Terminal interruptParameterTerminal = GetInterruptParameterTerminal(item);
						interruptParameterTerminal.SetAttribute(ModifiedNodesAttributeToken, value: true);
						OrPrimitive orPrimitive = OrPrimitive.Create(item);
						orPrimitive.SetAttribute(ModifiedNodesAttributeToken, value: true);
						Constant constant = Constant.Create(item, num);
						constant.SetAttribute(ModifiedNodesAttributeToken, value: true);
						if (interruptParameterTerminal.ParentNode is Wire)
						{
							interruptParameterTerminal.ConnectTo(orPrimitive.XTerminal);
						}
						else
						{
							wire = Wire.Create(item, interruptParameterTerminal, orPrimitive.XTerminal);
							wire.SetAttribute(ModifiedNodesAttributeToken, value: true);
						}
						wire = Wire.Create(item, constant.Terminals[0], orPrimitive.YTerminal);
						wire.SetAttribute(ModifiedNodesAttributeToken, value: true);
						wire = Wire.Create(item, orPrimitive.IsXOrYTerminal, tunnel.GetOuterTerminal(0));
						wire.SetAttribute(ModifiedNodesAttributeToken, value: true);
						_x3InterruptTunnelMap.Add(structure2, tunnel);
						BuildInterruptResetFrame(structure2, num);
					}
					else
					{
						Tunnel tunnel2 = structure2.CreateTunnel(Direction.Input, TunnelIndexingMode.NonIndexing, BuiltinDataType.Int32, BuiltinDataType.Int32);
						tunnel2.SetAttribute(ModifiedNodesAttributeToken, value: true);
						Terminal interruptParameterTerminal2 = GetInterruptParameterTerminal(item);
						if (interruptParameterTerminal2.ParentNode is Wire)
						{
							interruptParameterTerminal2.ConnectTo(tunnel2.GetOuterTerminal(0));
							tunnel2.GetOuterTerminal(0).SetAttribute(ModifiedNodesAttributeToken, value: true);
						}
						else
						{
							wire = Wire.Create(item, interruptParameterTerminal2, tunnel2.GetOuterTerminal(0));
							wire.SetAttribute(ModifiedNodesAttributeToken, value: true);
						}
						interruptParameterTerminal2.SetAttribute(ModifiedNodesAttributeToken, value: true);
						_x3InterruptTunnelMap.Add(structure2, tunnel2);
					}
					CreateInterruptConnections(structure2);
				}
				if (item2 is Constant constant2 && constant2.HasAttribute(sparseAttributeToken))
				{
					Terminal connectedTerminal = constant2.OutputTerminal.ConnectedTerminal;
					int num2 = _handleLoopInterruptName(constant2.GetAttribute(sparseAttributeToken) as string);
					constant2.Destroy();
					Constant constant3 = Constant.Create(item, num2, connectedTerminal.DataType);
					constant3.OutputTerminal.ConnectTo(connectedTerminal);
				}
				if (item2 is MethodCall methodCall && sparseAttributeToken2 != null)
				{
					foreach (Terminal terminal in methodCall.Terminals)
					{
						if (terminal.HasAttribute(sparseAttributeToken2) && terminal.GetAttribute(sparseAttributeToken2))
						{
							Terminal interruptParameterTerminal3 = GetInterruptParameterTerminal(item);
							interruptParameterTerminal3.SetAttribute(ModifiedNodesAttributeToken, value: true);
							if (interruptParameterTerminal3.ParentNode is Wire)
							{
								interruptParameterTerminal3.ConnectTo(terminal);
								terminal.SetAttribute(ModifiedNodesAttributeToken, value: true);
								continue;
							}
							wire = Wire.Create(item, interruptParameterTerminal3, terminal);
							wire.SetAttribute(ModifiedNodesAttributeToken, value: true);
						}
					}
				}
				if (!(item2 is FlatSequenceFrame flatSequenceFrame) || sparseAttributeToken2 == null)
				{
					continue;
				}
				foreach (Terminal terminal2 in flatSequenceFrame.Terminals)
				{
					if (terminal2.HasAttribute(sparseAttributeToken2) && terminal2.GetAttribute(sparseAttributeToken2))
					{
						Terminal interruptParameterTerminal4 = GetInterruptParameterTerminal(item);
						interruptParameterTerminal4.SetAttribute(ModifiedNodesAttributeToken, value: true);
						if (terminal2.IsConnected)
						{
							Wire wire2 = terminal2.ConnectedTerminal.ParentNode as Wire;
							Constant constant4 = wire2.SourceTerminal.ConnectedTerminal.ParentNode as Constant;
							constant4.Destroy();
							wire2.Destroy();
						}
						if (interruptParameterTerminal4.ParentNode is Wire)
						{
							interruptParameterTerminal4.ConnectTo(terminal2);
							terminal2.SetAttribute(ModifiedNodesAttributeToken, value: true);
							continue;
						}
						wire = Wire.Create(item, interruptParameterTerminal4, terminal2);
						wire.SetAttribute(ModifiedNodesAttributeToken, value: true);
					}
				}
			}
		}
	}

	private Terminal GetInterruptParameterTerminal(Diagram currentDiagram)
	{
		Terminal result;
		if (currentDiagram.ParentStructure is VirtualInstrument)
		{
			if (_x3InterruptDataAccessorMap.TryGetValue(currentDiagram.ParentStructure, out var value))
			{
				if (value.Terminal.IsConnected)
				{
					Wire wire = value.Terminal.ConnectedTerminal.ParentNode as Wire;
					result = wire.CreateBranch();
					wire.SetAttribute(ModifiedNodesAttributeToken, value: true);
				}
				else
				{
					result = value.Terminal;
				}
			}
			else
			{
				int num = 0;
				Constant constant = Constant.Create(currentDiagram, num);
				constant.SetAttribute(ModifiedNodesAttributeToken, value: true);
				result = constant.Terminals[0];
			}
		}
		else
		{
			Tunnel tunnel = _x3InterruptTunnelMap[currentDiagram.ParentStructure];
			tunnel.SetAttribute(ModifiedNodesAttributeToken, value: true);
			if (tunnel.GetInnerTerminal(currentDiagram.Index, 0).IsConnected)
			{
				Wire wire2 = tunnel.GetInnerTerminal(currentDiagram.Index, 0).ConnectedTerminal.ParentNode as Wire;
				result = wire2.CreateBranch();
				wire2.SetAttribute(ModifiedNodesAttributeToken, value: true);
			}
			else
			{
				result = tunnel.GetInnerTerminal(currentDiagram.Index, 0);
			}
		}
		return result;
	}

	private void BuildInterruptResetFrame(Structure dfirLoop, int interruptValue)
	{
		Frame frame = Frame.Create(dfirLoop.ParentDiagram);
		frame.SetAttribute(ModifiedNodesAttributeToken, value: true);
		foreach (Node orderUpstreamNode in dfirLoop.OrderUpstreamNodes)
		{
			Node.CreateOrderConnection(orderUpstreamNode, frame);
		}
		Node.CreateOrderConnection(frame, dfirLoop);
		ConfigurableGlobal configurableGlobal = ConfigurableGlobal.Create(frame.Diagram, "X3GlobalInterruptMaster", 1);
		configurableGlobal.Terminals[0].DataType = BuiltinDataType.Int32;
		configurableGlobal.Terminals[0].Direction = Direction.Output;
		Constant constant = Constant.Create(frame.Diagram, interruptValue);
		AndPrimitive andPrimitive = AndPrimitive.Create(frame.Diagram);
		configurableGlobal.Terminals[0].WireTo(andPrimitive.XTerminal);
		constant.OutputTerminal.WireTo(andPrimitive.YTerminal);
		IsGreaterThan0Primitive isGreaterThan0Primitive = IsGreaterThan0Primitive.Create(frame.Diagram);
		andPrimitive.IsXAndYTerminal.WireTo(isGreaterThan0Primitive.XTerminal);
		CaseStructure caseStructure = CaseStructure.Create(frame.Diagram);
		caseStructure.CreateDiagram();
		caseStructure.Selector.CreateRange(0, DataRange.CreateSingleValueRange(false));
		caseStructure.Selector.CreateRange(1, DataRange.CreateSingleValueRange(true));
		isGreaterThan0Primitive.IsXGreaterThan0Terminal.WireTo(caseStructure.Selector.GetOuterTerminal(0));
		ExclusiveOrPrimitive exclusiveOrPrimitive = ExclusiveOrPrimitive.Create(caseStructure.Diagrams[1]);
		constant.OutputTerminal.WireTo(exclusiveOrPrimitive.XTerminal);
		configurableGlobal.Terminals[0].WireTo(exclusiveOrPrimitive.YTerminal);
		ConfigurableGlobal configurableGlobal2 = ConfigurableGlobal.Create(caseStructure.Diagrams[1], "X3GlobalInterruptMaster", 1);
		configurableGlobal2.Terminals[0].DataType = BuiltinDataType.Int32;
		configurableGlobal2.Terminals[0].Direction = Direction.Input;
		exclusiveOrPrimitive.IsXXorYTerminal.WireTo(configurableGlobal2.Terminals[0]);
		WaitPrimitive waitPrimitive = WaitPrimitive.Create(caseStructure.Diagrams[1]);
		Constant constant2 = Constant.Create(caseStructure.Diagrams[1], 25);
		constant2.OutputTerminal.WireTo(waitPrimitive.MillisecondsToWaitTerminal);
		Node.CreateOrderConnection(configurableGlobal2, waitPrimitive);
		foreach (Node item in frame.Diagram.Nodes.Concat(caseStructure.Diagrams[1].Nodes))
		{
			item.SetAttribute(ModifiedNodesAttributeToken, value: true);
			foreach (Terminal terminal in item.Terminals)
			{
				terminal.SetAttribute(ModifiedNodesAttributeToken, value: true);
			}
		}
	}
}
