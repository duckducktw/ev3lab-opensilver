using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class BooleanArrayToNumberPrimitive : Primitive, IHasSignExtensionProperty
{
	public const int StaticResourceId = 1815;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1815;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public int SignExtension { get; set; }

	public Terminal NumberTerminal => Terminals[0];

	public Terminal BooleanArrayTerminal => Terminals[1];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static BooleanArrayToNumberPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("number", 0, -1, input: false, recommended: true, required: false, overridable: true, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.UInt32),
			new TypeSpecificTerminalData("Boolean array", 1, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.BooleanArray1D)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.UnaryMathAndLogic, 0, "Boolean Array To Number", 1815, 2, 1, 1, 4801, 1, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private BooleanArrayToNumberPrimitive(Diagram diagram)
		: base(diagram)
	{
		SignExtension = 8388608;
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
	}

	private BooleanArrayToNumberPrimitive(Diagram newParentDiagram, BooleanArrayToNumberPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		SignExtension = nodeToCopy.SignExtension;
	}

	public static BooleanArrayToNumberPrimitive Create(Diagram diagram)
	{
		return new BooleanArrayToNumberPrimitive(diagram);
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
		return new BooleanArrayToNumberPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
