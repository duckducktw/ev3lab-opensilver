using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class FlattenToStringPrimitive : Primitive, IHasConvert40Property, IHasLV7xStyleProperty, IHasExposeTypedefProperty
{
	public const int StaticResourceId = 1164;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1164;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public bool Convert40 { get; set; }

	public bool LV7xStyle { get; set; }

	public bool ExposeTypedef { get; set; }

	public Terminal ErrorOutTerminal => Terminals[0];

	public Terminal TypeStringTerminal => Terminals[1];

	public Terminal DataStringTerminal => Terminals[2];

	public Terminal ErrorInTerminal => Terminals[3];

	public Terminal ByteOrderTerminal => Terminals[4];

	public Terminal IsPrependArrayOrStringSizeTerminal => Terminals[5];

	public Terminal AnythingTerminal => Terminals[6];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static FlattenToStringPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("error out", 0, 3, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.FromType(typeof(Error))),
			new TypeSpecificTerminalData("type string (7.x only)", 2, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int16Array1D),
			new TypeSpecificTerminalData("data string", 3, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String),
			new TypeSpecificTerminalData("error in (no error)", 8, -1, input: true, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: true, noInPlaceWrite: false, BuiltinDataType.FromType(typeof(Error))),
			new TypeSpecificTerminalData("byte order (0:big-endian, network order)", 9, -1, input: true, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Void),
			new TypeSpecificTerminalData("prepend array or string size? (T)", 10, -1, input: true, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Boolean),
			new TypeSpecificTerminalData("anything", 11, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Void)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.String, 95, "Flatten To String", 1164, 7, 4, 3, 4815, 15, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private FlattenToStringPrimitive(Diagram diagram)
		: base(diagram)
	{
		Convert40 = false;
		LV7xStyle = false;
		ExposeTypedef = false;
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
	}

	private FlattenToStringPrimitive(Diagram newParentDiagram, FlattenToStringPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		Convert40 = nodeToCopy.Convert40;
		LV7xStyle = nodeToCopy.LV7xStyle;
		ExposeTypedef = nodeToCopy.ExposeTypedef;
	}

	public static FlattenToStringPrimitive Create(Diagram diagram)
	{
		return new FlattenToStringPrimitive(diagram);
	}

	public static TypeSpecificTerminalData GetStaticTypeSpecificTerminalData(int index)
	{
		index.Verify(index < 7 && index >= 0, ExceptionGenerator.ArgumentOutOfRange, "index");
		return _terminalData[index];
	}

	public override TypeSpecificTerminalData GetTypeSpecificTerminalData(int index)
	{
		return GetStaticTypeSpecificTerminalData(index);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new FlattenToStringPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
