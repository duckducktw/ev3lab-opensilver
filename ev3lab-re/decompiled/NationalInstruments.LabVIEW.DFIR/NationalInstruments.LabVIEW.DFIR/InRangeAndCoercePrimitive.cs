using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class InRangeAndCoercePrimitive : Primitive, IHasCompareAggregatesProperty, IHasIncludeHighProperty, IHasIncludeLowProperty
{
	public const int StaticResourceId = 1127;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1127;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public bool CompareAggregates { get; set; }

	public bool IncludeHigh { get; set; }

	public bool IncludeLow { get; set; }

	public Terminal IsInRangeTerminal => Terminals[0];

	public Terminal CoercedOfXTerminal => Terminals[1];

	public Terminal LowerLimitTerminal => Terminals[2];

	public Terminal XTerminal => Terminals[3];

	public Terminal UpperLimitTerminal => Terminals[4];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static InRangeAndCoercePrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("In Range?", 0, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Boolean),
			new TypeSpecificTerminalData("coerced(x)", 1, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double),
			new TypeSpecificTerminalData("lower limit", 2, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double),
			new TypeSpecificTerminalData("x", 3, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double),
			new TypeSpecificTerminalData("upper limit", 4, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.Comparison, 36, "In Range and Coerce", 1127, 5, 3, 2, 4807, 7, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private InRangeAndCoercePrimitive(Diagram diagram)
		: base(diagram)
	{
		CompareAggregates = false;
		IncludeHigh = false;
		IncludeLow = true;
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
	}

	private InRangeAndCoercePrimitive(Diagram newParentDiagram, InRangeAndCoercePrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		CompareAggregates = nodeToCopy.CompareAggregates;
		IncludeHigh = nodeToCopy.IncludeHigh;
		IncludeLow = nodeToCopy.IncludeLow;
	}

	public static InRangeAndCoercePrimitive Create(Diagram diagram)
	{
		return new InRangeAndCoercePrimitive(diagram);
	}

	public static TypeSpecificTerminalData GetStaticTypeSpecificTerminalData(int index)
	{
		index.Verify(index < 5 && index >= 0, ExceptionGenerator.ArgumentOutOfRange, "index");
		return _terminalData[index];
	}

	public override TypeSpecificTerminalData GetTypeSpecificTerminalData(int index)
	{
		return GetStaticTypeSpecificTerminalData(index);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new InRangeAndCoercePrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
