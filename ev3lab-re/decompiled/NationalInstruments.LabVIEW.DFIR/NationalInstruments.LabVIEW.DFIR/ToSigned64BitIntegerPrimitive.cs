using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class ToSigned64BitIntegerPrimitive : Primitive
{
	public const int StaticResourceId = 1155;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1155;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal SixtyFourBitIntegerTerminal => Terminals[0];

	public Terminal NumberTerminal => Terminals[1];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static ToSigned64BitIntegerPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("64bit integer", 0, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int64),
			new TypeSpecificTerminalData("number", 1, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.UnaryMathAndLogic, 38, "To Signed 64-bit Integer", 1155, 2, 1, 1, 4837, 1, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private ToSigned64BitIntegerPrimitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
	}

	private ToSigned64BitIntegerPrimitive(Diagram newParentDiagram, ToSigned64BitIntegerPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static ToSigned64BitIntegerPrimitive Create(Diagram diagram)
	{
		return new ToSigned64BitIntegerPrimitive(diagram);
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
		return new ToSigned64BitIntegerPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
