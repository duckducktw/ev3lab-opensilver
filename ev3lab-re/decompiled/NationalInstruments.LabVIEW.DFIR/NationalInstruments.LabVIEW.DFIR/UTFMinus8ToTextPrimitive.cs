using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "UTF", Justification = "TODO")]
public class UTFMinus8ToTextPrimitive : Primitive
{
	public const int StaticResourceId = 23067;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 23067;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal ErrorOutTerminal => Terminals[0];

	public Terminal TextTerminal => Terminals[1];

	public Terminal ErrorInTerminal => Terminals[2];

	public Terminal UtfMinus8TextTerminal => Terminals[3];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static UTFMinus8ToTextPrimitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("error out", 0, 2, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.FromType(typeof(Error))),
			new TypeSpecificTerminalData("text", 3, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String),
			new TypeSpecificTerminalData("error in", 8, -1, input: true, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.FromType(typeof(Error))),
			new TypeSpecificTerminalData("utf-8 text", 11, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.String, 99, "UTF-8 to Text", 23067, 4, 2, 2, 4815, 15, 0, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private UTFMinus8ToTextPrimitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Input);
	}

	private UTFMinus8ToTextPrimitive(Diagram newParentDiagram, UTFMinus8ToTextPrimitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static UTFMinus8ToTextPrimitive Create(Diagram diagram)
	{
		return new UTFMinus8ToTextPrimitive(diagram);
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
		return new UTFMinus8ToTextPrimitive((Diagram)newParentNode, this, copyInfo);
	}
}
