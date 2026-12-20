using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class StringToByteArrayPrimitive : Primitive
{
	public const int StaticResourceId = 1608;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1608;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal UnsignedByteArrayTerminal => Terminals[0];

	public Terminal StringTerminal => Terminals[1];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static StringToByteArrayPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("unsigned byte array", 0, 1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.ByteArray1D),
			new TypeSpecificTerminalData("string", 1, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.String, 7, "String To Byte Array", 1608, 2, 1, 1, 4801, 1, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private StringToByteArrayPrimitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
	}

	private StringToByteArrayPrimitive(Diagram newParentDiagram, StringToByteArrayPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static StringToByteArrayPrimitive Create(Diagram diagram)
	{
		return new StringToByteArrayPrimitive(diagram);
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
		return new StringToByteArrayPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
