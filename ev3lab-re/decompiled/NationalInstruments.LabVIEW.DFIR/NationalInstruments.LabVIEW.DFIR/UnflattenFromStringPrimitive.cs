using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unflatten", Justification = "TODO")]
public class UnflattenFromStringPrimitive : Primitive, IHasConvert40Property
{
	public const int StaticResourceId = 1165;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1165;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public bool Convert40 { get; set; }

	public Terminal ErrorOutTerminal => Terminals[0];

	public Terminal ValueTerminal => Terminals[1];

	public Terminal RestOfTheBinaryStringTerminal => Terminals[2];

	public Terminal TypeTerminal => Terminals[3];

	public Terminal ErrorInTerminal => Terminals[4];

	public Terminal ByteOrderTerminal => Terminals[5];

	public Terminal IsDataIncludesArrayOrStringSizeTerminal => Terminals[6];

	public Terminal BinaryStringTerminal => Terminals[7];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static UnflattenFromStringPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("error out", 0, 4, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.FromType(typeof(Error))),
			new TypeSpecificTerminalData("value", 2, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Void),
			new TypeSpecificTerminalData("rest of the binary string", 3, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String),
			new TypeSpecificTerminalData("type", 7, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Void),
			new TypeSpecificTerminalData("error in (no error)", 8, -1, input: true, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: true, noInPlaceWrite: false, BuiltinDataType.FromType(typeof(Error))),
			new TypeSpecificTerminalData("byte order (0:big-endian, network order)", 9, -1, input: true, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Void),
			new TypeSpecificTerminalData("data includes array or string size? (T)", 10, -1, input: true, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Boolean),
			new TypeSpecificTerminalData("binary string", 11, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.String, 96, "Unflatten From String", 1165, 8, 5, 3, 4815, 15, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private UnflattenFromStringPrimitive(Diagram diagram)
		: base(diagram)
	{
		Convert40 = false;
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
	}

	private UnflattenFromStringPrimitive(Diagram newParentDiagram, UnflattenFromStringPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		Convert40 = nodeToCopy.Convert40;
	}

	public static UnflattenFromStringPrimitive Create(Diagram diagram)
	{
		return new UnflattenFromStringPrimitive(diagram);
	}

	public static TypeSpecificTerminalData GetStaticTypeSpecificTerminalData(int index)
	{
		index.Verify(index < 8 && index >= 0, ExceptionGenerator.ArgumentOutOfRange, "index");
		return _terminalData[index];
	}

	public override TypeSpecificTerminalData GetTypeSpecificTerminalData(int index)
	{
		return GetStaticTypeSpecificTerminalData(index);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new UnflattenFromStringPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
