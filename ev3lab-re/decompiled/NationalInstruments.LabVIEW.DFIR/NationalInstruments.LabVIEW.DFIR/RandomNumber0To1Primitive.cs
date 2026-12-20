using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class RandomNumber0To1Primitive : Primitive
{
	public const int StaticResourceId = 1070;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1070;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal Number0To1Terminal => Terminals[0];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static RandomNumber0To1Primitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("number (0 to 1)", 0, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Double)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.Miscellaneous, 12, "Random Number (0-1)", 1070, 1, 0, 1, 4800, 0, 0, connectorPaneFlip: false, _terminalData, functional: false, async: false, operatorOverloading: false);
	}

	private RandomNumber0To1Primitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
	}

	private RandomNumber0To1Primitive(Diagram newParentDiagram, RandomNumber0To1Primitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static RandomNumber0To1Primitive Create(Diagram diagram)
	{
		return new RandomNumber0To1Primitive(diagram);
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
		return new RandomNumber0To1Primitive((Diagram)newParentNode, this, copyInfo);
	}
}
