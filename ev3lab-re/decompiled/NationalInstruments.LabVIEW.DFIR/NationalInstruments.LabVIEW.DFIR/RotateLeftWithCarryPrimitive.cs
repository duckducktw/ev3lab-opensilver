using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class RotateLeftWithCarryPrimitive : Primitive
{
	public const int StaticResourceId = 1606;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1606;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal OutputValueTerminal => Terminals[0];

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Msb", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "CarryOut", Justification = "TODO")]
	public Terminal MsbCarryOutTerminal => Terminals[1];

	public Terminal InputValueTerminal => Terminals[2];

	public Terminal CarryTerminal => Terminals[3];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static RotateLeftWithCarryPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("value", 0, 2, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int32),
			new TypeSpecificTerminalData("msb carry out", 1, 3, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Boolean),
			new TypeSpecificTerminalData("value", 2, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: true, noInPlaceWrite: false, BuiltinDataType.Int32),
			new TypeSpecificTerminalData("carry", 3, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: true, noInPlaceWrite: false, BuiltinDataType.Boolean)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.NaryMathAndLogic, 22, "Rotate Left With Carry", 1606, 4, 2, 2, 4805, 5, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private RotateLeftWithCarryPrimitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
	}

	private RotateLeftWithCarryPrimitive(Diagram newParentDiagram, RotateLeftWithCarryPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static RotateLeftWithCarryPrimitive Create(Diagram diagram)
	{
		return new RotateLeftWithCarryPrimitive(diagram);
	}

	public static TypeSpecificTerminalData GetStaticTypeSpecificTerminalData(int index)
	{
		index.Verify(index < 4 && index >= 0, ExceptionGenerator.ArgumentOutOfRange, "index");
		return _terminalData[index];
	}

	public override TypeSpecificTerminalData GetTypeSpecificTerminalData(int index)
	{
		return GetStaticTypeSpecificTerminalData(index);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new RotateLeftWithCarryPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
