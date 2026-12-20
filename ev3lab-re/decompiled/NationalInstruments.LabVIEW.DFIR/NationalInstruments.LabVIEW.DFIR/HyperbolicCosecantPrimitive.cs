using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class HyperbolicCosecantPrimitive : Primitive
{
	public const int StaticResourceId = 23053;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 23053;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Csch", Justification = "TODO")]
	public Terminal CschOfXTerminal => Terminals[0];

	public Terminal XTerminal => Terminals[1];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static HyperbolicCosecantPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("csch(x)", 0, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double),
			new TypeSpecificTerminalData("x", 1, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.UnaryMathAndLogic, 98, "Hyperbolic Cosecant", 23053, 2, 1, 1, 4801, 1, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: true);
	}

	private HyperbolicCosecantPrimitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
	}

	private HyperbolicCosecantPrimitive(Diagram newParentDiagram, HyperbolicCosecantPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static HyperbolicCosecantPrimitive Create(Diagram diagram)
	{
		return new HyperbolicCosecantPrimitive(diagram);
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
		return new HyperbolicCosecantPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
