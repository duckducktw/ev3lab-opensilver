using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class Rotate1DArrayPrimitive : Primitive
{
	public const int StaticResourceId = 1906;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1906;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal OutputArrayTerminal => Terminals[0];

	public Terminal InputArrayTerminal => Terminals[1];

	public Terminal NTerminal => Terminals[2];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static Rotate1DArrayPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("array (last n elements first)", 0, 1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.DoubleArray1D),
			new TypeSpecificTerminalData("array", 1, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: true, noInPlaceWrite: false, BuiltinDataType.DoubleArray1D),
			new TypeSpecificTerminalData("n", 2, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int32)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.Array, 1, "Rotate 1D Array", 1906, 3, 2, 1, 4802, 2, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private Rotate1DArrayPrimitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
	}

	private Rotate1DArrayPrimitive(Diagram newParentDiagram, Rotate1DArrayPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static Rotate1DArrayPrimitive Create(Diagram diagram)
	{
		return new Rotate1DArrayPrimitive(diagram);
	}

	public static TypeSpecificTerminalData GetStaticTypeSpecificTerminalData(int index)
	{
		index.Verify(index < 3 && index >= 0, ExceptionGenerator.ArgumentOutOfRange, "index");
		return _terminalData[index];
	}

	public override TypeSpecificTerminalData GetTypeSpecificTerminalData(int index)
	{
		return GetStaticTypeSpecificTerminalData(index);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new Rotate1DArrayPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
