using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class SpreadsheetStringToArrayPrimitive : Primitive
{
	public const int StaticResourceId = 1539;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1539;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal ArrayTerminal => Terminals[0];

	public Terminal DelimiterTerminal => Terminals[1];

	public Terminal ArrayTypeTerminal => Terminals[2];

	public Terminal SpreadsheetStringTerminal => Terminals[3];

	public Terminal FormatStringTerminal => Terminals[4];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static SpreadsheetStringToArrayPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("array", 0, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double.MakeArrayDataType(2)),
			new TypeSpecificTerminalData("delimiter (Tab)", 1, -1, input: true, recommended: false, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String),
			new TypeSpecificTerminalData("array type (2D Dbl)", 2, -1, input: true, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double.MakeArrayDataType(2)),
			new TypeSpecificTerminalData("spreadsheet string", 3, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String),
			new TypeSpecificTerminalData("format string", 4, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.String, 33, "Spreadsheet String To Array", 1539, 5, 4, 1, 4831, 31, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private SpreadsheetStringToArrayPrimitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
	}

	private SpreadsheetStringToArrayPrimitive(Diagram newParentDiagram, SpreadsheetStringToArrayPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static SpreadsheetStringToArrayPrimitive Create(Diagram diagram)
	{
		return new SpreadsheetStringToArrayPrimitive(diagram);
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
		return new SpreadsheetStringToArrayPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
