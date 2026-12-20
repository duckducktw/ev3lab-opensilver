using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class Threshold1DArrayPrimitive : Primitive
{
	public const int StaticResourceId = 1909;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1909;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal FractionalIndexOrXTerminal => Terminals[0];

	public Terminal StartIndexTerminal => Terminals[1];

	public Terminal ThresholdYTerminal => Terminals[2];

	public Terminal ArrayOfNumbersOrPointsTerminal => Terminals[3];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static Threshold1DArrayPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("fractional index or x", 0, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double),
			new TypeSpecificTerminalData("start index (0)", 1, -1, input: true, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int32),
			new TypeSpecificTerminalData("threshold y", 2, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double),
			new TypeSpecificTerminalData("array of numbers or points", 3, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.DoubleArray1D)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.Array, 10, "Threshold 1D Array", 1909, 4, 3, 1, 4804, 4, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private Threshold1DArrayPrimitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
	}

	private Threshold1DArrayPrimitive(Diagram newParentDiagram, Threshold1DArrayPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static Threshold1DArrayPrimitive Create(Diagram diagram)
	{
		return new Threshold1DArrayPrimitive(diagram);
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
		return new Threshold1DArrayPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
