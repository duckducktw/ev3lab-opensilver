using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class BooleanTo0Or1Primitive : Primitive
{
	public const int StaticResourceId = 1167;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1167;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal ZeroOrOneTerminal => Terminals[0];

	public Terminal BooleanTerminal => Terminals[1];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static BooleanTo0Or1Primitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("0, 1", 0, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int16),
			new TypeSpecificTerminalData("Boolean", 1, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Boolean)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.UnaryMathAndLogic, 82, "Boolean To (0,1)", 1167, 2, 1, 1, 4801, 1, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private BooleanTo0Or1Primitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
	}

	private BooleanTo0Or1Primitive(Diagram newParentDiagram, BooleanTo0Or1Primitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static BooleanTo0Or1Primitive Create(Diagram diagram)
	{
		return new BooleanTo0Or1Primitive(diagram);
	}

	public static TypeSpecificTerminalData GetStaticTypeSpecificTerminalData(int index)
	{
		index.Verify(index < 2 && index >= 0, ExceptionGenerator.ArgumentOutOfRange, "index");
		return _terminalData[index];
	}

	public override TypeSpecificTerminalData GetTypeSpecificTerminalData(int index)
	{
		return GetStaticTypeSpecificTerminalData(index);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new BooleanTo0Or1Primitive((Diagram)newParentNode, this, copyInfo);
	}
}
