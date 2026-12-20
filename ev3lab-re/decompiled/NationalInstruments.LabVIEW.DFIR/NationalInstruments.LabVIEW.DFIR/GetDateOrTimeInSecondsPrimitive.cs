using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class GetDateOrTimeInSecondsPrimitive : Primitive
{
	public const int StaticResourceId = 1303;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1303;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal CurrentTimeTerminal => Terminals[0];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static GetDateOrTimeInSecondsPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("current time", 0, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Void)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.Miscellaneous, 15, "Get Date/Time In Seconds", 1303, 1, 0, 1, 4800, 0, 0, connectorPaneFlip: false, _terminalData, functional: false, async: false, operatorOverloading: false);
	}

	private GetDateOrTimeInSecondsPrimitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
	}

	private GetDateOrTimeInSecondsPrimitive(Diagram newParentDiagram, GetDateOrTimeInSecondsPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static GetDateOrTimeInSecondsPrimitive Create(Diagram diagram)
	{
		return new GetDateOrTimeInSecondsPrimitive(diagram);
	}

	public static TypeSpecificTerminalData GetStaticTypeSpecificTerminalData(int index)
	{
		index.Verify(index < 1 && index >= 0, ExceptionGenerator.ArgumentOutOfRange, "index");
		return _terminalData[index];
	}

	public override TypeSpecificTerminalData GetTypeSpecificTerminalData(int index)
	{
		return GetStaticTypeSpecificTerminalData(index);
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new GetDateOrTimeInSecondsPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
