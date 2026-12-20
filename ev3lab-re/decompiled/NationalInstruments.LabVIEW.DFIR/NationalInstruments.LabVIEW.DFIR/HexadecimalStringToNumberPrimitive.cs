using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class HexadecimalStringToNumberPrimitive : Primitive
{
	public const int StaticResourceId = 1185;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1185;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal NumberTerminal => Terminals[0];

	public Terminal OffsetPastNumberTerminal => Terminals[1];

	public Terminal DefaultTerminal => Terminals[2];

	public Terminal OffsetTerminal => Terminals[3];

	public Terminal StringTerminal => Terminals[4];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static HexadecimalStringToNumberPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("number", 0, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int32),
			new TypeSpecificTerminalData("offset past number", 1, -1, input: false, recommended: false, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int32),
			new TypeSpecificTerminalData("default (0 U32)", 2, -1, input: true, recommended: false, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int32),
			new TypeSpecificTerminalData("offset", 3, -1, input: true, recommended: false, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int32),
			new TypeSpecificTerminalData("string", 4, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.String, 79, "Hexadecimal String To Number", 1185, 5, 3, 2, 4807, 7, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private HexadecimalStringToNumberPrimitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
	}

	private HexadecimalStringToNumberPrimitive(Diagram newParentDiagram, HexadecimalStringToNumberPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static HexadecimalStringToNumberPrimitive Create(Diagram diagram)
	{
		return new HexadecimalStringToNumberPrimitive(diagram);
	}

	public static TypeSpecificTerminalData GetStaticTypeSpecificTerminalData(int index)
	{
		index.Verify(index < 5 && index >= 0, ExceptionGenerator.ArgumentOutOfRange, "index");
		return _terminalData[index];
	}

	public override TypeSpecificTerminalData GetTypeSpecificTerminalData(int index)
	{
		return GetStaticTypeSpecificTerminalData(index);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new HexadecimalStringToNumberPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
