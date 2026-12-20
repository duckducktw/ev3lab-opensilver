using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

public class Unnamed1160Primitive : Primitive
{
	public const int StaticResourceId = 1160;

	private static TypeSpecificPrimitiveData _primitiveData;

	private static List<TypeSpecificTerminalData> _terminalData;

	public override int ResourceId => 1160;

	public static TypeSpecificPrimitiveData StaticTypeSpecificData => _primitiveData;

	public override TypeSpecificPrimitiveData TypeSpecificData => StaticTypeSpecificData;

	public Terminal Unnamed0Terminal => Terminals[0];

	public Terminal Unnamed1Terminal => Terminals[1];

	public Terminal Unnamed2Terminal => Terminals[2];

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static Unnamed1160Primitive()
	{
		_terminalData = new List<TypeSpecificTerminalData>
		{
			new TypeSpecificTerminalData("Unnamed0", 0, -1, input: true, recommended: false, required: true, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Void),
			new TypeSpecificTerminalData("Unnamed1", 1, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.Int16Array1D),
			new TypeSpecificTerminalData("Unnamed2", 2, -1, input: false, recommended: true, required: false, overridable: false, sizeStomp: false, copyRequired: false, noInPlaceWrite: false, BuiltinDataType.String)
		};
		_primitiveData = new TypeSpecificPrimitiveData(PrimitiveProc.Miscellaneous, 2, "_Unnamed_1160", 1160, 3, 1, 2, 4802, 2, 2, connectorPaneFlip: false, _terminalData, functional: true, async: false, operatorOverloading: false);
	}

	private Unnamed1160Primitive(Diagram diagram)
		: base(diagram)
	{
		CreateTerminal(Direction.Input);
		CreateTerminal(Direction.Output);
		CreateTerminal(Direction.Output);
	}

	private Unnamed1160Primitive(Diagram newParentDiagram, Unnamed1160Primitive nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
	}

	public static Unnamed1160Primitive Create(Diagram diagram)
	{
		return new Unnamed1160Primitive(diagram);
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
		return new Unnamed1160Primitive((Diagram)newParentNode, this, copyInfo);
	}
}
