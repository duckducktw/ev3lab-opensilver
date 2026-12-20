using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class ReciprocalPrimitive : Primitive
{
	public const int StaticResourceId = 1059;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1059;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal OneDividedByXTerminal => Terminals[0];

	public Terminal XTerminal => Terminals[1];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static ReciprocalPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("1/x", 0, -1, input: false, recommended: true, required: false, overridable: true, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double),
			new TypeSpecificTerminalData("x", 1, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.UnaryMathAndLogic, 7, "Reciprocal", 1059, 2, 1, 1, 4801, 1, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: true);
	}

	private ReciprocalPrimitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
	}

	private ReciprocalPrimitive(Diagram newParentDiagram, ReciprocalPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static ReciprocalPrimitive Create(Diagram diagram)
	{
		return new ReciprocalPrimitive(diagram);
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
		return new ReciprocalPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
