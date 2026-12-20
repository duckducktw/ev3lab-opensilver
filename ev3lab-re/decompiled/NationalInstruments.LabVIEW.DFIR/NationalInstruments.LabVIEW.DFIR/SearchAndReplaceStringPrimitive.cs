using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class SearchAndReplaceStringPrimitive : Primitive, IHasRegularExpressionProperty
{
	public const int StaticResourceId = 3914;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 3914;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public bool RegularExpression { get; set; }

	public Terminal InputStringTerminal => Terminals[0];

	public Terminal IsReplaceAllTerminal => Terminals[1];

	public Terminal IsIgnoreCaseTerminal => Terminals[2];

	public Terminal IsMultilineTerminal => Terminals[3];

	public Terminal ResultStringTerminal => Terminals[4];

	public Terminal SearchStringTerminal => Terminals[5];

	public Terminal ReplaceStringTerminal => Terminals[6];

	public Terminal NumberOfReplacementsTerminal => Terminals[7];

	public Terminal OffsetTerminal => Terminals[8];

	public Terminal OffsetPastReplacementTerminal => Terminals[9];

	public Terminal ErrorInTerminal => Terminals[10];

	public Terminal ErrorOutTerminal => Terminals[11];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static SearchAndReplaceStringPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("input string", 0, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: true, noInPlaceWrite: false, BuiltinDataType.String),
			new TypeSpecificTerminalData("replace all? (F)", 1, -1, input: true, recommended: false, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Boolean),
			new TypeSpecificTerminalData("ignore case? (F)", 2, -1, input: true, recommended: false, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Boolean),
			new TypeSpecificTerminalData("multiline? (F)", 3, -1, input: true, recommended: false, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Boolean),
			new TypeSpecificTerminalData("result string", 4, 0, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String),
			new TypeSpecificTerminalData("search string", 5, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String),
			new TypeSpecificTerminalData("replace string (\"\")", 7, -1, input: true, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String),
			new TypeSpecificTerminalData("number of replacements", 8, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int32),
			new TypeSpecificTerminalData("offset (0)", 9, -1, input: true, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int32),
			new TypeSpecificTerminalData("offset past replacement", 10, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int32),
			new TypeSpecificTerminalData("error in (no error)", 11, -1, input: true, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: true, noInPlaceWrite: false, BuiltinDataType.FromType(typeof(Error))),
			new TypeSpecificTerminalData("error out", 15, 10, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.FromType(typeof(Error)))
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.String, 68, "Search and Replace String", 3914, 12, 8, 4, 4833, 33, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private SearchAndReplaceStringPrimitive(Diagram diagram)
		: base(diagram)
	{
		RegularExpression = false;
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Output);
	}

	private SearchAndReplaceStringPrimitive(Diagram newParentDiagram, SearchAndReplaceStringPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		RegularExpression = nodeToCopy.RegularExpression;
	}

	public static SearchAndReplaceStringPrimitive Create(Diagram diagram)
	{
		return new SearchAndReplaceStringPrimitive(diagram);
	}

	public static TypeSpecificTerminalData GetStaticTypeSpecificTerminalData(int index)
	{
		index.Verify(index < 12 && index >= 0, ExceptionGenerator.ArgumentOutOfRange, "index");
		return _terminalData[index];
	}

	public override TypeSpecificTerminalData GetTypeSpecificTerminalData(int index)
	{
		return GetStaticTypeSpecificTerminalData(index);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new SearchAndReplaceStringPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
