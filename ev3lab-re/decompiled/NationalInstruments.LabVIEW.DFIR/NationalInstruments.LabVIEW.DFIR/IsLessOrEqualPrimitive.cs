using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class IsLessOrEqualPrimitive : Primitive, IHasCompareAggregatesProperty
{
	public const int StaticResourceId = 1104;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1104;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public bool CompareAggregates { get; set; }

	public Terminal IsXLessThanEqualToYTerminal => Terminals[0];

	public Terminal YTerminal => Terminals[1];

	public Terminal XTerminal => Terminals[2];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static IsLessOrEqualPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("x <= y?", 0, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Boolean),
			new TypeSpecificTerminalData("y", 1, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double),
			new TypeSpecificTerminalData("x", 2, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.Comparison, 22, "Less Or Equal?", 1104, 3, 2, 1, 4802, 2, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: true);
	}

	private IsLessOrEqualPrimitive(Diagram diagram)
		: base(diagram)
	{
		CompareAggregates = false;
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
	}

	private IsLessOrEqualPrimitive(Diagram newParentDiagram, IsLessOrEqualPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		CompareAggregates = nodeToCopy.CompareAggregates;
	}

	public static IsLessOrEqualPrimitive Create(Diagram diagram)
	{
		return new IsLessOrEqualPrimitive(diagram);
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
		return new IsLessOrEqualPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
