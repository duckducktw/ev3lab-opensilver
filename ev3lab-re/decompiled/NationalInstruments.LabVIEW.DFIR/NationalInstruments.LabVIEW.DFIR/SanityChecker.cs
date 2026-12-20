using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class SanityChecker : NodeVisitor
{
	public static SanityChecker PreTypePropSanityChecker { get; private set; }

	public static SanityChecker PostTypePropSanityChecker { get; private set; }

	private bool ValidateTypePropagation { get; set; }

	private SanityChecker(bool validateTypePropagation)
	{
		ValidateTypePropagation = validateTypePropagation;
	}

	static SanityChecker()
	{
		PreTypePropSanityChecker = new SanityChecker(validateTypePropagation: false);
		PostTypePropSanityChecker = new SanityChecker(validateTypePropagation: true);
	}

	private static void Test<T>(T expected, T actual)
	{
		Test(expected, actual, string.Empty);
	}

	private static void Test<T>(T expected, T actual, string contextString)
	{
		if (!EqualityComparer<T>.Default.Equals(expected, actual))
		{
			throw new SanityException(contextString + ": Got '" + actual.ToString() + "', expected '" + expected.ToString() + "'.");
		}
	}

	private static void TestTrue(bool actual)
	{
		Test(expected: true, actual);
	}

	private static void TestTrue(bool actual, string contextString)
	{
		Test(expected: true, actual, contextString);
	}

	public void TestTerminal(Terminal terminal, Node expectedParent, Direction expectedDirection, IDataType expectedDataType)
	{
		Test(expectedParent, terminal.ParentNode, "Unexpected Parent Node");
		Direction direction = terminal.Direction;
		if (direction != Direction.Unknown || ValidateTypePropagation)
		{
			Test(expectedDirection, direction, "Unexpected Terminal Direction");
		}
		if (expectedDataType != null)
		{
			Test(expectedDataType, terminal.DataType, "Unexpected Terminal DataType");
		}
		TestTrue(expectedParent.Terminals.Contains(terminal), "Terminal could not be found in parent Node");
		switch (direction)
		{
		case Direction.Input:
			TestTrue(expectedParent.Terminals.Where(Terminal.IsInput).Contains(terminal), "Terminal could not be found in parent Node using an input filter");
			break;
		case Direction.Output:
			TestTrue(expectedParent.Terminals.Where(Terminal.IsOutput).Contains(terminal), "Terminal could not be found in parent Node using an output filter");
			break;
		case Direction.Unknown:
			if (ValidateTypePropagation)
			{
				throw new SanityException("Unexpected Unknown Direction");
			}
			TestTrue(terminal.ParentNode is Tunnel, "Only Tunnels should ever have unknown direction, and only before type propagation");
			break;
		default:
			throw new SanityException("Bad Direction");
		}
		Terminal connectedTerminal = terminal.ConnectedTerminal;
		if (connectedTerminal != null)
		{
			Test(connectedTerminal.ConnectedTerminal, terminal, "The two Terminals should both reference each other");
			if (ValidateTypePropagation)
			{
				Direction direction2 = terminal.Direction;
				Direction direction3 = connectedTerminal.Direction;
				Test(direction3, Terminal.InvertDirection(direction2), "The two Terminals have incompatible directions after type propagation");
				IDataType dataType = terminal.DataType;
				IDataType dataType2 = connectedTerminal.DataType;
				Test(dataType, dataType2, "The two terminals have incompatible datatypes after type propagation");
			}
		}
	}

	protected override void VisitArrayIndexNode(ArrayIndexNode arrayIndexNode)
	{
		Test(typeof(ArrayIndexNode), arrayIndexNode.GetType(), "Unexpected Class Type");
		base.VisitArrayIndexNode(arrayIndexNode);
		Test(1 + arrayIndexNode.NumberOfChunks * (1 + arrayIndexNode.NumberOfDimensions), arrayIndexNode.Terminals.Count, "Number of terminals on ArrayIndexNode doesn't add up");
		if (ValidateTypePropagation)
		{
			Test(arrayIndexNode.NumberOfValidDimensions, arrayIndexNode.NumberOfDimensions, "Number of dimensions is inappropriate");
		}
		else
		{
			TestTrue(arrayIndexNode.NumberOfDimensions >= arrayIndexNode.NumberOfValidDimensions, "Number of dimensions is inappropriate");
		}
		for (int i = 0; i < arrayIndexNode.NumberOfChunks; i++)
		{
			for (int j = 0; j < arrayIndexNode.NumberOfDimensions; j++)
			{
				TestTerminal(arrayIndexNode.GetIndexTerminal(i, j), arrayIndexNode, Direction.Input, BuiltinDataType.Int32);
			}
		}
	}

	protected override void VisitBorderNode(BorderNode borderNode)
	{
		base.VisitBorderNode(borderNode);
		if (ValidateTypePropagation)
		{
			Direction direction = borderNode.Direction;
			TestTrue(direction != Direction.NoDirection, "BorderNode Direction");
		}
		Test(borderNode.Terminals.Count, borderNode.GetNumberOfOuterTerminals() + borderNode.GetNumberOfInnerTerminalsPerDiagram() * borderNode.ParentStructure.Diagrams.Count, "BorderNode Terminal Count");
		foreach (Terminal terminal in borderNode.Terminals)
		{
			Node associatedStructureOrDiagram = borderNode.GetAssociatedStructureOrDiagram(terminal);
			TestTrue(associatedStructureOrDiagram.Terminals.Contains(terminal), "BorderNode Structure/Diagram Association");
			bool flag = associatedStructureOrDiagram == borderNode.ParentStructure;
			if (!flag)
			{
				foreach (Diagram diagram in borderNode.ParentStructure.Diagrams)
				{
					if (associatedStructureOrDiagram == diagram)
					{
						flag = true;
						break;
					}
				}
			}
			TestTrue(flag, "BorderNode Terminal on unexpected Structure/Diagram");
		}
	}

	protected override void VisitBuildArrayNode(BuildArrayNode buildArrayNode)
	{
		Test(typeof(BuildArrayNode), buildArrayNode.GetType(), "Unexpected Class Type");
		base.VisitBuildArrayNode(buildArrayNode);
		TestTrue(buildArrayNode.NumberOfInputs > 0, "Number of Inputs on BuildArrayNode");
		if (!ValidateTypePropagation)
		{
			return;
		}
		Terminal arrayOutTerminal = buildArrayNode.ArrayOutTerminal;
		IDataType dataType = arrayOutTerminal.DataType;
		TestTrue(dataType.IsArray, "Array Out terminal should be an array type");
		IDataType elementType = dataType.GetElementType();
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < buildArrayNode.NumberOfInputs; i++)
		{
			Terminal inputTerminal = buildArrayNode.GetInputTerminal(i);
			IDataType dataType2 = inputTerminal.DataType;
			int val = 0;
			if (dataType2.IsArray)
			{
				val = dataType2.GetArrayRank();
				IDataType elementType2 = dataType2.GetElementType();
				TestTrue(elementType2 == elementType || dataType2 == elementType, "Type of input to BuildArrayNode should be same as output element type");
			}
			else
			{
				Test(elementType, dataType2, "Type of input to Build Array Node should be same as output element type");
			}
			num = Math.Min(num, val);
			num2 = Math.Max(num2, val);
		}
		TestTrue(num2 - num <= 1, "Dimensions of Build Array Node are not compatible");
		bool concatenateInputs = buildArrayNode.ConcatenateInputs;
		int num3 = num2;
		if (!concatenateInputs)
		{
			Test(num2, num, "When elements are not concatenated, all dimensions must be the same");
			num3++;
		}
		int arrayRank = dataType.GetArrayRank();
		Test(num3, arrayRank, "Output dimension of Build Array Node is not what is expected");
	}

	protected override void VisitCaseSelector(CaseSelector caseSelector)
	{
		base.VisitCaseSelector(caseSelector);
	}

	protected override void VisitCaseStructure(CaseStructure caseStructure)
	{
		Test(typeof(CaseStructure), caseStructure.GetType(), "Unexpected Class Type");
		base.VisitCaseStructure(caseStructure);
		caseStructure.Selector.AcceptVisitor(this);
	}

	protected override void VisitConstant(Constant constant)
	{
		Test(typeof(Constant), constant.GetType(), "Unexpected Class Type");
		base.VisitConstant(constant);
		Test(0, constant.Terminals.Where(Terminal.IsInput).Count(), "Zero Constant Input Data Terminals");
		Test(1, constant.Terminals.Where(Terminal.IsOutput).Count(), "One Constant Output Data Terminal");
		Test(constant.DataType, constant.OutputTerminal.DataType, "Constant Data Type Mismatch");
		TestTerminal(constant.OutputTerminal, constant, Direction.Output, constant.DataType);
	}

	protected override void VisitDataAccessor(DataAccessor dataAccessor)
	{
		Test(typeof(DataAccessor), dataAccessor.GetType(), "Unexpected Class Type");
		base.VisitDataAccessor(dataAccessor);
		Test(1, dataAccessor.Terminals.Count, "One DataAccessor Data Terminal");
		Test(dataAccessor.Terminals[0], dataAccessor.Terminal, "DataAccessor Terminal Mismatch");
	}

	protected override void VisitDiagram(Diagram diagram)
	{
		Test(typeof(Diagram), diagram.GetType(), "Unexpected Class Type");
		base.VisitDiagram(diagram);
		Structure parentStructure = diagram.ParentStructure;
		Test(diagram, parentStructure.Diagrams[diagram.Index], "Diagram index mismatch");
		int num = 0;
		foreach (Diagram diagram2 in parentStructure.Diagrams)
		{
			if (diagram2 == diagram)
			{
				num++;
			}
		}
		Test(1, num, "Diagram and Structure Association");
		foreach (Node node in diagram.Nodes)
		{
			Test(diagram, node.ParentDiagram, "Diagram Node List");
			node.AcceptVisitor(this);
		}
		_ = diagram.Terminals.Count;
		_ = 0;
	}

	protected override void VisitForLoop(ForLoop forLoop)
	{
		Test(typeof(ForLoop), forLoop.GetType(), "Unexpected Class Type");
		base.VisitForLoop(forLoop);
		Test(forLoop, forLoop.LoopMax.ParentStructure, "ForLoop LoopMax Association");
		forLoop.LoopMax.AcceptVisitor(this);
	}

	protected override void VisitInitializeArrayNode(InitializeArrayNode initializeArrayNode)
	{
		Test(typeof(InitializeArrayNode), initializeArrayNode.GetType(), "Unexpected Class Type");
		base.VisitInitializeArrayNode(initializeArrayNode);
		TestTrue(initializeArrayNode.NumberOfDimensions > 0, "Number of Inputs on InitializeArrayNode");
		if (ValidateTypePropagation)
		{
			Terminal elementTerminal = initializeArrayNode.ElementTerminal;
			IDataType dataType = elementTerminal.DataType;
			Terminal arrayOutTerminal = initializeArrayNode.ArrayOutTerminal;
			IDataType dataType2 = arrayOutTerminal.DataType;
			IDataType elementType = dataType2.GetElementType();
			Test(elementType, dataType, "Type of element of input to InitializeArrayNode should be same as output element type");
			int arrayRank = dataType2.GetArrayRank();
			int numberOfDimensions = initializeArrayNode.NumberOfDimensions;
			Test(numberOfDimensions, arrayRank, "InitializeArrayNode output dimensions don't match inputs");
		}
	}

	protected override void VisitInsertIntoArrayNode(InsertIntoArrayNode insertIntoArrayNode)
	{
		Test(typeof(InsertIntoArrayNode), insertIntoArrayNode.GetType(), "Unexpected Class Type");
		base.VisitInsertIntoArrayNode(insertIntoArrayNode);
		Test(insertIntoArrayNode.NumberOfElements > 0, actual: true, "Number of Inputs on InsertIntoArrayNode");
		if (ValidateTypePropagation)
		{
			Terminal arrayInTerminal = insertIntoArrayNode.ArrayInTerminal;
			IDataType dataType = arrayInTerminal.DataType;
			IDataType elementType = dataType.GetElementType();
			Terminal arrayOutTerminal = insertIntoArrayNode.ArrayOutTerminal;
			IDataType dataType2 = arrayOutTerminal.DataType;
			IDataType elementType2 = dataType2.GetElementType();
			int arrayRank = dataType.GetArrayRank();
			TestTrue(arrayRank != 0, "InsertIntoArrayNode input size is zero");
			int arrayRank2 = dataType2.GetArrayRank();
			int numberOfDimensions = insertIntoArrayNode.NumberOfDimensions;
			Test(numberOfDimensions, arrayRank2, "InsertIntoArrayNode output does not match input dimensions");
			Test(elementType2, elementType, "Type of element of input to InsertIntoArrayNode should be same as output element type");
			IDataType @int = BuiltinDataType.Int32;
			for (int i = 0; i < insertIntoArrayNode.NumberOfDimensions; i++)
			{
				TestTerminal(insertIntoArrayNode.GetIndexTerminal(i), insertIntoArrayNode, Direction.Input, @int);
			}
		}
	}

	protected override void VisitInterleaveArrayNode(InterleaveArrayNode interleaveArrayNode)
	{
		Test(typeof(InterleaveArrayNode), interleaveArrayNode.GetType(), "Unexpected Class Type");
		base.VisitInterleaveArrayNode(interleaveArrayNode);
		TestTrue(interleaveArrayNode.NumberOfInputs > 0, "Number of Inputs on InterleaveArrayNode");
		if (ValidateTypePropagation)
		{
			Terminal arrayOutTerminal = interleaveArrayNode.ArrayOutTerminal;
			IDataType dataType = arrayOutTerminal.DataType;
			TestTrue(dataType.IsArray, "Array Out terminal should be an array type");
			Test(1, dataType.GetArrayRank(), "Output array must be 1-Dimensional");
			IDataType elementType = dataType.GetElementType();
			for (int i = 0; i < interleaveArrayNode.NumberOfInputs; i++)
			{
				Terminal inputTerminal = interleaveArrayNode.GetInputTerminal(i);
				IDataType dataType2 = inputTerminal.DataType;
				TestTrue(dataType2.IsArray, "Input terminal must be an array");
				int arrayRank = dataType2.GetArrayRank();
				Test(1, arrayRank, "Input terminal must be one dimensional");
				IDataType elementType2 = dataType2.GetElementType();
				Test(elementType2, elementType, "Type of element of input to InterleaveArrayNode should be same as output element type");
			}
		}
	}

	protected override void VisitLoop(Loop loop)
	{
		base.VisitLoop(loop);
		Test(1, loop.Diagrams.Count, "One Loop Diagram");
		Test(loop, loop.LoopIndex.ParentStructure, "Loop LoopIndex Association");
		loop.LoopIndex.AcceptVisitor(this);
		Test(loop, loop.LoopCondition.ParentStructure, "Loop LoopCondition Association");
		loop.LoopCondition.AcceptVisitor(this);
	}

	protected override void VisitLoopCondition(LoopCondition loopCondition)
	{
		Test(typeof(LoopCondition), loopCondition.GetType(), "Unexpected Class Type");
		base.VisitLoopCondition(loopCondition);
		Test(Direction.Output, loopCondition.Direction, "Loop Condition Direction");
		Test(1, loopCondition.Terminals.Count, "Loop Condition Terminal Count");
		Terminal terminal = loopCondition.Terminals[0];
		TestTerminal(terminal, loopCondition, Direction.Input, null);
		TestTrue(terminal.DataType == BuiltinDataType.Boolean, "Loop Condition Data Type");
		LoopConditionType condition = loopCondition.Condition;
		TestTrue(condition == LoopConditionType.StopIfTrue || condition == LoopConditionType.ContinueIfTrue, "Loop Condition Condition");
	}

	protected override void VisitLoopIndex(LoopIndex loopIndex)
	{
		Test(typeof(LoopIndex), loopIndex.GetType(), "Unexpected Class Type");
		base.VisitLoopIndex(loopIndex);
		Test(Direction.Input, loopIndex.Direction, "Loop Index Direction");
		Test(1, loopIndex.Terminals.Count, "Loop Index Terminal Count");
		TestTerminal(loopIndex.Terminals[0], loopIndex, Direction.Output, null);
	}

	protected override void VisitLoopMax(LoopMax loopMax)
	{
		Test(typeof(LoopMax), loopMax.GetType(), "Unexpected Class Type");
		base.VisitLoopMax(loopMax);
		Test(Direction.Input, loopMax.Direction, "Loop Max Direction");
		Test(2, loopMax.Terminals.Count, "Loop Max Terminal Count");
		TestTerminal(loopMax.GetOuterTerminal(0), loopMax, Direction.Input, BuiltinDataType.Int32);
		TestTerminal(loopMax.GetInnerTerminal(0, 0), loopMax, Direction.Output, BuiltinDataType.Int32);
	}

	protected override void VisitNode(Node node)
	{
		VirtualInstrument virtualInstrument = node as VirtualInstrument;
		BorderNode borderNode = node as BorderNode;
		Diagram diagram = node as Diagram;
		if (virtualInstrument == null)
		{
			Test(node.ParentNode.VI, node.VI, "VI Association");
		}
		foreach (Terminal terminal in node.Terminals)
		{
			Terminal connectedTerminal = terminal.ConnectedTerminal;
			if (connectedTerminal != null)
			{
				Test(connectedTerminal.ParentDiagram, terminal.ParentDiagram, "Connected Terminal Diagram");
			}
		}
		if (borderNode == null && virtualInstrument == null && diagram == null)
		{
			TestTrue(node.ParentDiagram.Nodes.Contains(node), "Diagram Node List");
		}
		Structure structure = node as Structure;
		if (diagram == null && structure == null)
		{
			int num = 0;
			foreach (Terminal terminal2 in node.Terminals)
			{
				Test(num, terminal2.Index, "Terminal Index Mismatch");
				num++;
			}
		}
		foreach (Terminal item in node.Terminals.Where(Terminal.IsInput))
		{
			if (!(item.ParentNode is BorderNode borderNode2))
			{
				TestTrue(structure == null, "Structures Should Not Own Data Terminals");
				TestTrue(diagram == null, "Diagrams Should Not Own Data Terminals");
				TestTerminal(item, node, Direction.Input, null);
				continue;
			}
			if (structure != null)
			{
				Test(borderNode2.ParentStructure, node, "Border Node Ownership");
			}
			else if (diagram != null)
			{
				Test(borderNode2.ParentStructure.Diagrams[diagram.Index], diagram);
			}
			TestTerminal(item, borderNode2, Direction.Input, null);
		}
		foreach (Terminal item2 in node.Terminals.Where(Terminal.IsOutput))
		{
			if (!(item2.ParentNode is BorderNode borderNode3))
			{
				TestTrue(structure == null, "Structures Should Not Own Data Terminals");
				TestTrue(diagram == null, "Diagrams Should Not Own Data Terminals");
				TestTerminal(item2, node, Direction.Output, null);
				continue;
			}
			if (structure != null)
			{
				Test(borderNode3.ParentStructure, node, "Border Node Ownership");
			}
			else if (diagram != null)
			{
				Test(borderNode3.ParentStructure.Diagrams[diagram.Index], diagram);
			}
			TestTerminal(item2, borderNode3, Direction.Output, null);
		}
		if (ValidateTypePropagation)
		{
			Test(node.Terminals.Count, Enumerable.Count(node.Terminals, Terminal.IsInput) + Enumerable.Count(node.Terminals, Terminal.IsOutput), "Node Number of Terminals");
		}
		if (borderNode != null)
		{
		}
	}

	protected override void VisitPrimitive(Primitive primitive)
	{
		TestTrue((object)primitive.GetType() != typeof(Primitive), "Unexpected Class Type - Cannot directly instantiate first primitive");
		base.VisitPrimitive(primitive);
		int actual = Enumerable.Count(primitive.Terminals, Terminal.IsInput);
		int actual2 = Enumerable.Count(primitive.Terminals, Terminal.IsOutput);
		TypeSpecificPrimitiveData typeSpecificPrimitiveData = Primitive.GetTypeSpecificPrimitiveData(primitive);
		Test(typeSpecificPrimitiveData != null, actual: true, "Unexpected primitive");
		Test(typeSpecificPrimitiveData.NumInputTerminals, actual, "Unexpected number of input Terminals");
		Test(typeSpecificPrimitiveData.NumOutputTerminals, actual2, "Unexpected number of output Terminals");
	}

	protected override void VisitReplaceArraySubsetNode(ReplaceArraySubsetNode replaceArraySubsetNode)
	{
		Test(typeof(ReplaceArraySubsetNode), replaceArraySubsetNode.GetType(), "Unexpected Class Type");
		base.VisitReplaceArraySubsetNode(replaceArraySubsetNode);
		TestTrue(replaceArraySubsetNode.NumberOfDimensions > 0, "Number of Inputs on ReplaceArraySubsetNode");
		TestTrue(replaceArraySubsetNode.NumberOfChunks > 0, "Number of Chunks on ReplaceArraySubsetNode");
		if (!ValidateTypePropagation)
		{
			return;
		}
		Terminal arrayInTerminal = replaceArraySubsetNode.ArrayInTerminal;
		IDataType dataType = arrayInTerminal.DataType;
		IDataType elementType = dataType.GetElementType();
		Terminal arrayOutTerminal = replaceArraySubsetNode.ArrayOutTerminal;
		IDataType dataType2 = arrayOutTerminal.DataType;
		IDataType elementType2 = dataType2.GetElementType();
		int arrayRank = dataType.GetArrayRank();
		TestTrue(arrayRank != 0, "ReplaceArraySubsetNode input size is zero");
		int arrayRank2 = dataType2.GetArrayRank();
		int numberOfDimensions = replaceArraySubsetNode.NumberOfDimensions;
		Test(numberOfDimensions, arrayRank2, "ReplaceArraySubsetNode output does not match input dimensions");
		Test(elementType2, elementType, "Type of element of input to ReplaceArraySubsetNode should be same as output element type");
		IDataType @int = BuiltinDataType.Int32;
		for (int i = 0; i < replaceArraySubsetNode.NumberOfChunks; i++)
		{
			for (int j = 0; j < replaceArraySubsetNode.NumberOfDimensions; j++)
			{
				TestTerminal(replaceArraySubsetNode.GetIndexTerminal(i, j), replaceArraySubsetNode, Direction.Input, @int);
			}
		}
	}

	protected override void VisitReshapeArrayNode(ReshapeArrayNode reshapeArrayNode)
	{
		Test(typeof(ReshapeArrayNode), reshapeArrayNode.GetType(), "Unexpected Class Type");
		base.VisitReshapeArrayNode(reshapeArrayNode);
		TestTrue(reshapeArrayNode.NumberOfDimensions > 0, "Number of Inputs on ReshapeArrayNode");
		if (ValidateTypePropagation)
		{
			Terminal arrayInTerminal = reshapeArrayNode.ArrayInTerminal;
			IDataType dataType = arrayInTerminal.DataType;
			IDataType elementType = dataType.GetElementType();
			Terminal arrayOutTerminal = reshapeArrayNode.ArrayOutTerminal;
			IDataType dataType2 = arrayOutTerminal.DataType;
			IDataType elementType2 = dataType2.GetElementType();
			int arrayRank = dataType.GetArrayRank();
			TestTrue(arrayRank != 0, "ReshapeArrayNode input size is zero");
			int arrayRank2 = dataType2.GetArrayRank();
			int numberOfDimensions = reshapeArrayNode.NumberOfDimensions;
			Test(numberOfDimensions, arrayRank2, "ReshapeArrayNode output does not match input dimensions");
			Test(elementType2, elementType, "Type of element of input to ReshapeArrayNode should be same as output element type");
		}
	}

	protected override void VisitStructure(Structure structure)
	{
		base.VisitStructure(structure);
		int count = structure.BorderNodes.Count;
		int count2 = structure.Tunnels.Count;
		int num = Enumerable.Count(structure.Tunnels, BorderNode.IsInput);
		int num2 = Enumerable.Count(structure.Tunnels, BorderNode.IsOutput);
		if (ValidateTypePropagation)
		{
			Test(num + num2, count2, "Structure Number of Tunnels");
		}
		TestTrue(count >= count2, "Structure Number of BorderNodes");
		int count3 = structure.Diagrams.Count;
		TestTrue(count3 > 0, "StructureNumberOfDiagrams");
		foreach (BorderNode borderNode in structure.BorderNodes)
		{
			Test(structure, borderNode.ParentStructure, "Structure and Border Node Association");
			borderNode.AcceptVisitor(this);
		}
		foreach (Diagram diagram in structure.Diagrams)
		{
			diagram.AcceptVisitor(this);
			Test(structure, diagram.ParentStructure, "Structure and Diagram Association");
		}
		foreach (Tunnel tunnel in structure.Tunnels)
		{
			Test(structure, tunnel.ParentStructure, "Structure and Tunnel Association");
			TestTrue(structure.BorderNodes.Contains(tunnel), "Tunnels are Subset of BorderNodes");
		}
	}

	protected override void VisitTunnel(Tunnel tunnel)
	{
		Test(typeof(Tunnel), tunnel.GetType(), "Unexpected Class Type");
		base.VisitTunnel(tunnel);
		Test(1, tunnel.GetNumberOfOuterTerminals(), "Tunnels should only have one outer terminal");
		if (ValidateTypePropagation)
		{
			TestTrue(!BorderNode.IsInput(tunnel) || tunnel.GetOuterTerminal(0).ConnectedTerminal != null, "Input tunnels should always be connected on the outside");
			if (!(tunnel.ParentStructure is Loop))
			{
				TestTrue(tunnel.IndexingMode != TunnelIndexingMode.Indexing, "Autoindexing mismatch");
				for (int i = 0; i < tunnel.ParentStructure.Diagrams.Count; i++)
				{
					Test(tunnel.GetOuterTerminal(0).DataType, tunnel.GetInnerTerminal(i, 0).DataType, "Tunnel type mismatch");
				}
			}
		}
		Terminal outerTerminal = tunnel.GetOuterTerminal(0);
		IDataType dataType = outerTerminal.DataType;
		TestTerminal(outerTerminal, tunnel, tunnel.Direction, dataType);
		Direction expectedDirection = Terminal.InvertDirection(tunnel.Direction);
		int count = tunnel.ParentStructure.Diagrams.Count;
		for (int j = 0; j < count; j++)
		{
			Terminal innerTerminal = tunnel.GetInnerTerminal(j, 0);
			IDataType dataType2 = innerTerminal.DataType;
			TestTerminal(innerTerminal, tunnel, expectedDirection, dataType2);
			if (ValidateTypePropagation && dataType != dataType2)
			{
				TestTrue(dataType.IsArray, "Indexing Tunnel Must Take Array");
				int arrayRank = dataType.GetArrayRank();
				if (arrayRank > 1)
				{
					TestTrue(dataType2.IsArray, "Indexing first multi-dimension Array should result in an array or subarray");
					int arrayRank2 = dataType2.GetArrayRank();
					Test(arrayRank, arrayRank2 + 1, "Indexing first multi-dimension Array should result in 1 less dimension");
				}
				else
				{
					IDataType elementType = dataType.GetElementType();
					TestTrue(elementType == dataType2, "Element 1-Dimension Array Mismatch");
				}
			}
		}
	}

	protected override void VisitVirtualInstrument(VirtualInstrument virtualInstrument)
	{
		Test(typeof(VirtualInstrument), virtualInstrument.GetType(), "Unexpected Class Type");
		base.VisitVirtualInstrument(virtualInstrument);
		Test(1, virtualInstrument.Diagrams.Count, "One Virtual Instrument Diagram");
		Test(0, virtualInstrument.Terminals.Count, "Zero Virtual Instrument Terminals");
		VisitDiagram(virtualInstrument.Diagrams[0]);
	}

	protected override void VisitWhileLoop(WhileLoop whileLoop)
	{
		Test(typeof(WhileLoop), whileLoop.GetType(), "Unexpected Class Type");
		base.VisitWhileLoop(whileLoop);
	}

	protected override void VisitWire(Wire wire)
	{
		Test(typeof(Wire), wire.GetType(), "Unexpected Class Type");
		base.VisitWire(wire);
		TestTrue(wire.Terminals.Count > 0, "All Wires must have at least one Data Terminal");
		if (ValidateTypePropagation)
		{
			Test(1, wire.Terminals.Where(Terminal.IsInput).Count(), "All Wires must have exactly one input Terminal");
			TestTrue(wire.Terminals.Where(Terminal.IsOutput).Count() > 0, "All Wires must have at least one output Terminal");
		}
		foreach (Terminal terminal in wire.Terminals)
		{
			Terminal connectedTerminal = terminal.ConnectedTerminal;
			if (connectedTerminal != null)
			{
				TestTrue(!(connectedTerminal.ParentNode is Wire), "Wire should not be directly connected to another Wire");
			}
			if (ValidateTypePropagation)
			{
				TestTrue(connectedTerminal != null, "All Terminals on first Wire must be connected");
			}
		}
	}
}
